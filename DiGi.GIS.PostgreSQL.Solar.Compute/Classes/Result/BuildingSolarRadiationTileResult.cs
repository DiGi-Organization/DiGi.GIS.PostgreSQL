using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.Solar.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Solar.Classes
{
    /// <summary>
    /// Represents what solving a <see cref="BuildingSolarRadiationTile"/> gave: the results to store and how every building and radius ended (DiGi.GIS.PostgreSQL#185).
    /// <para>Every count but <see cref="ProcessedBuildingCount"/> is of building and radius solves, not of buildings.</para>
    /// </summary>
    public class BuildingSolarRadiationTileResult : SerializableResult, IGISPostgreSQLSolarSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(BuildingSolarRadiationResults))]
        private readonly List<GIS.Classes.BuildingSolarRadiationResult>? buildingSolarRadiationResults;

        [JsonInclude, JsonPropertyName(nameof(CountyId))]
        private readonly int countyId;

        [JsonInclude, JsonPropertyName(nameof(FailedCount))]
        private readonly long failedCount;

        [JsonInclude, JsonPropertyName(nameof(FailureSamples))]
        private readonly List<string>? failureSamples;

        [JsonInclude, JsonPropertyName(nameof(NotSolvableCount))]
        private readonly long notSolvableCount;

        [JsonInclude, JsonPropertyName(nameof(OutOfMemoryCount))]
        private readonly long outOfMemoryCount;

        [JsonInclude, JsonPropertyName(nameof(OverCeilingCount))]
        private readonly long overCeilingCount;

        [JsonInclude, JsonPropertyName(nameof(ProcessedBuildingCount))]
        private readonly long processedBuildingCount;

        [JsonInclude, JsonPropertyName(nameof(SkippedExistingCount))]
        private readonly long skippedExistingCount;

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationTileResult"/> class.
        /// </summary>
        /// <param name="countyId">The id of the county part every result is filed under.</param>
        /// <param name="buildingSolarRadiationResults">The solved results, in job order. Each is cloned and null items are skipped.</param>
        /// <param name="processedBuildingCount">The number of buildings considered, whatever happened to them.</param>
        /// <param name="skippedExistingCount">The number of building and radius solves skipped because a result was already stored.</param>
        /// <param name="notSolvableCount">The number of building and radius solves stepped over because the building cannot be solved.</param>
        /// <param name="overCeilingCount">The number of building and radius solves stepped over because a ceiling was exceeded.</param>
        /// <param name="failedCount">The number of building and radius solves that failed or gave a result that cannot be stored.</param>
        /// <param name="failureSamples">A bounded sample of the failure descriptions.</param>
        /// <param name="outOfMemoryCount">The number of those failures that ran out of memory even when solved on their own (DiGi-Organization/DiGi.Node#59). 0 when none, or for a result stored before the count existed.</param>
        public BuildingSolarRadiationTileResult(
            int countyId,
            IEnumerable<GIS.Classes.BuildingSolarRadiationResult?>? buildingSolarRadiationResults,
            long processedBuildingCount,
            long skippedExistingCount,
            long notSolvableCount,
            long overCeilingCount,
            long failedCount,
            IEnumerable<string>? failureSamples,
            long outOfMemoryCount = 0)
        {
            this.countyId = countyId;
            this.processedBuildingCount = processedBuildingCount;
            this.skippedExistingCount = skippedExistingCount;
            this.notSolvableCount = notSolvableCount;
            this.outOfMemoryCount = outOfMemoryCount;
            this.overCeilingCount = overCeilingCount;
            this.failedCount = failedCount;
            this.failureSamples = failureSamples is null ? null : [.. failureSamples];

            if (buildingSolarRadiationResults is not null)
            {
                this.buildingSolarRadiationResults = [];
                foreach (GIS.Classes.BuildingSolarRadiationResult? buildingSolarRadiationResult in buildingSolarRadiationResults)
                {
                    if (Core.Query.Clone(buildingSolarRadiationResult) is GIS.Classes.BuildingSolarRadiationResult buildingSolarRadiationResult_Temp)
                    {
                        this.buildingSolarRadiationResults.Add(buildingSolarRadiationResult_Temp);
                    }
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationTileResult"/> class by copying an existing one.
        /// </summary>
        /// <param name="buildingSolarRadiationTileResult">The <see cref="BuildingSolarRadiationTileResult"/> to copy from.</param>
        public BuildingSolarRadiationTileResult(BuildingSolarRadiationTileResult? buildingSolarRadiationTileResult)
            : base(buildingSolarRadiationTileResult)
        {
            if (buildingSolarRadiationTileResult is not null)
            {
                countyId = buildingSolarRadiationTileResult.countyId;
                processedBuildingCount = buildingSolarRadiationTileResult.processedBuildingCount;
                skippedExistingCount = buildingSolarRadiationTileResult.skippedExistingCount;
                notSolvableCount = buildingSolarRadiationTileResult.notSolvableCount;
                outOfMemoryCount = buildingSolarRadiationTileResult.outOfMemoryCount;
                overCeilingCount = buildingSolarRadiationTileResult.overCeilingCount;
                failedCount = buildingSolarRadiationTileResult.failedCount;
                failureSamples = buildingSolarRadiationTileResult.FailureSamples;
                buildingSolarRadiationResults = buildingSolarRadiationTileResult.BuildingSolarRadiationResults;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationTileResult"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized data.</param>
        public BuildingSolarRadiationTileResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets clones of the solved results, in job order, or null.
        /// </summary>
        [JsonIgnore]
        public List<GIS.Classes.BuildingSolarRadiationResult>? BuildingSolarRadiationResults => GetBuildingSolarRadiationResults(true);

        /// <summary>
        /// Gets the id of the county part every result is filed under.
        /// </summary>
        [JsonIgnore]
        public int CountyId => countyId;

        /// <summary>
        /// Gets the number of building and radius solves that failed or gave a result that cannot be stored.
        /// </summary>
        [JsonIgnore]
        public long FailedCount => failedCount;

        /// <summary>
        /// Gets a copy of the bounded sample of failure descriptions, or null; the counts are never capped.
        /// </summary>
        [JsonIgnore]
        public List<string>? FailureSamples => failureSamples is null ? null : [.. failureSamples];

        /// <summary>
        /// Gets the number of building and radius solves stepped over because the building has no stored model, cannot be located, has no closed external envelope or has no weather.
        /// </summary>
        [JsonIgnore]
        public long NotSolvableCount => notSolvableCount;

        /// <summary>
        /// Gets the number of building and radius solves stepped over because the receiver ceiling or the caster triangle ceiling was exceeded.
        /// </summary>
        [JsonIgnore]
        public long OverCeilingCount => overCeilingCount;

        /// <summary>
        /// Gets the number of those failures that ran out of memory even when solved on their own (DiGi-Organization/DiGi.Node#59), or 0 for a result stored before the count existed.
        /// </summary>
        [JsonIgnore]
        public long OutOfMemoryCount => outOfMemoryCount;

        /// <summary>
        /// Gets the number of buildings considered, whatever happened to them.
        /// </summary>
        [JsonIgnore]
        public long ProcessedBuildingCount => processedBuildingCount;

        /// <summary>
        /// Gets the number of building and radius solves skipped because a result was already stored.
        /// </summary>
        [JsonIgnore]
        public long SkippedExistingCount => skippedExistingCount;

        /// <summary>
        /// Gets the number of building and radius results solved.
        /// </summary>
        [JsonIgnore]
        public long SolvedCount => buildingSolarRadiationResults?.Count ?? 0;

        /// <summary>
        /// Gets the solved results, as clones or as the stored instances.
        /// </summary>
        /// <param name="clone">True returns clones. False returns the stored instances in a new list; the caller must not change them.</param>
        /// <returns>The solved results, or null.</returns>
        public List<GIS.Classes.BuildingSolarRadiationResult>? GetBuildingSolarRadiationResults(bool clone)
        {
            if (buildingSolarRadiationResults is null)
            {
                return null;
            }

            if (!clone)
            {
                return [.. buildingSolarRadiationResults];
            }

            List<GIS.Classes.BuildingSolarRadiationResult> result = [];
            foreach (GIS.Classes.BuildingSolarRadiationResult buildingSolarRadiationResult in buildingSolarRadiationResults)
            {
                if (Core.Query.Clone(buildingSolarRadiationResult) is GIS.Classes.BuildingSolarRadiationResult buildingSolarRadiationResult_Temp)
                {
                    result.Add(buildingSolarRadiationResult_Temp);
                }
            }

            return result;
        }
    }
}
