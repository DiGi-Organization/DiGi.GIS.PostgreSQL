using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Computes the SHA-256 of the content of a JSON node, so that a value read back from a PostgreSQL <c>jsonb</c> column hashes as the value written to it.
        /// <para>The order of the keys of an object and the notation of a number do not change the hash, the order of the items of an array does. A number is taken as its <see cref="double"/> value, so integers above 2^53 are not told apart.</para>
        /// </summary>
        /// <param name="jsonNode">The node to hash.</param>
        /// <returns>The 64-character lowercase hexadecimal hash, or null when the node is null.</returns>
        public static string? CanonicalContentHash(this JsonNode? jsonNode)
        {
            if (jsonNode == null)
            {
                return null;
            }

            // Every string is written with its length in front, so no content can pass for the structure around it.
            static void Write(StringBuilder stringBuilder, JsonElement jsonElement)
            {
                switch (jsonElement.ValueKind)
                {
                    case JsonValueKind.Object:
                        List<JsonProperty> jsonProperties = [.. jsonElement.EnumerateObject()];
                        jsonProperties.Sort((jsonProperty_1, jsonProperty_2) => StringComparer.Ordinal.Compare(jsonProperty_1.Name, jsonProperty_2.Name));

                        stringBuilder.Append('{');
                        foreach (JsonProperty jsonProperty in jsonProperties)
                        {
                            stringBuilder.Append('s').Append(jsonProperty.Name.Length.ToString(CultureInfo.InvariantCulture)).Append(':').Append(jsonProperty.Name);
                            Write(stringBuilder, jsonProperty.Value);
                        }

                        stringBuilder.Append('}');
                        break;

                    case JsonValueKind.Array:
                        stringBuilder.Append('[');
                        foreach (JsonElement jsonElement_Item in jsonElement.EnumerateArray())
                        {
                            Write(stringBuilder, jsonElement_Item);
                        }

                        stringBuilder.Append(']');
                        break;

                    case JsonValueKind.String:
                        string @string = jsonElement.GetString() ?? string.Empty;
                        stringBuilder.Append('s').Append(@string.Length.ToString(CultureInfo.InvariantCulture)).Append(':').Append(@string);
                        break;

                    case JsonValueKind.Number:
                        // The bits of the value rather than its text: the same on every runtime. -0 equals 0.
                        double value = jsonElement.GetDouble();
                        stringBuilder.Append('d').Append(BitConverter.DoubleToInt64Bits(value == 0 ? 0 : value).ToString("x16", CultureInfo.InvariantCulture));
                        break;

                    case JsonValueKind.True:
                        stringBuilder.Append('t');
                        break;

                    case JsonValueKind.False:
                        stringBuilder.Append('f');
                        break;

                    default:
                        stringBuilder.Append('n');
                        break;
                }
            }

            using JsonDocument jsonDocument = JsonDocument.Parse(jsonNode.ToJsonString());

            StringBuilder stringBuilder_Content = new();
            Write(stringBuilder_Content, jsonDocument.RootElement);

            return DiGi.GIS.Query.ContentHash(Encoding.UTF8.GetBytes(stringBuilder_Content.ToString()));
        }
    }
}
