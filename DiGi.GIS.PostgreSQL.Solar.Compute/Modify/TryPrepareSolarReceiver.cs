using DiGi.Geometry.Planar.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.GIS.Analytical.Solar;
using DiGi.GIS.PostgreSQL.Solar.Enums;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.Solar.Compute
{
    public static partial class Modify
    {
        /// <summary>
        /// Prepares a building model to receive in a solar radiation solve: stamps its building information, takes the outward normals of its receiving surfaces and its neighbour circle (DiGi.GIS.PostgreSQL#185).
        /// <para>The single test of whether a building can be solved, shared by the solve entry and by the batch engine, which reads the neighbours of the receivers that pass it.</para>
        /// </summary>
        /// <param name="buildingModel">The building model; its building information is overwritten (<c>UpdateBuildingInformation</c>, idempotent).</param>
        /// <param name="receiverCountMax">The largest number of receiving surfaces a building may have.</param>
        /// <param name="radius">The radius, in m, of the neighbour circle.</param>
        /// <param name="normals">The outward normal of each receiving surface, by the surface's reference; null when the building is not solvable.</param>
        /// <param name="circle2D">The neighbour circle at <paramref name="radius"/>; null when the building is not solvable.</param>
        /// <param name="buildingSolarRadiationSolveOutcomeType">Why the building is not prepared; <see cref="BuildingSolarRadiationSolveOutcomeType.Undefined"/> when it is.</param>
        /// <param name="reason">The description of a not solvable building; null when the building is prepared, is over the receiver ceiling or is null.</param>
        /// <returns>True when the building can be solved.</returns>
        public static bool TryPrepareSolarReceiver(this DiGi.Analytical.Building.Classes.BuildingModel? buildingModel, int receiverCountMax, double radius, out Dictionary<string, Vector3D>? normals, out Circle2D? circle2D, out BuildingSolarRadiationSolveOutcomeType buildingSolarRadiationSolveOutcomeType, out string? reason)
        {
            normals = null;
            circle2D = null;
            buildingSolarRadiationSolveOutcomeType = BuildingSolarRadiationSolveOutcomeType.NotSolvable;
            reason = null;

            if (buildingModel is null)
            {
                return false;
            }

            if (!GIS.Analytical.Modify.UpdateBuildingInformation(buildingModel))
            {
                reason = "it cannot be located";
                return false;
            }

            Dictionary<string, Vector3D>? normals_Temp = buildingModel.SolarReceiverNormals();
            if (normals_Temp is null || normals_Temp.Count == 0)
            {
                reason = "it has no closed external envelope";
                return false;
            }

            if (normals_Temp.Count > receiverCountMax)
            {
                buildingSolarRadiationSolveOutcomeType = BuildingSolarRadiationSolveOutcomeType.OverCeiling;
                return false;
            }

            Circle2D? circle2D_Temp = buildingModel.SolarNeighbourCircle(radius);
            if (circle2D_Temp is null)
            {
                reason = "it has no bounding box";
                return false;
            }

            normals = normals_Temp;
            circle2D = circle2D_Temp;
            buildingSolarRadiationSolveOutcomeType = BuildingSolarRadiationSolveOutcomeType.Undefined;

            return true;
        }
    }
}
