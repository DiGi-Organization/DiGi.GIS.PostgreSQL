using DiGi.GIS.PostgreSQL.Solar.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.GIS.PostgreSQL.Solar
{
    public static partial class Query
    {
        /// <summary>
        /// Gets how the results stored for one building and radius compare with what they would be solved from today (D128).
        /// </summary>
        /// <param name="inputHashes_Stored">The input hash of each stored result, null for one stored without a hash. Several results can be stored, such as after the building model was imported again.</param>
        /// <param name="inputHash">The input hash of today; null when it is not fully known.</param>
        /// <returns><see cref="BuildingSolarRadiationState.Missing"/> without a stored result, <see cref="BuildingSolarRadiationState.UpToDate"/> when one carries the hash of today, <see cref="BuildingSolarRadiationState.UnknownAge"/> when there is nothing to compare, otherwise <see cref="BuildingSolarRadiationState.Changed"/>.</returns>
        public static BuildingSolarRadiationState SolarRadiationState(this IEnumerable<string?>? inputHashes_Stored, string? inputHash)
        {
            List<string?> inputHashes = [.. inputHashes_Stored ?? []];
            if (inputHashes.Count == 0)
            {
                return BuildingSolarRadiationState.Missing;
            }

            if (inputHash is null || inputHashes.All(x => x is null))
            {
                return BuildingSolarRadiationState.UnknownAge;
            }

            return inputHashes.Any(x => string.Equals(x, inputHash, StringComparison.Ordinal)) ? BuildingSolarRadiationState.UpToDate : BuildingSolarRadiationState.Changed;
        }
    }
}
