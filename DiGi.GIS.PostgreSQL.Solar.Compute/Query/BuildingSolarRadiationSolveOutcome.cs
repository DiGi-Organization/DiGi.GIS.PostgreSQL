using DiGi.Analytical.Building.Solar;
using DiGi.Core.Classes;
using DiGi.GIS.Analytical.Solar;
using DiGi.GIS.PostgreSQL.Solar.Classes;
using DiGi.GIS.PostgreSQL.Solar.Enums;
using DiGi.Solar.Classes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.Solar.Compute
{
    public static partial class Query
    {
        /// <summary>
        /// Solves one job of the batch solar radiation solve and returns how it ended (DiGi.GIS.PostgreSQL#139).
        /// <para>The job is solved exactly as the viewer solves a building: the neighbours are the models whose planar bounding box lies within or intersects the building's circle at the job's radius (<see cref="SolarNeighbourBuildingModels"/>, as <c>gis/buildingmodel/itemsbycircle</c> picks them), none at radius 0; the shading model receives on the job's normals only; above <paramref name="casterTriangleCountMax"/> caster triangles the job is over the ceiling and not solved.</para>
        /// <para>This is the one place a job is solved: the batch solve runs it on the batch's shared scheduler, so the solver's loops inside it share the slots the other jobs have left (<paramref name="parallelOptions"/> given by the caller), and the second pass of <c>BuildingSolarRadiationSolveOutcomes</c> runs it alone on a degree of one. Null gives the sequential solve: one inner loop at a time on the default scheduler.</para>
        /// <para>A job that throws is a <see cref="BuildingSolarRadiationSolveOutcomeType.Failed"/> outcome carrying the exception; an <see cref="OutOfMemoryException"/> is kept whole, so <see cref="IsOutOfMemory(Exception)"/> recognises it later (DiGi-Organization/DiGi.Node#59). Only a requested cancellation returns null, and then the caller keeps whatever outcome the slot held.</para>
        /// </summary>
        /// <param name="buildingSolarRadiationSolveJob">The job to solve, or null.</param>
        /// <param name="neighbours">The neighbour models any job may see, with their planar bounding boxes. Null or empty solves the job without neighbours.</param>
        /// <param name="casterTriangleCountMax">The largest number of shading-only triangles a solve is run against.</param>
        /// <param name="parallelOptions">The options the solver's loops inside the solve run with, sharing their scheduler with the other work items of the batch; null runs them one at a time on the default scheduler.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>How the job ended, or null when <paramref name="buildingSolarRadiationSolveJob"/> is null or the <paramref name="cancellationToken"/> was cancelled before or during the solve.</returns>
        public static BuildingSolarRadiationSolveOutcome? BuildingSolarRadiationSolveOutcome(this BuildingSolarRadiationSolveJob? buildingSolarRadiationSolveJob, IList<(DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, double XMin, double YMin, double XMax, double YMax)>? neighbours, int casterTriangleCountMax, ParallelOptions? parallelOptions = null, CancellationToken cancellationToken = default)
        {
            if (buildingSolarRadiationSolveJob is null || cancellationToken.IsCancellationRequested)
            {
                return null;
            }

            Stopwatch stopwatch = Stopwatch.StartNew();
            int casterTriangleCount = 0;
            try
            {
                DiGi.Analytical.Building.Classes.BuildingModel buildingModel = buildingSolarRadiationSolveJob.BuildingModel;

                // The one choice of neighbours, which the input hash of the result makes too (DiGi.GIS.PostgreSQL#186).
                List<DiGi.Analytical.Building.Classes.BuildingModel>? buildingModels_Surrounding = buildingSolarRadiationSolveJob.Radius > 0 ? buildingModel.SolarNeighbourBuildingModels(neighbours, buildingSolarRadiationSolveJob.Radius) : null;

                Dictionary<string, Geometry.Spatial.Classes.Vector3D> normals = buildingSolarRadiationSolveJob.Normals;
                ShadingModel? shadingModel = buildingModel.ToSolar(buildingModels_Surrounding, x => new GuidReference(x).ToString() is string reference_Component && normals.ContainsKey(reference_Component));
                if (shadingModel is null)
                {
                    // A guard: a job always holds a model, which converts even without receivers.
                    return new BuildingSolarRadiationSolveOutcome(buildingSolarRadiationSolveJob, BuildingSolarRadiationSolveOutcomeType.NotSolvable, null, "it cannot be converted into a shading model", null, 0, 0);
                }

                casterTriangleCount = shadingModel.CasterTriangleCount();
                if (casterTriangleCount > casterTriangleCountMax)
                {
                    return new BuildingSolarRadiationSolveOutcome(buildingSolarRadiationSolveJob, BuildingSolarRadiationSolveOutcomeType.OverCeiling, null, null, null, 0, casterTriangleCount);
                }

                ParallelOptions parallelOptions_Temp = parallelOptions ?? new ParallelOptions { MaxDegreeOfParallelism = 1, TaskScheduler = TaskScheduler.Default };
                List<GIS.Classes.SurfaceSolarRadiation>? surfaceSolarRadiations = shadingModel.SurfaceSolarRadiations(normals, buildingSolarRadiationSolveJob.EPWFile, Analytical.Solar.Create.SolarShadingSolverOptions(), null, parallelOptions_Temp);

                stopwatch.Stop();

                GIS.Classes.BuildingSolarRadiationResult? buildingSolarRadiationResult = buildingModel.BuildingSolarRadiationResult(buildingSolarRadiationSolveJob.CountyId, buildingSolarRadiationSolveJob.Radius, buildingSolarRadiationSolveJob.EPWFileId, surfaceSolarRadiations);
                return buildingSolarRadiationResult is null
                    ? new BuildingSolarRadiationSolveOutcome(buildingSolarRadiationSolveJob, BuildingSolarRadiationSolveOutcomeType.Failed, null, "the solve produced no result that can be stored", null, stopwatch.ElapsedMilliseconds, casterTriangleCount)
                    : new BuildingSolarRadiationSolveOutcome(buildingSolarRadiationSolveJob, BuildingSolarRadiationSolveOutcomeType.Solved, buildingSolarRadiationResult, null, null, stopwatch.ElapsedMilliseconds, casterTriangleCount);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Left to the caller: it keeps the outcome the slot held and rethrows once the passes have stopped.
                return null;
            }
            catch (Exception exception)
            {
                stopwatch.Stop();
                return new BuildingSolarRadiationSolveOutcome(buildingSolarRadiationSolveJob, BuildingSolarRadiationSolveOutcomeType.Failed, null, exception.Message, exception, stopwatch.ElapsedMilliseconds, casterTriangleCount);
            }
        }
    }
}
