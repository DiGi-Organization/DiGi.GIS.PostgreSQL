using DiGi.GIS.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.Solar
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the neighbour radii each building of a county part still has to be solved for: every radius, less those with a stored result of the solver version.
        /// <para>A building with nothing left is not in the answer. A centroid without a reference or with a coordinate that is no number is stepped over.</para>
        /// </summary>
        /// <param name="buildingSolarRadiationPostgreSQLConverter">The stored results.</param>
        /// <param name="building2DCentroids">The centroids of the buildings of the part.</param>
        /// <param name="countyId">The id of the county part, never its code.</param>
        /// <param name="radii">The radii as <see cref="Compute.Query.SolarSolveRadii"/> gives them.</param>
        /// <param name="solverVersion">The solver version a stored result must have to count.</param>
        /// <param name="skipExisting">The answer whether a stored result counts. When false every building needs every radius and nothing is read.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The radii by the reference of the building, or null when the stored results could not be read.</returns>
        public static async Task<Dictionary<string, List<double>>?> PendingSolarRadiiAsync(
            this BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter,
            IEnumerable<Building2DCentroid?>? building2DCentroids,
            int countyId,
            IReadOnlyList<double>? radii,
            int solverVersion,
            bool skipExisting = true,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (buildingSolarRadiationPostgreSQLConverter is null || building2DCentroids is null || radii is null)
            {
                return null;
            }

            List<(double Radius, HashSet<string> References)> solved = [];
            foreach (double radius in radii)
            {
                if (!skipExisting)
                {
                    solved.Add((radius, []));
                    continue;
                }

                if (await buildingSolarRadiationPostgreSQLConverter.GetReferencesAsync(countyId, commandTimeout: commandTimeout, radius: radius, solverVersion: solverVersion, cancellationToken: cancellationToken) is not HashSet<string> references)
                {
                    return null;
                }

                solved.Add((radius, references));
            }

            Dictionary<string, List<double>> result = [];
            foreach (Building2DCentroid? building2DCentroid in building2DCentroids)
            {
                string? reference = building2DCentroid?.Reference;
                if (string.IsNullOrWhiteSpace(reference) || !double.IsFinite(building2DCentroid!.X) || !double.IsFinite(building2DCentroid.Y))
                {
                    continue;
                }

                List<double> radii_Pending = [.. solved.Where(x => !x.References.Contains(reference!)).Select(x => x.Radius)];
                if (radii_Pending.Count != 0)
                {
                    result[reference!] = radii_Pending;
                }
            }

            return result;
        }
    }
}
