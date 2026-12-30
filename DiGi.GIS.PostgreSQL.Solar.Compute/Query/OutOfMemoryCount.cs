using DiGi.GIS.PostgreSQL.Solar.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.Solar.Compute
{
    public static partial class Query
    {
        /// <summary>
        /// Counts how many outcomes of a batch solar radiation solve ended for lack of memory (DiGi-Organization/DiGi.Node#59).
        /// <para>An outcome is counted when <see cref="IsOutOfMemory(Exception)"/> is true for its <see cref="BuildingSolarRadiationSolveOutcome.Exception"/>; only the failed outcomes carry an exception, so the others are never counted.</para>
        /// <para>Used by the tile result to tell how many of its failures were for lack of memory, so that a job whose solve still ran out of memory when solved alone can fail the job with <c>MemoryLimit</c> (DiGi-Organization/DiGi.Node#59); it never throws.</para>
        /// </summary>
        /// <param name="buildingSolarRadiationSolveOutcomes">The outcomes of the batch solve to count, or null.</param>
        /// <returns>The number of outcomes whose exception was, or was caused by, an <see cref="OutOfMemoryException"/>; 0 for a null sequence.</returns>
        public static long OutOfMemoryCount(this IEnumerable<BuildingSolarRadiationSolveOutcome>? buildingSolarRadiationSolveOutcomes)
        {
            if (buildingSolarRadiationSolveOutcomes is null)
            {
                return 0;
            }

            long outOfMemoryCount = 0;

            foreach (BuildingSolarRadiationSolveOutcome buildingSolarRadiationSolveOutcome in buildingSolarRadiationSolveOutcomes)
            {
                if (buildingSolarRadiationSolveOutcome is null)
                {
                    continue;
                }

                if (buildingSolarRadiationSolveOutcome.Exception.IsOutOfMemory())
                {
                    outOfMemoryCount++;
                }
            }

            return outOfMemoryCount;
        }
    }
}