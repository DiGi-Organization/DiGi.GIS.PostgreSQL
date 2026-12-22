using DiGi.Core.Classes;
using DiGi.Geometry.Planar.Classes;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// Provides options for computing the planning measures of BDOT10k and the open building datasets (DiGi.GIS.PostgreSQL#128).
    /// <para>The scope is exactly one of <see cref="CountyIds"/> or <see cref="BoundingBox2D"/>. Either way the run works in whole county groups - every sibling part of a multi-part county together - and the union of the groups is the area covered: every dataset, BDOT10k included, is read for it alone, so the datasets are compared over the same ground.</para>
    /// </summary>
    public class PostgreSQLOpenBuildingPlanningMeasureTaskOptions : SerializableOptions
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLOpenBuildingPlanningMeasureTaskOptions"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object containing the options.</param>
        public PostgreSQLOpenBuildingPlanningMeasureTaskOptions(JsonObject jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLOpenBuildingPlanningMeasureTaskOptions"/> class.
        /// </summary>
        public PostgreSQLOpenBuildingPlanningMeasureTaskOptions()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLOpenBuildingPlanningMeasureTaskOptions"/> class by copying another instance.
        /// </summary>
        /// <param name="postgreSQLOpenBuildingPlanningMeasureTaskOptions">The source options to copy.</param>
        public PostgreSQLOpenBuildingPlanningMeasureTaskOptions(PostgreSQLOpenBuildingPlanningMeasureTaskOptions postgreSQLOpenBuildingPlanningMeasureTaskOptions)
            : base(postgreSQLOpenBuildingPlanningMeasureTaskOptions)
        {
            if (postgreSQLOpenBuildingPlanningMeasureTaskOptions is not null)
            {
                BoundingBox2D = postgreSQLOpenBuildingPlanningMeasureTaskOptions.BoundingBox2D is BoundingBox2D boundingBox2D
                    ? new BoundingBox2D(new Point2D(boundingBox2D.Min.X, boundingBox2D.Min.Y), new Point2D(boundingBox2D.Max.X, boundingBox2D.Max.Y))
                    : null;
                CellSizes = postgreSQLOpenBuildingPlanningMeasureTaskOptions.CellSizes == null ? null : [.. postgreSQLOpenBuildingPlanningMeasureTaskOptions.CellSizes];
                CountyIds = postgreSQLOpenBuildingPlanningMeasureTaskOptions.CountyIds == null ? null : [.. postgreSQLOpenBuildingPlanningMeasureTaskOptions.CountyIds];
                DatasetKeys = postgreSQLOpenBuildingPlanningMeasureTaskOptions.DatasetKeys == null ? null : [.. postgreSQLOpenBuildingPlanningMeasureTaskOptions.DatasetKeys];
                MaxSearchDistance = postgreSQLOpenBuildingPlanningMeasureTaskOptions.MaxSearchDistance;
                MinAreas = postgreSQLOpenBuildingPlanningMeasureTaskOptions.MinAreas == null ? null : [.. postgreSQLOpenBuildingPlanningMeasureTaskOptions.MinAreas];
                Persist = postgreSQLOpenBuildingPlanningMeasureTaskOptions.Persist;
            }
        }

        /// <summary>
        /// Gets or sets the scope bounding box in EPSG:2180 (easting in X): the run covers every county group whose parts' envelopes reach it. Mutually exclusive with <see cref="CountyIds"/>.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(BoundingBox2D))]
        public BoundingBox2D? BoundingBox2D { get; set; } = null;

        /// <summary>
        /// Gets or sets the grid cell sizes in metres - the grid variable of the modifiable areal unit problem. 100, 250, 500 and 1000 by default; null or empty computes no grid.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(CellSizes))]
        public HashSet<int>? CellSizes { get; set; } = [100, 250, 500, 1000];

        /// <summary>
        /// Gets or sets the county part identifiers to compute, each widened to every sibling part sharing its code. Mutually exclusive with <see cref="BoundingBox2D"/>.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(CountyIds))]
        public HashSet<int>? CountyIds { get; set; } = null;

        /// <summary>
        /// Gets or sets the datasets to compute (<c>bdot10k</c>, <c>eubucco</c>, <c>overture</c>, <c>osm</c>, <c>dbsm</c>, <c>microsoft</c>). Null, the default, computes BDOT10k and all five footprint datasets; an empty set computes none. GHS-OBAT holds centroids and is refused.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(DatasetKeys))]
        public HashSet<string>? DatasetKeys { get; set; } = null;

        /// <summary>
        /// Gets or sets the cap in metres of the nearest-building search; a footprint with no neighbour within it enters the distances at the cap. 500 by default.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MaxSearchDistance))]
        public double MaxSearchDistance { get; set; } = 500;

        /// <summary>
        /// Gets or sets the minimum footprint areas in square metres, each one a run of its own stored beside the others - the minimum object size of the sensitivity analysis. 0 by default; null or empty computes nothing.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MinAreas))]
        public HashSet<double>? MinAreas { get; set; } = [0];

        /// <summary>
        /// Gets or sets whether the rows replace the stored ones of every county group, dataset and minimum area. True by default; false returns them on the task and writes nothing.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(Persist))]
        public bool Persist { get; set; } = true;
    }
}
