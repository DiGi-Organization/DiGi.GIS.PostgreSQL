using DiGi.Geometry.Planar.Classes;
using DiGi.GIS.Analytical.Solar;
using System;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.Solar.Compute
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the models that shade a building at a radius: the one choice of neighbours the batch solve and the input hash share.
        /// <para>A model is in when its planar bounding box lies within or intersects the circle of <c>SolarNeighbourCircle</c>, as gis/buildingmodel/itemsbycircle picks them; the building itself and a repeated model (by Guid, the first kept) are left out; none at radius 0.</para>
        /// </summary>
        /// <param name="buildingModel">The building model the neighbours are taken for.</param>
        /// <param name="neighbours">The neighbour models with their planar bounding boxes, in the order they are to be returned.</param>
        /// <param name="radius">The radius in m; at 0, or when it is not positive, no model is taken.</param>
        /// <returns>The models in the order given, empty when there is none, or null when the model is null.</returns>
        public static List<DiGi.Analytical.Building.Classes.BuildingModel>? SolarNeighbourBuildingModels(this DiGi.Analytical.Building.Classes.BuildingModel? buildingModel, IEnumerable<(DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, double XMin, double YMin, double XMax, double YMax)>? neighbours, double radius)
        {
            if (buildingModel == null)
            {
                return null;
            }

            List<DiGi.Analytical.Building.Classes.BuildingModel> buildingModels = [];

            if (radius > 0 && neighbours != null)
            {
                Circle2D? circle2D = buildingModel.SolarNeighbourCircle(radius);

                if (circle2D != null && circle2D.Center != null)
                {
                    double radius_Widened = circle2D.Radius + DiGi.Core.Constants.Tolerance.Distance;
                    double radius_Widened_Squared = radius_Widened * radius_Widened;
                    HashSet<Guid> guids = [buildingModel.Guid];

                    foreach ((DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, double XMin, double YMin, double XMax, double YMax) neighbour in neighbours)
                    {
                        double dx = Math.Max(Math.Max(neighbour.XMin - circle2D.Center.X, 0), circle2D.Center.X - neighbour.XMax);
                        double dy = Math.Max(Math.Max(neighbour.YMin - circle2D.Center.Y, 0), circle2D.Center.Y - neighbour.YMax);

                        if (dx * dx + dy * dy <= radius_Widened_Squared && neighbour.BuildingModel != null && guids.Add(neighbour.BuildingModel.Guid))
                        {
                            buildingModels.Add(neighbour.BuildingModel);
                        }
                    }
                }
            }

            return buildingModels;
        }
    }
}