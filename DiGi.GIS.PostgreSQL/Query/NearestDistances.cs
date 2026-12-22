using NetTopologySuite.Geometries;
using NetTopologySuite.Index.Strtree;
using System;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Computes, for every geometry of a set, the distance to the nearest other geometry of the same set, edge to edge (DiGi.GIS.PostgreSQL#128).
        /// <para>Touching and overlapping footprints are 0 apart. A geometry with no other within <paramref name="maxSearchDistance"/> gets <see cref="double.PositiveInfinity"/>: the value is censored, not missing. A null or empty entry gets <see cref="double.NaN"/> and is nobody's neighbour.</para>
        /// </summary>
        /// <param name="geometries">The footprints in a metric projected system (EPSG:2180).</param>
        /// <param name="maxSearchDistance">The cap of the search in metres; must be positive.</param>
        /// <returns>One distance per entry, in the same order, or null when <paramref name="geometries"/> is null or the cap is not positive.</returns>
        public static List<double>? NearestDistances(this IReadOnlyList<NetTopologySuite.Geometries.Geometry?>? geometries, double maxSearchDistance)
        {
            if (geometries is null || !(maxSearchDistance > 0))
            {
                return null;
            }

            STRtree<int> sTRtree = new();
            int count = 0;
            for (int i = 0; i < geometries.Count; i++)
            {
                if (geometries[i] is NetTopologySuite.Geometries.Geometry geometry && !geometry.IsEmpty)
                {
                    sTRtree.Insert(geometry.EnvelopeInternal, i);
                    count++;
                }
            }

            List<double> result = new(geometries.Count);
            for (int i = 0; i < geometries.Count; i++)
            {
                if (geometries[i] is not NetTopologySuite.Geometries.Geometry geometry || geometry.IsEmpty)
                {
                    result.Add(double.NaN);
                    continue;
                }

                double distance_Min = double.PositiveInfinity;
                if (count > 1)
                {
                    // The window widens until it holds a neighbour no farther than its own half width: everything
                    // outside it is then farther still, so the neighbour is the nearest.
                    for (double radius = Math.Min(10, maxSearchDistance); ; radius = Math.Min(radius * 4, maxSearchDistance))
                    {
                        Envelope envelope = new(geometry.EnvelopeInternal);
                        envelope.ExpandBy(radius);

                        foreach (int j in sTRtree.Query(envelope))
                        {
                            if (j == i)
                            {
                                continue;
                            }

                            double distance = geometry.Distance(geometries[j]);
                            if (distance < distance_Min)
                            {
                                distance_Min = distance;
                            }
                        }

                        if (distance_Min <= radius || radius >= maxSearchDistance)
                        {
                            break;
                        }
                    }
                }

                result.Add(distance_Min <= maxSearchDistance ? distance_Min : double.PositiveInfinity);
            }

            return result;
        }
    }
}
