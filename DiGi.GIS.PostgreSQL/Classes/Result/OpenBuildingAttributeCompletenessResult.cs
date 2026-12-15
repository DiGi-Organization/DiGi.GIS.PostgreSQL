using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// One row of the attribute completeness read of the open building footprint tables (DiGi.GIS.PostgreSQL#160): how many rows one county part and one normalised primary source hold, and how complete the values under <c>object -&gt; 'Attributes'</c> are for one attribute key.
    /// <para>Where the map defines a source flag for the key, <see cref="MeasuredCount"/> + <see cref="EstimatedCount"/> + <see cref="UnknownCount"/> equals <see cref="NonNullCount"/>, and <see cref="NonNullCount"/> never exceeds <see cref="RowCount"/>. Where it defines none, all three flag counts are <c>null</c> - not zero: the dataset marks no value as measured or estimated (unknown, never zero).</para>
    /// </summary>
    public class OpenBuildingAttributeCompletenessResult : SerializableResult, IGISPostgreSQLSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(AttributeKey))]
        private readonly string? attributeKey;

        [JsonInclude, JsonPropertyName(nameof(AttributeRole))]
        private readonly string? attributeRole;

        [JsonInclude, JsonPropertyName(nameof(CountyId))]
        private readonly int countyId;

        [JsonInclude, JsonPropertyName(nameof(EstimatedCount))]
        private readonly long? estimatedCount;

        [JsonInclude, JsonPropertyName(nameof(MeasuredCount))]
        private readonly long? measuredCount;

        [JsonInclude, JsonPropertyName(nameof(NonNullCount))]
        private readonly long nonNullCount;

        [JsonInclude, JsonPropertyName(nameof(PrimarySource))]
        private readonly string? primarySource;

        [JsonInclude, JsonPropertyName(nameof(RowCount))]
        private readonly long rowCount;

        [JsonInclude, JsonPropertyName(nameof(UnknownCount))]
        private readonly long? unknownCount;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingAttributeCompletenessResult"/> class.
        /// </summary>
        /// <param name="countyId">The identifier of the county part the row counts.</param>
        /// <param name="primarySource">The normalised origin of the rows counted, from the <c>Constants.PrimarySource</c> vocabulary.</param>
        /// <param name="attributeKey">The key under <c>object -&gt; 'Attributes'</c> that is counted.</param>
        /// <param name="attributeRole">The paper role of the attribute, a <c>Constants.OpenBuildingAttributeRole</c> value, or <c>null</c> when the key has no role.</param>
        /// <param name="rowCount">The number of rows in this county part and primary source; every attribute key of the group repeats it.</param>
        /// <param name="nonNullCount">The rows whose value for <paramref name="attributeKey"/> is present and not a JSON null.</param>
        /// <param name="measuredCount">Of <paramref name="nonNullCount"/>, the rows whose flag value is in the map's measured set; <c>null</c> when the map defines no flag for the key.</param>
        /// <param name="estimatedCount">Of <paramref name="nonNullCount"/>, the rows whose flag value is in the map's estimated set; <c>null</c> when no flag is defined.</param>
        /// <param name="unknownCount"><paramref name="nonNullCount"/> minus <paramref name="measuredCount"/> minus <paramref name="estimatedCount"/>, the rows whose flag is absent or unrecognised; <c>null</c> when no flag is defined.</param>
        public OpenBuildingAttributeCompletenessResult(
            int countyId,
            string? primarySource,
            string? attributeKey,
            string? attributeRole,
            long rowCount,
            long nonNullCount,
            long? measuredCount,
            long? estimatedCount,
            long? unknownCount)
        {
            this.countyId = countyId;
            this.primarySource = primarySource;
            this.attributeKey = attributeKey;
            this.attributeRole = attributeRole;
            this.rowCount = rowCount;
            this.nonNullCount = nonNullCount;
            this.measuredCount = measuredCount;
            this.estimatedCount = estimatedCount;
            this.unknownCount = unknownCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingAttributeCompletenessResult"/> class by copying an existing one.
        /// </summary>
        /// <param name="openBuildingAttributeCompletenessResult">The <see cref="OpenBuildingAttributeCompletenessResult"/> to copy from.</param>
        public OpenBuildingAttributeCompletenessResult(OpenBuildingAttributeCompletenessResult? openBuildingAttributeCompletenessResult)
            : base(openBuildingAttributeCompletenessResult)
        {
            if (openBuildingAttributeCompletenessResult is not null)
            {
                attributeKey = openBuildingAttributeCompletenessResult.attributeKey;
                attributeRole = openBuildingAttributeCompletenessResult.attributeRole;
                countyId = openBuildingAttributeCompletenessResult.countyId;
                estimatedCount = openBuildingAttributeCompletenessResult.estimatedCount;
                measuredCount = openBuildingAttributeCompletenessResult.measuredCount;
                nonNullCount = openBuildingAttributeCompletenessResult.nonNullCount;
                primarySource = openBuildingAttributeCompletenessResult.primarySource;
                rowCount = openBuildingAttributeCompletenessResult.rowCount;
                unknownCount = openBuildingAttributeCompletenessResult.unknownCount;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingAttributeCompletenessResult"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized data.</param>
        public OpenBuildingAttributeCompletenessResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the key under <c>object -&gt; 'Attributes'</c> that is counted.
        /// </summary>
        [JsonIgnore]
        public string? AttributeKey => attributeKey;

        /// <summary>
        /// Gets the paper role of the attribute, a <c>Constants.OpenBuildingAttributeRole</c> value, or <c>null</c> when the key has no role.
        /// </summary>
        [JsonIgnore]
        public string? AttributeRole => attributeRole;

        /// <summary>
        /// Gets the identifier of the county part the row counts.
        /// </summary>
        [JsonIgnore]
        public int CountyId => countyId;

        /// <summary>
        /// Gets, of <see cref="NonNullCount"/>, the rows whose flag value is in the map's estimated set; <c>null</c> when no flag is defined.
        /// </summary>
        [JsonIgnore]
        public long? EstimatedCount => estimatedCount;

        /// <summary>
        /// Gets, of <see cref="NonNullCount"/>, the rows whose flag value is in the map's measured set; <c>null</c> when no flag is defined.
        /// </summary>
        [JsonIgnore]
        public long? MeasuredCount => measuredCount;

        /// <summary>
        /// Gets the rows whose value for <see cref="AttributeKey"/> is present and not a JSON null.
        /// </summary>
        [JsonIgnore]
        public long NonNullCount => nonNullCount;

        /// <summary>
        /// Gets the normalised origin of the rows counted, from the <c>Constants.PrimarySource</c> vocabulary.
        /// </summary>
        [JsonIgnore]
        public string? PrimarySource => primarySource;

        /// <summary>
        /// Gets the number of rows in this county part and primary source; every attribute key of the group repeats it.
        /// </summary>
        [JsonIgnore]
        public long RowCount => rowCount;

        /// <summary>
        /// Gets <see cref="NonNullCount"/> minus <see cref="MeasuredCount"/> minus <see cref="EstimatedCount"/>, the rows whose flag is absent or unrecognised; <c>null</c> when no flag is defined.
        /// </summary>
        [JsonIgnore]
        public long? UnknownCount => unknownCount;
    }
}
