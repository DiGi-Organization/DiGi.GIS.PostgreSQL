using System.Globalization;

namespace DiGi.GIS.PostgreSQL.Solar
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the text a neighbour radius is written with where it is the key of a value, as in the input hashes of a tile building.
        /// <para>The radius is first rounded to the value it is solved and stored under (<c>SolarRadiusKey</c>), so a radius asked for and the radius of its result give the same text.</para>
        /// </summary>
        /// <param name="radius">The neighbour radius, in m.</param>
        /// <returns>The text, the same in every culture.</returns>
        public static string SolarRadiusText(double radius)
        {
            return Analytical.Solar.Query.SolarRadiusKey(radius).ToString("R", CultureInfo.InvariantCulture);
        }
    }
}
