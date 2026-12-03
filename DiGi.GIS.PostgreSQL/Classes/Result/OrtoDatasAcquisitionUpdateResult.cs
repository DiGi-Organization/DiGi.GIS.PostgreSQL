using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// The outcome of an acquisition-date backfill of <c>orto_datas</c> (<see cref="Modify.UpdateOrtoDatasAcquisitionAsync"/>): the rows and images read, the rows whose acquisition rows (<c>orto_data_acquisition</c>) were written, and how many images an index sheet dated.
    /// <para>Since DiGi.GIS.PostgreSQL#178 it also says what the walk could not read: <see cref="Skipped"/> rows whose stored series the server could not read (<c>XX001</c>) and <see cref="FailedCountyIds"/>, the parts a server read error stopped before their end. A result saved before then reads both as empty.</para>
    /// </summary>
    public class OrtoDatasAcquisitionUpdateResult : SerializableResult, IGISPostgreSQLSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Changed))]
        private readonly long changed;

        [JsonInclude, JsonPropertyName(nameof(CountyIds))]
        private readonly List<int>? countyIds;

        [JsonInclude, JsonPropertyName(nameof(Dated))]
        private readonly long dated;

        [JsonInclude, JsonPropertyName(nameof(FailedCountyIds))]
        private readonly List<int>? failedCountyIds;

        [JsonInclude, JsonPropertyName(nameof(Images))]
        private readonly long images;

        [JsonInclude, JsonPropertyName(nameof(Rows))]
        private readonly long rows;

        [JsonInclude, JsonPropertyName(nameof(Sheets))]
        private readonly long sheets;

        [JsonInclude, JsonPropertyName(nameof(Skipped))]
        private readonly long skipped;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasAcquisitionUpdateResult"/> class.
        /// </summary>
        /// <param name="countyIds">The county parts walked.</param>
        /// <param name="sheets">The index sheets read for those parts.</param>
        /// <param name="rows">The <c>orto_datas</c> rows read.</param>
        /// <param name="changed">The rows whose acquisition rows were inserted or changed.</param>
        /// <param name="images">The images of the rows read.</param>
        /// <param name="dated">The images an index sheet dated after the backfill; the rest stay undated.</param>
        /// <param name="skipped">The rows skipped because the server could not read their stored series (<c>XX001</c>).</param>
        /// <param name="failedCountyIds">The county parts a server read error stopped before their end, or null when none did.</param>
        public OrtoDatasAcquisitionUpdateResult(
            IEnumerable<int>? countyIds,
            long sheets,
            long rows,
            long changed,
            long images,
            long dated,
            long skipped = 0,
            IEnumerable<int>? failedCountyIds = null)
        {
            this.countyIds = countyIds is null ? null : [.. countyIds];
            this.sheets = sheets;
            this.rows = rows;
            this.changed = changed;
            this.images = images;
            this.dated = dated;
            this.skipped = skipped;
            this.failedCountyIds = failedCountyIds is null ? null : [.. failedCountyIds];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasAcquisitionUpdateResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="ortoDatasAcquisitionUpdateResult">The instance to copy.</param>
        public OrtoDatasAcquisitionUpdateResult(OrtoDatasAcquisitionUpdateResult? ortoDatasAcquisitionUpdateResult)
            : base(ortoDatasAcquisitionUpdateResult)
        {
            if (ortoDatasAcquisitionUpdateResult is not null)
            {
                countyIds = ortoDatasAcquisitionUpdateResult.countyIds is null ? null : new List<int>(ortoDatasAcquisitionUpdateResult.countyIds);
                sheets = ortoDatasAcquisitionUpdateResult.sheets;
                rows = ortoDatasAcquisitionUpdateResult.rows;
                changed = ortoDatasAcquisitionUpdateResult.changed;
                images = ortoDatasAcquisitionUpdateResult.images;
                dated = ortoDatasAcquisitionUpdateResult.dated;
                skipped = ortoDatasAcquisitionUpdateResult.skipped;
                failedCountyIds = ortoDatasAcquisitionUpdateResult.failedCountyIds is null ? null : new List<int>(ortoDatasAcquisitionUpdateResult.failedCountyIds);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrtoDatasAcquisitionUpdateResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object.</param>
        public OrtoDatasAcquisitionUpdateResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the rows whose acquisition rows were inserted or changed; <c>orto_datas</c> itself is never written.
        /// </summary>
        [JsonIgnore]
        public long Changed => changed;

        /// <summary>
        /// Gets the county parts walked.
        /// </summary>
        [JsonIgnore]
        public List<int>? CountyIds => countyIds is null ? null : new List<int>(countyIds);

        /// <summary>
        /// Gets the images an index sheet dated after the backfill.
        /// </summary>
        [JsonIgnore]
        public long Dated => dated;

        /// <summary>
        /// Gets the county parts a server read error (<see cref="Query.IsDataCorrupted(System.Exception?)"/>) stopped before their end, or null when none did; their rows read before the error are written, the rest are not (DiGi.GIS.PostgreSQL#178).
        /// </summary>
        [JsonIgnore]
        public List<int>? FailedCountyIds => failedCountyIds is null ? null : new List<int>(failedCountyIds);

        /// <summary>
        /// Gets the images of the rows read.
        /// </summary>
        [JsonIgnore]
        public long Images => images;

        /// <summary>
        /// Gets the <c>orto_datas</c> rows read.
        /// </summary>
        [JsonIgnore]
        public long Rows => rows;

        /// <summary>
        /// Gets the index sheets read for the parts walked.
        /// </summary>
        [JsonIgnore]
        public long Sheets => sheets;

        /// <summary>
        /// Gets the rows skipped because the server could not read their stored series even after the retries (<c>XX001</c>); each is logged with its county part, id and reference, and none is counted in <see cref="Rows"/> (DiGi.GIS.PostgreSQL#178).
        /// </summary>
        [JsonIgnore]
        public long Skipped => skipped;
    }
}
