using DiGi.CityGML.Classes;
using DiGi.CityGML.Interfaces;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Sums the areas of a CityGML building's roof surfaces, measured in the plane of each surface, so a pitched roof counts its slopes and not their projection.
        /// </summary>
        /// <param name="building">The CityGML building.</param>
        /// <returns>The roof area in square metres, or null when the building is null or has no roof surface with a geometry.</returns>
        public static double? RoofArea(this DiGi.CityGML.Classes.Building? building)
        {
            if (building?.Surfaces is null)
            {
                return null;
            }

            double? result = null;
            foreach (ISurface surface in building.Surfaces)
            {
                if (surface is not RoofSurface roofSurface || roofSurface.Geometry is null)
                {
                    continue;
                }

                double area = roofSurface.Geometry.GetArea();
                if (double.IsNaN(area))
                {
                    continue;
                }

                result = (result ?? 0) + area;
            }

            return result;
        }
    }
}
