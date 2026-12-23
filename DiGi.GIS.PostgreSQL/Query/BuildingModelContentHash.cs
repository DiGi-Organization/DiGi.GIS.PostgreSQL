using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Computes the content hash of a stored building model object: the <see cref="CanonicalContentHash(JsonNode?)"/> of the object with its identifiers replaced by their positions and its parameters sorted.
        /// <para>Every rebuild of a model gives it, and its parts, new random identifiers. The identifier of the model and of every item of its relation cluster is therefore replaced, wherever it is written, by the position of the item, so a rebuild that changes nothing keeps the hash. Parameter groups and parameters have no meaningful order and are sorted; geometry points and every other array keep theirs.</para>
        /// <para>The input is the object as it is stored, never a Web API response, which rewrites the building reference.</para>
        /// </summary>
        /// <param name="jsonObject">The building model object as it is stored. It is not modified.</param>
        /// <returns>The 64-character lowercase hexadecimal hash, or null when the object is null.</returns>
        public static string? BuildingModelContentHash(this JsonObject? jsonObject)
        {
            if (jsonObject == null || JsonNode.Parse(jsonObject.ToJsonString()) is not JsonObject jsonObject_Result)
            {
                return null;
            }

            Dictionary<string, string> positions_ByGuid = new(StringComparer.OrdinalIgnoreCase);

            void Map(JsonNode? jsonNode, int position)
            {
                if (jsonNode is JsonObject jsonObject_Item && jsonObject_Item["Guid"] is JsonValue jsonValue && jsonValue.TryGetValue(out string? guid) && !string.IsNullOrWhiteSpace(guid) && !positions_ByGuid.ContainsKey(guid!))
                {
                    positions_ByGuid.Add(guid!, "#" + position.ToString(CultureInfo.InvariantCulture));
                }
            }

            Map(jsonObject_Result, 0);

            if (jsonObject_Result["BuildingRelationCluster"] is JsonObject jsonObject_Cluster && jsonObject_Cluster["Values"] is JsonArray jsonArray_Values)
            {
                for (int i = 0; i < jsonArray_Values.Count; i++)
                {
                    Map(jsonArray_Values[i], i + 1);
                }
            }

            static void Sort(JsonArray jsonArray, Func<JsonNode?, string> func)
            {
                List<JsonNode?> jsonNodes = [.. jsonArray];
                jsonArray.Clear();

                foreach (JsonNode? jsonNode in jsonNodes.OrderBy(func, StringComparer.Ordinal))
                {
                    jsonArray.Add(jsonNode);
                }
            }

            // Returns the node that takes the place of the given one, or null when the given one stays.
            JsonNode? Normalize(JsonNode? jsonNode)
            {
                switch (jsonNode)
                {
                    case JsonValue jsonValue:
                        return jsonValue.TryGetValue(out string? text) && positions_ByGuid.TryGetValue(text!, out string? position) ? JsonValue.Create(position) : null;

                    case JsonObject jsonObject_Node:
                        foreach (string name in jsonObject_Node.Select(x => x.Key).ToList())
                        {
                            JsonNode? jsonNode_Child = jsonObject_Node[name];

                            if (Normalize(jsonNode_Child) is JsonNode jsonNode_Position)
                            {
                                jsonObject_Node[name] = jsonNode_Position;
                                continue;
                            }

                            if (jsonNode_Child is not JsonArray jsonArray_Child)
                            {
                                continue;
                            }

                            if (name == "ParameterGroups")
                            {
                                Sort(jsonArray_Child, x => x?["Name"]?.ToString() ?? string.Empty);
                            }
                            else if (name == "Parameters")
                            {
                                // By the canonical hash, because the key order of the definition is not kept by jsonb.
                                Sort(jsonArray_Child, x => x?["ParameterDefinition"].CanonicalContentHash() ?? string.Empty);
                            }
                        }

                        return null;

                    case JsonArray jsonArray:
                        for (int i = 0; i < jsonArray.Count; i++)
                        {
                            if (Normalize(jsonArray[i]) is JsonNode jsonNode_Position)
                            {
                                jsonArray[i] = jsonNode_Position;
                            }
                        }

                        return null;

                    default:
                        return null;
                }
            }

            Normalize(jsonObject_Result);

            return jsonObject_Result.CanonicalContentHash();
        }
    }
}
