using DiGi.GIS.Analytical.Solar;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.Solar.Compute
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the neighbour radii a solar radiation solve solves and stores, from the radii asked for (DiGi.GIS.PostgreSQL#185).
        /// <para>Each is rounded once to the value it is solved and stored under (<c>SolarRadiusKey</c>); a negative or non-finite radius is ignored, and the radii are distinct and ascending.</para>
        /// </summary>
        /// <param name="radii">The radii asked for, in m.</param>
        /// <returns>The radii, empty when none is usable, or null when <paramref name="radii"/> is null.</returns>
        public static List<double>? SolarSolveRadii(this IEnumerable<double>? radii)
        {
            if (radii is null)
            {
                return null;
            }

            List<double> result = [];
            foreach (double radius in radii)
            {
                if (double.IsFinite(radius) && radius >= 0)
                {
                    double radius_Key = Analytical.Solar.Query.SolarRadiusKey(radius);
                    if (!result.Contains(radius_Key))
                    {
                        result.Add(radius_Key);
                    }
                }
            }

            result.Sort();

            return result;
        }
    }
}
