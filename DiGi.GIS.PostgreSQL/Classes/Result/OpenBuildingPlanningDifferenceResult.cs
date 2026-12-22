using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// One dataset compared with BDOT10k over one spatial unit (DiGi.GIS.PostgreSQL#128; paper 01, result block 5 and figure R3): both sets of measures, the difference of the built-up area and whether it is significant.
    /// <para>A side with no footprint in the unit carries zero counts and areas, so a unit only one of the two fills is compared rather than dropped.</para>
    /// </summary>
    public class OpenBuildingPlanningDifferenceResult : SerializableResult, IGISPostgreSQLSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(AreaDifference))]
        private readonly double areaDifference;

        [JsonInclude, JsonPropertyName(nameof(BDOT))]
        private readonly OpenBuildingPlanningMeasureResult? bDOT;

        [JsonInclude, JsonPropertyName(nameof(Dataset))]
        private readonly OpenBuildingPlanningMeasureResult? dataset;

        [JsonInclude, JsonPropertyName(nameof(IsSignificant))]
        private readonly bool isSignificant;

        [JsonInclude, JsonPropertyName(nameof(RelativeDifference))]
        private readonly double? relativeDifference;

        [JsonInclude, JsonPropertyName(nameof(ShareDifference))]
        private readonly double shareDifference;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingPlanningDifferenceResult"/> class.
        /// </summary>
        /// <param name="dataset">The measures of the open dataset over the unit.</param>
        /// <param name="bDOT">The measures of BDOT10k over the same unit.</param>
        /// <param name="areaDifference">The dataset's built-up area less BDOT10k's, in square metres.</param>
        /// <param name="relativeDifference">The difference as a fraction of BDOT10k's area, or null where BDOT10k has none.</param>
        /// <param name="shareDifference">The difference as a fraction of the unit area.</param>
        /// <param name="isSignificant">Whether the difference passes the significance rule.</param>
        public OpenBuildingPlanningDifferenceResult(OpenBuildingPlanningMeasureResult? dataset, OpenBuildingPlanningMeasureResult? bDOT, double areaDifference, double? relativeDifference, double shareDifference, bool isSignificant)
        {
            this.dataset = Core.Query.Clone(dataset);
            this.bDOT = Core.Query.Clone(bDOT);
            this.areaDifference = areaDifference;
            this.relativeDifference = relativeDifference;
            this.shareDifference = shareDifference;
            this.isSignificant = isSignificant;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingPlanningDifferenceResult"/> class by copying an existing one.
        /// </summary>
        /// <param name="openBuildingPlanningDifferenceResult">The <see cref="OpenBuildingPlanningDifferenceResult"/> to copy from.</param>
        public OpenBuildingPlanningDifferenceResult(OpenBuildingPlanningDifferenceResult? openBuildingPlanningDifferenceResult)
            : base(openBuildingPlanningDifferenceResult)
        {
            if (openBuildingPlanningDifferenceResult is not null)
            {
                dataset = Core.Query.Clone(openBuildingPlanningDifferenceResult.dataset);
                bDOT = Core.Query.Clone(openBuildingPlanningDifferenceResult.bDOT);
                areaDifference = openBuildingPlanningDifferenceResult.areaDifference;
                relativeDifference = openBuildingPlanningDifferenceResult.relativeDifference;
                shareDifference = openBuildingPlanningDifferenceResult.shareDifference;
                isSignificant = openBuildingPlanningDifferenceResult.isSignificant;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingPlanningDifferenceResult"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized result.</param>
        public OpenBuildingPlanningDifferenceResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the dataset's built-up area less BDOT10k's, in square metres.
        /// </summary>
        [JsonIgnore]
        public double AreaDifference => areaDifference;

        /// <summary>
        /// Gets the measures of BDOT10k over the unit.
        /// </summary>
        [JsonIgnore]
        public OpenBuildingPlanningMeasureResult? BDOT => Core.Query.Clone(bDOT);

        /// <summary>
        /// Gets the measures of the open dataset over the unit.
        /// </summary>
        [JsonIgnore]
        public OpenBuildingPlanningMeasureResult? Dataset => Core.Query.Clone(dataset);

        /// <summary>
        /// Gets whether the difference passes the significance rule.
        /// </summary>
        [JsonIgnore]
        public bool IsSignificant => isSignificant;

        /// <summary>
        /// Gets the difference as a fraction of BDOT10k's built-up area, or null where BDOT10k has none.
        /// </summary>
        [JsonIgnore]
        public double? RelativeDifference => relativeDifference;

        /// <summary>
        /// Gets the difference as a fraction of the unit area.
        /// </summary>
        [JsonIgnore]
        public double ShareDifference => shareDifference;
    }
}
