using DiGi.Core.Classes;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Solar.Classes
{
    /// <summary>
    /// Provides the values one solar radiation solve of a <see cref="BuildingSolarRadiationTile"/> runs with, whoever calls it (DiGi.GIS.PostgreSQL#185).
    /// <para>The caller validates them; the solve does not check ranges. The defaults are those of <see cref="PostgreSQLBuildingSolarRadiationSolveOptions"/>.</para>
    /// </summary>
    public class BuildingSolarRadiationSolveOptions : SerializableOptions
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationSolveOptions"/> class.
        /// </summary>
        public BuildingSolarRadiationSolveOptions()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationSolveOptions"/> class by copying an existing one.
        /// </summary>
        /// <param name="buildingSolarRadiationSolveOptions">The <see cref="BuildingSolarRadiationSolveOptions"/> to copy from.</param>
        public BuildingSolarRadiationSolveOptions(BuildingSolarRadiationSolveOptions? buildingSolarRadiationSolveOptions)
            : base(buildingSolarRadiationSolveOptions)
        {
            if (buildingSolarRadiationSolveOptions is not null)
            {
                BuildingBatchSize = buildingSolarRadiationSolveOptions.BuildingBatchSize;
                BuildingCountMax = buildingSolarRadiationSolveOptions.BuildingCountMax;
                CasterTriangleCountMax = buildingSolarRadiationSolveOptions.CasterTriangleCountMax;
                MaxDegreeOfParallelism = buildingSolarRadiationSolveOptions.MaxDegreeOfParallelism;
                Radii = buildingSolarRadiationSolveOptions.Radii == null ? null : [.. buildingSolarRadiationSolveOptions.Radii];
                ReceiverCountMax = buildingSolarRadiationSolveOptions.ReceiverCountMax;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationSolveOptions"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized data.</param>
        public BuildingSolarRadiationSolveOptions(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets or sets the number of buildings solved together, after which the progress is reported. Values below 1 are treated as 1.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(BuildingBatchSize))]
        public int BuildingBatchSize { get; set; } = 100;

        /// <summary>
        /// Gets or sets the largest number of buildings with a pending radius that are solved, taken in tile order; null solves all of them and values below 1 are treated as 1.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(BuildingCountMax))]
        public int? BuildingCountMax { get; set; } = null;

        /// <summary>
        /// Gets or sets the largest number of shading-only triangles one solve is run against; above it the building is skipped for that radius and counted.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(CasterTriangleCountMax))]
        public int CasterTriangleCountMax { get; set; } = 32_000;

        /// <summary>
        /// Gets or sets the largest number of work items run at once; 0 or less uses half the logical processors. The results do not depend on it.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MaxDegreeOfParallelism))]
        public int MaxDegreeOfParallelism { get; set; } = 0;

        /// <summary>
        /// Gets or sets the neighbour radii, in m, every building is solved for; each is rounded to 0.1 m and a negative or non-finite one is ignored. Null or empty solves nothing.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(Radii))]
        public List<double>? Radii { get; set; } = [0, 50, 100];

        /// <summary>
        /// Gets or sets the largest number of receiving surfaces of a building that is solved; above it the building is skipped and counted.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(ReceiverCountMax))]
        public int ReceiverCountMax { get; set; } = 400;
    }
}
