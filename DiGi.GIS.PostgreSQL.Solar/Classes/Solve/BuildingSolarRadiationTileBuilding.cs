using DiGi.Core.Classes;
using DiGi.Core.Interfaces;
using DiGi.GIS.PostgreSQL.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Solar.Classes
{
    /// <summary>
    /// Represents one receiving building of a <see cref="BuildingSolarRadiationTile"/>: its model, the weather station it is solved with and the radii it needs no solve for (DiGi.GIS.PostgreSQL#185).
    /// </summary>
    public class BuildingSolarRadiationTileBuilding : SerializableObject, IGISPostgreSQLSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(BuildingModel))]
        private readonly DiGi.Analytical.Building.Classes.BuildingModel? buildingModel;

        [JsonInclude, JsonPropertyName(nameof(EPWFileId))]
        private readonly int? ePWFileId;

        [JsonInclude, JsonPropertyName(nameof(Reference))]
        private readonly string? reference;

        [JsonInclude, JsonPropertyName(nameof(SolvedRadii))]
        private readonly List<double>? solvedRadii;

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationTileBuilding"/> class.
        /// </summary>
        /// <param name="reference">The <c>building_2d</c> reference of the building.</param>
        /// <param name="buildingModel">The building model, stamped with its reference; null when the building has no stored model, which the solve counts as not solvable. It is cloned.</param>
        /// <param name="ePWFileId">The id of the weather station the building is solved with, the <c>epw_file</c> row id a result is stored with; null when the building has none.</param>
        /// <param name="solvedRadii">The neighbour radii, in m, already stored for the building, which are skipped; null or empty when every radius is to be solved.</param>
        public BuildingSolarRadiationTileBuilding(string? reference, DiGi.Analytical.Building.Classes.BuildingModel? buildingModel, int? ePWFileId, IEnumerable<double>? solvedRadii)
        {
            this.reference = reference;
            this.buildingModel = Core.Query.Clone(buildingModel);
            this.ePWFileId = ePWFileId;
            this.solvedRadii = solvedRadii is null ? null : [.. solvedRadii];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationTileBuilding"/> class by copying an existing one.
        /// </summary>
        /// <param name="buildingSolarRadiationTileBuilding">The <see cref="BuildingSolarRadiationTileBuilding"/> to copy from.</param>
        public BuildingSolarRadiationTileBuilding(BuildingSolarRadiationTileBuilding? buildingSolarRadiationTileBuilding)
            : base(buildingSolarRadiationTileBuilding)
        {
            if (buildingSolarRadiationTileBuilding is not null)
            {
                reference = buildingSolarRadiationTileBuilding.reference;
                buildingModel = Core.Query.Clone(buildingSolarRadiationTileBuilding.buildingModel);
                ePWFileId = buildingSolarRadiationTileBuilding.ePWFileId;
                solvedRadii = buildingSolarRadiationTileBuilding.solvedRadii is null ? null : [.. buildingSolarRadiationTileBuilding.solvedRadii];
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationTileBuilding"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized data.</param>
        public BuildingSolarRadiationTileBuilding(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a clone of the building model, or null when the building has no stored model.
        /// </summary>
        [JsonIgnore]
        public DiGi.Analytical.Building.Classes.BuildingModel? BuildingModel => Core.Query.Clone(buildingModel);

        /// <summary>
        /// Gets the id of the weather station the building is solved with, or null.
        /// </summary>
        [JsonIgnore]
        public int? EPWFileId => ePWFileId;

        /// <summary>
        /// Gets the <c>building_2d</c> reference of the building.
        /// </summary>
        [JsonIgnore]
        public string? Reference => reference;

        /// <summary>
        /// Gets a copy of the neighbour radii, in m, already stored for the building, or null.
        /// </summary>
        [JsonIgnore]
        public List<double>? SolvedRadii => solvedRadii is null ? null : [.. solvedRadii];

        /// <summary>
        /// Creates a copy of the building through the copy constructor, without a JSON round trip.
        /// </summary>
        /// <returns>The copy.</returns>
        public override ISerializableObject? Clone()
        {
            return new BuildingSolarRadiationTileBuilding(this);
        }

        /// <summary>
        /// Gets the building model, as a clone or as the stored instance.
        /// </summary>
        /// <param name="clone">True returns a clone. False returns the stored instance, which the caller must not change; the solve entry only stamps its building information, which is idempotent.</param>
        /// <returns>The building model, or null when the building has no stored model.</returns>
        public DiGi.Analytical.Building.Classes.BuildingModel? GetBuildingModel(bool clone)
        {
            return clone ? Core.Query.Clone(buildingModel) : buildingModel;
        }
    }
}
