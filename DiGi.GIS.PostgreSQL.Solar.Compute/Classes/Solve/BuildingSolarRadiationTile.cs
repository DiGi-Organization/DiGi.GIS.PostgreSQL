using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.Solar.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Solar.Classes
{
    /// <summary>
    /// Represents the input of one solar radiation solve: the receiving buildings of a county part and every building model that can cast shade on them (DiGi.GIS.PostgreSQL#185).
    /// <para>The context must hold every model any receiver can see at the largest radius solved, the receivers included, as <c>gis/buildingmodel/itemsbycircle</c> returns them: a neighbour is chosen only from the context, and a receiver is left out of its own surroundings by its <c>Guid</c>.</para>
    /// </summary>
    public class BuildingSolarRadiationTile : SerializableObject, IGISPostgreSQLSolarSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(BuildingModels_Context))]
        private readonly List<DiGi.Analytical.Building.Classes.BuildingModel>? buildingModels_Context;

        [JsonInclude, JsonPropertyName(nameof(Buildings))]
        private readonly List<BuildingSolarRadiationTileBuilding>? buildings;

        [JsonInclude, JsonPropertyName(nameof(CountyId))]
        private readonly int countyId;

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationTile"/> class.
        /// </summary>
        /// <param name="countyId">The id of the county part every receiver is filed under, which its results are stored with - the part, never the county code.</param>
        /// <param name="buildings">The receiving buildings, in the order they are solved. Each is cloned and null items are skipped.</param>
        /// <param name="buildingModels_Context">The building models that can cast shade, the receivers included. Each is cloned and null items are skipped.</param>
        public BuildingSolarRadiationTile(int countyId, IEnumerable<BuildingSolarRadiationTileBuilding?>? buildings, IEnumerable<DiGi.Analytical.Building.Classes.BuildingModel?>? buildingModels_Context)
        {
            this.countyId = countyId;

            if (buildings is not null)
            {
                this.buildings = [];
                foreach (BuildingSolarRadiationTileBuilding? building in buildings)
                {
                    if (Core.Query.Clone(building) is BuildingSolarRadiationTileBuilding building_Temp)
                    {
                        this.buildings.Add(building_Temp);
                    }
                }
            }

            if (buildingModels_Context is not null)
            {
                this.buildingModels_Context = [];
                foreach (DiGi.Analytical.Building.Classes.BuildingModel? buildingModel in buildingModels_Context)
                {
                    if (Core.Query.Clone(buildingModel) is DiGi.Analytical.Building.Classes.BuildingModel buildingModel_Temp)
                    {
                        this.buildingModels_Context.Add(buildingModel_Temp);
                    }
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationTile"/> class by copying an existing one.
        /// </summary>
        /// <param name="buildingSolarRadiationTile">The <see cref="BuildingSolarRadiationTile"/> to copy from.</param>
        public BuildingSolarRadiationTile(BuildingSolarRadiationTile? buildingSolarRadiationTile)
            : base(buildingSolarRadiationTile)
        {
            if (buildingSolarRadiationTile is not null)
            {
                countyId = buildingSolarRadiationTile.countyId;
                buildings = buildingSolarRadiationTile.Buildings;
                buildingModels_Context = buildingSolarRadiationTile.BuildingModels_Context;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationTile"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized data.</param>
        public BuildingSolarRadiationTile(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets clones of the building models that can cast shade, or null.
        /// </summary>
        [JsonIgnore]
        public List<DiGi.Analytical.Building.Classes.BuildingModel>? BuildingModels_Context => GetBuildingModels_Context(true);

        /// <summary>
        /// Gets clones of the receiving buildings, in solve order, or null.
        /// </summary>
        [JsonIgnore]
        public List<BuildingSolarRadiationTileBuilding>? Buildings => GetBuildings(true);

        /// <summary>
        /// Gets the id of the county part every receiver is filed under.
        /// </summary>
        [JsonIgnore]
        public int CountyId => countyId;

        /// <summary>
        /// Gets the building models that can cast shade, as clones or as the stored instances.
        /// </summary>
        /// <param name="clone">True returns clones. False returns the stored instances in a new list; the caller must not change them.</param>
        /// <returns>The building models, or null.</returns>
        public List<DiGi.Analytical.Building.Classes.BuildingModel>? GetBuildingModels_Context(bool clone)
        {
            if (buildingModels_Context is null)
            {
                return null;
            }

            if (!clone)
            {
                return [.. buildingModels_Context];
            }

            List<DiGi.Analytical.Building.Classes.BuildingModel> result = [];
            foreach (DiGi.Analytical.Building.Classes.BuildingModel buildingModel in buildingModels_Context)
            {
                if (Core.Query.Clone(buildingModel) is DiGi.Analytical.Building.Classes.BuildingModel buildingModel_Temp)
                {
                    result.Add(buildingModel_Temp);
                }
            }

            return result;
        }

        /// <summary>
        /// Gets the receiving buildings, as clones or as the stored instances.
        /// </summary>
        /// <param name="clone">True returns clones. False returns the stored instances in a new list; the caller must not change them.</param>
        /// <returns>The receiving buildings, or null.</returns>
        public List<BuildingSolarRadiationTileBuilding>? GetBuildings(bool clone)
        {
            if (buildings is null)
            {
                return null;
            }

            if (!clone)
            {
                return [.. buildings];
            }

            List<BuildingSolarRadiationTileBuilding> result = [];
            foreach (BuildingSolarRadiationTileBuilding building in buildings)
            {
                if (Core.Query.Clone(building) is BuildingSolarRadiationTileBuilding building_Temp)
                {
                    result.Add(building_Temp);
                }
            }

            return result;
        }
    }
}
