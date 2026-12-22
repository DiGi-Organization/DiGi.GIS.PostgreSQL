using System;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Computes a percentile of values sorted ascending, interpolating linearly between the two neighbouring ranks, as PostgreSQL's <c>percentile_cont</c> does.
        /// </summary>
        /// <param name="values">The values, sorted ascending.</param>
        /// <param name="fraction">The fraction, from 0 to 1; 0.5 is the median.</param>
        /// <returns>The percentile, or null when there is no value or the fraction is outside 0 to 1.</returns>
        public static double? Percentile(this IReadOnlyList<double>? values, double fraction)
        {
            if (values is null || values.Count == 0 || !(fraction >= 0 && fraction <= 1))
            {
                return null;
            }

            double position = fraction * (values.Count - 1);
            int index_Lower = (int)Math.Floor(position);
            int index_Upper = (int)Math.Ceiling(position);

            return values[index_Lower] + ((position - index_Lower) * (values[index_Upper] - values[index_Lower]));
        }
    }
}
