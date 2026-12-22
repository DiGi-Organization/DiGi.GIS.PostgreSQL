using System;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Decides whether the built-up area of an open dataset differs significantly from BDOT10k's over one unit (the rule of figure R3; paper 01 §4.6, DiGi.GIS.PostgreSQL#128).
        /// <para>The difference must exceed both a fraction of BDOT10k's area and a fraction of the unit area, so nearly empty units do not light up. Where BDOT10k has no building in the unit, only the second condition applies. Both comparisons are strict: a difference equal to a threshold is not significant.</para>
        /// </summary>
        /// <param name="area_BDOT">The built-up area of BDOT10k in the unit, in square metres.</param>
        /// <param name="area_Dataset">The built-up area of the dataset in the unit, in square metres.</param>
        /// <param name="unitArea">The area of the unit in square metres.</param>
        /// <param name="relativeThreshold">The fraction of BDOT10k's area the difference must exceed; 0.1 is 10 %.</param>
        /// <param name="shareThreshold">The fraction of the unit area the difference must exceed; 0.005 is 0.5 percentage point.</param>
        /// <returns>True when the difference is significant; false when it is not or the unit area is not positive.</returns>
        public static bool IsSignificantAreaDifference(double area_BDOT, double area_Dataset, double unitArea, double relativeThreshold = 0.1, double shareThreshold = 0.005)
        {
            if (!(unitArea > 0) || double.IsNaN(area_BDOT) || double.IsNaN(area_Dataset))
            {
                return false;
            }

            double difference = Math.Abs(area_Dataset - area_BDOT);

            if (!(difference / unitArea > shareThreshold))
            {
                return false;
            }

            return !(area_BDOT > 0) || difference / area_BDOT > relativeThreshold;
        }
    }
}
