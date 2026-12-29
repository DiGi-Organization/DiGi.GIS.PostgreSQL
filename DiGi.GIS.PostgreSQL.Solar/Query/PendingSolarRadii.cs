using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Solar.Enums;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.GIS.PostgreSQL.Solar
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the neighbour radii each building has to be solved for when only what is missing or changed is taken (D128).
        /// <para>A building with nothing left is not in the answer.</para>
        /// </summary>
        /// <param name="buildingSolarRadiationStates">The states by the reference of the building and the radius.</param>
        /// <param name="includeUnknownAge">The answer whether results whose age cannot be told are solved again too. Unknown is not changed.</param>
        /// <returns>The radii by the reference of the building, or null without states.</returns>
        public static Dictionary<string, List<double>>? PendingSolarRadii(this IReadOnlyDictionary<string, Dictionary<double, BuildingSolarRadiationState>>? buildingSolarRadiationStates, bool includeUnknownAge)
        {
            if (buildingSolarRadiationStates is null)
            {
                return null;
            }

            Dictionary<string, List<double>> result = [];
            foreach (KeyValuePair<string, Dictionary<double, BuildingSolarRadiationState>> keyValuePair in buildingSolarRadiationStates)
            {
                List<double> radii = [.. keyValuePair.Value
                    .Where(x => x.Value is BuildingSolarRadiationState.Missing or BuildingSolarRadiationState.Changed || (includeUnknownAge && x.Value == BuildingSolarRadiationState.UnknownAge))
                    .Select(x => x.Key)
                    .OrderBy(x => x)];

                if (radii.Count != 0)
                {
                    result[keyValuePair.Key] = radii;
                }
            }

            return result;
        }

        /// <summary>
        /// Gets the most that can have to be solved when only what is missing or changed is taken, without reading a building model.
        /// <para>Every result with an input hash counts, as whether it changed is not looked at. For a count before a run; the run itself compares.</para>
        /// </summary>
        /// <param name="inputHashes">The input hashes of the stored results by reference and radius.</param>
        /// <param name="building2DCentroids">The centroids of the buildings of the part.</param>
        /// <param name="radii">The radii as <see cref="Compute.Query.SolarSolveRadii"/> gives them.</param>
        /// <param name="includeUnknownAge">The answer whether results without an input hash are solved again too.</param>
        /// <returns>The radii by the reference of the building, or null when an argument is missing.</returns>
        public static Dictionary<string, List<double>>? PendingSolarRadii(this IReadOnlyDictionary<(string Reference, double Radius), List<string?>>? inputHashes, IEnumerable<Building2DCentroid?>? building2DCentroids, IReadOnlyList<double>? radii, bool includeUnknownAge)
        {
            if (inputHashes is null || building2DCentroids is null || radii is null)
            {
                return null;
            }

            Dictionary<string, List<double>> result = [];
            foreach (Building2DCentroid? building2DCentroid in building2DCentroids)
            {
                string? reference = building2DCentroid?.Reference;
                if (string.IsNullOrWhiteSpace(reference) || !double.IsFinite(building2DCentroid!.X) || !double.IsFinite(building2DCentroid.Y))
                {
                    continue;
                }

                List<double> radii_Pending = [.. radii.Where(x => !inputHashes.TryGetValue((reference!, x), out List<string?>? inputHashes_Radius) || includeUnknownAge || inputHashes_Radius.Any(y => y is not null))];
                if (radii_Pending.Count != 0)
                {
                    result[reference!] = radii_Pending;
                }
            }

            return result;
        }
    }
}
