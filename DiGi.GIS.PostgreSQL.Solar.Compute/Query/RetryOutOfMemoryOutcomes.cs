using DiGi.GIS.PostgreSQL.Solar.Classes;
using DiGi.GIS.PostgreSQL.Solar.Enums;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.Solar.Compute
{
    public static partial class Query
    {
        /// <summary>
        /// Solves once more, on their own, the outcomes of a batch solar radiation solve that failed for lack of memory (DiGi-Organization/DiGi.Node#59).
        /// <para>The outcomes whose <see cref="BuildingSolarRadiationSolveOutcome.Exception"/> was, or was caused by, an <see cref="System.OutOfMemoryException"/> (<see cref="IsOutOfMemory(System.Exception)"/>) are re-solved, each on its own and one inner loop at a time, after the garbage the failed attempts left has been collected - a building that only ran out of memory because other heavy solves ran beside it still gets its result. A job that runs out of memory again, or fails for another reason, keeps that failure; only a requested cancellation stops the pass between two jobs.</para>
        /// <para>Exactly what the batch solve does after its pass over the jobs; <c>BuildingSolarRadiationSolveOutcomes</c> calls it before it returns. The outcomes are never changed in place: the caller's own list is left as it was.</para>
        /// </summary>
        /// <param name="buildingSolarRadiationSolveOutcomes">The outcomes of the batch solve to look at, or null.</param>
        /// <param name="neighbours">The neighbour models any job may see, with their planar bounding boxes. Null or empty re-solves every job without neighbours.</param>
        /// <param name="casterTriangleCountMax">The largest number of shading-only triangles a solve is run against.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>One outcome per input outcome, in input order: a re-solved one where the job ran out of memory and the second attempt ended it, the input outcome itself everywhere else; empty for null or empty input.</returns>
        public static List<BuildingSolarRadiationSolveOutcome> RetryOutOfMemoryOutcomes(this IEnumerable<BuildingSolarRadiationSolveOutcome>? buildingSolarRadiationSolveOutcomes, IList<(DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, double XMin, double YMin, double XMax, double YMax)>? neighbours, int casterTriangleCountMax, CancellationToken cancellationToken = default)
        {
            if (buildingSolarRadiationSolveOutcomes is null)
            {
                return [];
            }

            List<BuildingSolarRadiationSolveOutcome> result = [.. buildingSolarRadiationSolveOutcomes];

            List<int> indexes_OutOfMemory = [];
            for (int i = 0; i < result.Count; i++)
            {
                BuildingSolarRadiationSolveOutcome? buildingSolarRadiationSolveOutcome = result[i];
                if (buildingSolarRadiationSolveOutcome is not null && buildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcomeType == BuildingSolarRadiationSolveOutcomeType.Failed && IsOutOfMemory(buildingSolarRadiationSolveOutcome.Exception))
                {
                    indexes_OutOfMemory.Add(i);
                }
            }

            if (indexes_OutOfMemory.Count == 0 || cancellationToken.IsCancellationRequested)
            {
                return result;
            }

            // The failed attempts left their partial shading models and solve state as garbage; collect it all before the
            // second pass, so the jobs that get one more attempt have the whole memory to themselves.
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            // One job at a time and one inner loop at a time, on the default scheduler: the second attempt runs alone.
            ParallelOptions parallelOptions_Solo = new()
            {
                MaxDegreeOfParallelism = 1,
                CancellationToken = cancellationToken,
                TaskScheduler = TaskScheduler.Default
            };

            foreach (int index in indexes_OutOfMemory)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                BuildingSolarRadiationSolveOutcome? buildingSolarRadiationSolveOutcome_Retried = result[index].BuildingSolarRadiationSolveJob.BuildingSolarRadiationSolveOutcome(neighbours, casterTriangleCountMax, parallelOptions_Solo, cancellationToken);
                if (buildingSolarRadiationSolveOutcome_Retried is not null)
                {
                    result[index] = buildingSolarRadiationSolveOutcome_Retried;
                }
            }

            return result;
        }
    }
}
