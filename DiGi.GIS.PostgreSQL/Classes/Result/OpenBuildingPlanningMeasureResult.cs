using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.Enums;
using DiGi.GIS.PostgreSQL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// The planning measures of one dataset over one spatial unit (DiGi.GIS.PostgreSQL#128; paper 01, result block 5): built-up area, footprint-to-footprint distance to the nearest building and roof area.
    /// <para>A footprint belongs to a unit, for counting, distances and roof area, when its interior point lies in the unit; its area is clipped to the unit, so a footprint crossing a boundary is split between the units and never counted twice.</para>
    /// <para>The roof area of a flat LoD1 roof is the footprint area (<see cref="FootprintArea"/>). The LoD2 values cover the footprints for which an LoD2 model is known: BDOT10k buildings with an LoD2 CityGML model, and dataset footprints matched one-to-one to such a building (DiGi.GIS.PostgreSQL#127).</para>
    /// </summary>
    public class OpenBuildingPlanningMeasureResult : SerializableResult, IGISPostgreSQLSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(BuildingCount))]
        private readonly long buildingCount;

        [JsonInclude, JsonPropertyName(nameof(CellSize))]
        private readonly int? cellSize;

        [JsonInclude, JsonPropertyName(nameof(CellX))]
        private readonly int? cellX;

        [JsonInclude, JsonPropertyName(nameof(CellY))]
        private readonly int? cellY;

        [JsonInclude, JsonPropertyName(nameof(ComputedAt))]
        private readonly DateTimeOffset? computedAt;

        [JsonInclude, JsonPropertyName(nameof(CountyId))]
        private readonly int countyId;

        [JsonInclude, JsonPropertyName(nameof(Coverage))]
        private readonly double coverage;

        [JsonInclude, JsonPropertyName(nameof(DatasetId))]
        private readonly int? datasetId;

        [JsonInclude, JsonPropertyName(nameof(DatasetKey))]
        private readonly string? datasetKey;

        [JsonInclude, JsonPropertyName(nameof(FootprintArea))]
        private readonly double footprintArea;

        [JsonInclude, JsonPropertyName(nameof(LoD2BuildingCount))]
        private readonly long loD2BuildingCount;

        [JsonInclude, JsonPropertyName(nameof(LoD2FootprintArea))]
        private readonly double loD2FootprintArea;

        [JsonInclude, JsonPropertyName(nameof(LoD2RoofArea))]
        private readonly double loD2RoofArea;

        [JsonInclude, JsonPropertyName(nameof(MaxSearchDistance))]
        private readonly double maxSearchDistance;

        [JsonInclude, JsonPropertyName(nameof(MinArea))]
        private readonly double minArea;

        [JsonInclude, JsonPropertyName(nameof(NearestBeyondCount))]
        private readonly long nearestBeyondCount;

        [JsonInclude, JsonPropertyName(nameof(NearestCount))]
        private readonly long nearestCount;

        [JsonInclude, JsonPropertyName(nameof(NearestEdgeCount))]
        private readonly long nearestEdgeCount;

        [JsonInclude, JsonPropertyName(nameof(NearestHistogram))]
        private readonly List<long>? nearestHistogram;

        [JsonInclude, JsonPropertyName(nameof(NearestMedian))]
        private readonly double? nearestMedian;

        [JsonInclude, JsonPropertyName(nameof(NearestNonTouchingMedian))]
        private readonly double? nearestNonTouchingMedian;

        [JsonInclude, JsonPropertyName(nameof(NearestP10))]
        private readonly double? nearestP10;

        [JsonInclude, JsonPropertyName(nameof(NearestP90))]
        private readonly double? nearestP90;

        [JsonInclude, JsonPropertyName(nameof(NearestZeroCount))]
        private readonly long nearestZeroCount;

        [JsonInclude, JsonPropertyName(nameof(UnitArea))]
        private readonly double unitArea;

        [JsonInclude, JsonPropertyName(nameof(UnitId))]
        private readonly int? unitId;

        [JsonInclude, JsonPropertyName(nameof(UnitType))]
        private readonly PlanningMeasureUnitType unitType;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingPlanningMeasureResult"/> class.
        /// </summary>
        /// <param name="countyId">The identifier of the county part the unit is filed under.</param>
        /// <param name="datasetKey">The dataset key, or <c>bdot10k</c> for BDOT10k.</param>
        /// <param name="datasetId">The <c>building_dataset</c> register row of the footprints, or null for BDOT10k.</param>
        /// <param name="unitType">The kind of unit.</param>
        /// <param name="unitId">The county part or municipality identifier, or null for a grid cell.</param>
        /// <param name="cellSize">The grid cell size in metres, or null for an administrative unit.</param>
        /// <param name="cellX">The grid column of the cell, or null for an administrative unit.</param>
        /// <param name="cellY">The grid row of the cell, or null for an administrative unit.</param>
        /// <param name="minArea">The footprint area in square metres below which a footprint was left out.</param>
        /// <param name="maxSearchDistance">The cap in metres of the nearest-building search.</param>
        /// <param name="unitArea">The area of the unit in square metres.</param>
        /// <param name="coverage">The share of the unit that lies inside the scope of the run, between 0 and 1.</param>
        /// <param name="buildingCount">The number of footprints whose interior point lies in the unit.</param>
        /// <param name="footprintArea">The footprint area inside the unit in square metres.</param>
        /// <param name="nearestCount">How many distances the percentiles and the histogram are computed from.</param>
        /// <param name="nearestBeyondCount">How many of them have no neighbour within the search cap and enter at the cap.</param>
        /// <param name="nearestEdgeCount">How many footprints are left out of the distances because their neighbour may lie outside the scope.</param>
        /// <param name="nearestZeroCount">How many distances are zero: touching or overlapping footprints.</param>
        /// <param name="nearestMedian">The median distance to the nearest building in metres, or null when there is none.</param>
        /// <param name="nearestP10">The 10th percentile of the distance in metres, or null when there is none.</param>
        /// <param name="nearestP90">The 90th percentile of the distance in metres, or null when there is none.</param>
        /// <param name="nearestNonTouchingMedian">The median of the distances above zero in metres, or null when there is none.</param>
        /// <param name="nearestHistogram">The distance counts per bin of <see cref="Constants.OpenBuildingPlanningMeasure.NearestDistanceBounds"/>.</param>
        /// <param name="loD2BuildingCount">How many counted footprints have an LoD2 roof.</param>
        /// <param name="loD2FootprintArea">The footprint area of those footprints in square metres: the LoD1 roof of the same buildings.</param>
        /// <param name="loD2RoofArea">The LoD2 roof surface area of those footprints in square metres.</param>
        /// <param name="computedAt">When the row was stored, or null for a row that was not stored.</param>
        public OpenBuildingPlanningMeasureResult(
            int countyId,
            string? datasetKey,
            int? datasetId,
            PlanningMeasureUnitType unitType,
            int? unitId,
            int? cellSize,
            int? cellX,
            int? cellY,
            double minArea,
            double maxSearchDistance,
            double unitArea,
            double coverage,
            long buildingCount,
            double footprintArea,
            long nearestCount,
            long nearestBeyondCount,
            long nearestEdgeCount,
            long nearestZeroCount,
            double? nearestMedian,
            double? nearestP10,
            double? nearestP90,
            double? nearestNonTouchingMedian,
            IEnumerable<long>? nearestHistogram,
            long loD2BuildingCount,
            double loD2FootprintArea,
            double loD2RoofArea,
            DateTimeOffset? computedAt = null)
        {
            this.countyId = countyId;
            this.datasetKey = datasetKey;
            this.datasetId = datasetId;
            this.unitType = unitType;
            this.unitId = unitId;
            this.cellSize = cellSize;
            this.cellX = cellX;
            this.cellY = cellY;
            this.minArea = minArea;
            this.maxSearchDistance = maxSearchDistance;
            this.unitArea = unitArea;
            this.coverage = coverage;
            this.buildingCount = buildingCount;
            this.footprintArea = footprintArea;
            this.nearestCount = nearestCount;
            this.nearestBeyondCount = nearestBeyondCount;
            this.nearestEdgeCount = nearestEdgeCount;
            this.nearestZeroCount = nearestZeroCount;
            this.nearestMedian = nearestMedian;
            this.nearestP10 = nearestP10;
            this.nearestP90 = nearestP90;
            this.nearestNonTouchingMedian = nearestNonTouchingMedian;
            this.nearestHistogram = nearestHistogram is null ? null : [.. nearestHistogram];
            this.loD2BuildingCount = loD2BuildingCount;
            this.loD2FootprintArea = loD2FootprintArea;
            this.loD2RoofArea = loD2RoofArea;
            this.computedAt = computedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingPlanningMeasureResult"/> class by copying an existing one.
        /// </summary>
        /// <param name="openBuildingPlanningMeasureResult">The <see cref="OpenBuildingPlanningMeasureResult"/> to copy from.</param>
        public OpenBuildingPlanningMeasureResult(OpenBuildingPlanningMeasureResult? openBuildingPlanningMeasureResult)
            : base(openBuildingPlanningMeasureResult)
        {
            if (openBuildingPlanningMeasureResult is not null)
            {
                countyId = openBuildingPlanningMeasureResult.countyId;
                datasetKey = openBuildingPlanningMeasureResult.datasetKey;
                datasetId = openBuildingPlanningMeasureResult.datasetId;
                unitType = openBuildingPlanningMeasureResult.unitType;
                unitId = openBuildingPlanningMeasureResult.unitId;
                cellSize = openBuildingPlanningMeasureResult.cellSize;
                cellX = openBuildingPlanningMeasureResult.cellX;
                cellY = openBuildingPlanningMeasureResult.cellY;
                minArea = openBuildingPlanningMeasureResult.minArea;
                maxSearchDistance = openBuildingPlanningMeasureResult.maxSearchDistance;
                unitArea = openBuildingPlanningMeasureResult.unitArea;
                coverage = openBuildingPlanningMeasureResult.coverage;
                buildingCount = openBuildingPlanningMeasureResult.buildingCount;
                footprintArea = openBuildingPlanningMeasureResult.footprintArea;
                nearestCount = openBuildingPlanningMeasureResult.nearestCount;
                nearestBeyondCount = openBuildingPlanningMeasureResult.nearestBeyondCount;
                nearestEdgeCount = openBuildingPlanningMeasureResult.nearestEdgeCount;
                nearestZeroCount = openBuildingPlanningMeasureResult.nearestZeroCount;
                nearestMedian = openBuildingPlanningMeasureResult.nearestMedian;
                nearestP10 = openBuildingPlanningMeasureResult.nearestP10;
                nearestP90 = openBuildingPlanningMeasureResult.nearestP90;
                nearestNonTouchingMedian = openBuildingPlanningMeasureResult.nearestNonTouchingMedian;
                nearestHistogram = openBuildingPlanningMeasureResult.nearestHistogram is null ? null : [.. openBuildingPlanningMeasureResult.nearestHistogram];
                loD2BuildingCount = openBuildingPlanningMeasureResult.loD2BuildingCount;
                loD2FootprintArea = openBuildingPlanningMeasureResult.loD2FootprintArea;
                loD2RoofArea = openBuildingPlanningMeasureResult.loD2RoofArea;
                computedAt = openBuildingPlanningMeasureResult.computedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingPlanningMeasureResult"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized result.</param>
        public OpenBuildingPlanningMeasureResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of footprints whose interior point lies in the unit.
        /// </summary>
        [JsonIgnore]
        public long BuildingCount => buildingCount;

        /// <summary>
        /// Gets the grid cell size in metres, or null for an administrative unit.
        /// </summary>
        [JsonIgnore]
        public int? CellSize => cellSize;

        /// <summary>
        /// Gets the grid column of the cell, or null for an administrative unit.
        /// </summary>
        [JsonIgnore]
        public int? CellX => cellX;

        /// <summary>
        /// Gets the grid row of the cell, or null for an administrative unit.
        /// </summary>
        [JsonIgnore]
        public int? CellY => cellY;

        /// <summary>
        /// Gets when the row was stored, or null for a row that was not stored.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ComputedAt => computedAt;

        /// <summary>
        /// Gets the identifier of the county part the unit is filed under.
        /// </summary>
        [JsonIgnore]
        public int CountyId => countyId;

        /// <summary>
        /// Gets the share of the unit that lies inside the scope of the run, between 0 and 1.
        /// </summary>
        [JsonIgnore]
        public double Coverage => coverage;

        /// <summary>
        /// Gets the <c>building_dataset</c> register row of the footprints, or null for BDOT10k.
        /// </summary>
        [JsonIgnore]
        public int? DatasetId => datasetId;

        /// <summary>
        /// Gets the dataset key, or <c>bdot10k</c> for BDOT10k.
        /// </summary>
        [JsonIgnore]
        public string? DatasetKey => datasetKey;

        /// <summary>
        /// Gets the footprint area inside the unit in square metres; also the roof area of flat LoD1 roofs.
        /// </summary>
        [JsonIgnore]
        public double FootprintArea => footprintArea;

        /// <summary>
        /// Gets how many counted footprints have an LoD2 roof.
        /// </summary>
        [JsonIgnore]
        public long LoD2BuildingCount => loD2BuildingCount;

        /// <summary>
        /// Gets the footprint area of the footprints with an LoD2 roof in square metres: the LoD1 roof of the same buildings.
        /// </summary>
        [JsonIgnore]
        public double LoD2FootprintArea => loD2FootprintArea;

        /// <summary>
        /// Gets the LoD2 roof surface area of the footprints with an LoD2 roof in square metres.
        /// </summary>
        [JsonIgnore]
        public double LoD2RoofArea => loD2RoofArea;

        /// <summary>
        /// Gets the cap in metres of the nearest-building search.
        /// </summary>
        [JsonIgnore]
        public double MaxSearchDistance => maxSearchDistance;

        /// <summary>
        /// Gets the footprint area in square metres below which a footprint was left out.
        /// </summary>
        [JsonIgnore]
        public double MinArea => minArea;

        /// <summary>
        /// Gets how many distances have no neighbour within the search cap and enter at the cap.
        /// </summary>
        [JsonIgnore]
        public long NearestBeyondCount => nearestBeyondCount;

        /// <summary>
        /// Gets how many distances the percentiles and the histogram are computed from.
        /// </summary>
        [JsonIgnore]
        public long NearestCount => nearestCount;

        /// <summary>
        /// Gets how many footprints are left out of the distances because their neighbour may lie outside the scope.
        /// </summary>
        [JsonIgnore]
        public long NearestEdgeCount => nearestEdgeCount;

        /// <summary>
        /// Gets the distance counts per bin of <see cref="Constants.OpenBuildingPlanningMeasure.NearestDistanceBounds"/>.
        /// </summary>
        [JsonIgnore]
        public List<long>? NearestHistogram => nearestHistogram is null ? null : [.. nearestHistogram];

        /// <summary>
        /// Gets the median distance to the nearest building in metres, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public double? NearestMedian => nearestMedian;

        /// <summary>
        /// Gets the median distance to the nearest building over the footprints that touch none - the distances above zero - in metres, or null when there is none. Read it with the touching share, <see cref="NearestZeroCount"/> / <see cref="NearestCount"/>: in a dense area half the footprints touch and <see cref="NearestMedian"/> is 0.
        /// </summary>
        [JsonIgnore]
        public double? NearestNonTouchingMedian => nearestNonTouchingMedian;

        /// <summary>
        /// Gets the 10th percentile of the distance to the nearest building in metres, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public double? NearestP10 => nearestP10;

        /// <summary>
        /// Gets the 90th percentile of the distance to the nearest building in metres, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public double? NearestP90 => nearestP90;

        /// <summary>
        /// Gets how many distances are zero: touching or overlapping footprints.
        /// </summary>
        [JsonIgnore]
        public long NearestZeroCount => nearestZeroCount;

        /// <summary>
        /// Gets the area of the unit in square metres.
        /// </summary>
        [JsonIgnore]
        public double UnitArea => unitArea;

        /// <summary>
        /// Gets the county part or municipality identifier, or null for a grid cell.
        /// </summary>
        [JsonIgnore]
        public int? UnitId => unitId;

        /// <summary>
        /// Gets the kind of unit.
        /// </summary>
        [JsonIgnore]
        public PlanningMeasureUnitType UnitType => unitType;
    }
}
