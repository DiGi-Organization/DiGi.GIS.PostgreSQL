using DiGi.GIS.PostgreSQL.Solar.Classes;
using System.Globalization;

namespace DiGi.GIS.PostgreSQL.Solar.Compute
{
    public static partial class Query
    {
        /// <summary>
        /// Tells why a tile cannot be stored: how many building and radius solves ran out of memory even when each was solved on its own (DiGi-Organization/DiGi.Node#59).
        /// <para>The count comes from <see cref="BuildingSolarRadiationTileResult.OutOfMemoryCount"/>, which is 0 for a result stored before the count existed, so such a result never gives a message.</para>
        /// <para>The step throws the returned sentence as an <see cref="OutOfMemoryException"/>, so the job fails with reason <c>MemoryLimit</c> (DiGi-Organization/DiGi.Node#59).</para>
        /// </summary>
        /// <param name="buildingSolarRadiationTileResult">The result of solving a tile, or null.</param>
        /// <returns>One invariant-culture sentence naming how many building and radius solves ran out of memory even when each was solved on its own, for example '2 building and radius solves ran out of memory even when each was solved on its own'; null when the result is null or its <see cref="BuildingSolarRadiationTileResult.OutOfMemoryCount"/> is 0.</returns>
        public static string? OutOfMemoryMessage(this BuildingSolarRadiationTileResult? buildingSolarRadiationTileResult)
        {
            if (buildingSolarRadiationTileResult is null)
            {
                return null;
            }

            long outOfMemoryCount = buildingSolarRadiationTileResult.OutOfMemoryCount;

            if (outOfMemoryCount == 0)
            {
                return null;
            }

            return string.Format(CultureInfo.InvariantCulture, "{0} building and radius {1} ran out of memory even when each was solved on its own", outOfMemoryCount.ToString(CultureInfo.InvariantCulture), outOfMemoryCount == 1 ? "solve" : "solves");
        }
    }
}