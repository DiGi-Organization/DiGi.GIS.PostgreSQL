using DiGi.Core.Classes;
using DiGi.GIS.Enums;
using DiGi.GIS.PostgreSQL.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// How many buildings of one county partition have a footprint from one geometry source (DiGi-Organization/DiGi.GIS.PostgreSQL#165).
    /// </summary>
    public class Building2DGeometrySourceSummaryResult : SerializableResult, IGISPostgreSQLSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Count))]
        private readonly long count;

        [JsonInclude, JsonPropertyName(nameof(CountyId))]
        private readonly int countyId;

        [JsonInclude, JsonPropertyName(nameof(GeometrySource))]
        private readonly BuildingGeometrySource geometrySource;

        /// <summary>
        /// Initializes a new instance of the <see cref="Building2DGeometrySourceSummaryResult"/> class.
        /// </summary>
        /// <param name="countyId">The identifier of the county partition counted.</param>
        /// <param name="geometrySource">The geometry source counted; <see cref="BuildingGeometrySource.Undefined"/> for rows that state none.</param>
        /// <param name="count">The number of rows of the partition with that source.</param>
        public Building2DGeometrySourceSummaryResult(int countyId, BuildingGeometrySource geometrySource, long count)
        {
            this.countyId = countyId;
            this.geometrySource = geometrySource;
            this.count = count;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Building2DGeometrySourceSummaryResult"/> class by copying an existing one.
        /// </summary>
        /// <param name="building2DGeometrySourceSummaryResult">The <see cref="Building2DGeometrySourceSummaryResult"/> to copy from.</param>
        public Building2DGeometrySourceSummaryResult(Building2DGeometrySourceSummaryResult? building2DGeometrySourceSummaryResult)
            : base(building2DGeometrySourceSummaryResult)
        {
            if (building2DGeometrySourceSummaryResult is not null)
            {
                countyId = building2DGeometrySourceSummaryResult.countyId;
                geometrySource = building2DGeometrySourceSummaryResult.geometrySource;
                count = building2DGeometrySourceSummaryResult.count;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Building2DGeometrySourceSummaryResult"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized data.</param>
        public Building2DGeometrySourceSummaryResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of rows of the partition with <see cref="GeometrySource"/>.
        /// </summary>
        [JsonIgnore]
        public long Count => count;

        /// <summary>
        /// Gets the identifier of the county partition counted.
        /// </summary>
        [JsonIgnore]
        public int CountyId => countyId;

        /// <summary>
        /// Gets the geometry source counted; <see cref="BuildingGeometrySource.Undefined"/> for rows that state none, which includes rows not yet backfilled.
        /// </summary>
        [JsonIgnore]
        public BuildingGeometrySource GeometrySource => geometrySource;
    }
}
