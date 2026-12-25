using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Solar.Classes;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.Solar
{
    public static partial class Create
    {
        /// <summary>
        /// Reads one tile of a county part from the database: the receiving buildings, every model that can shade them and the input hash of each building and radius (DiGi.Node#15).
        /// <para>What goes in is what <c>Query.BuildingSolarRadiationInputsAsync</c> reads.</para>
        /// </summary>
        /// <param name="building2DPostgreSQLConverter">The buildings, for the neighbours.</param>
        /// <param name="buildingModelPostgreSQLConverter">The building models.</param>
        /// <param name="countyId">The id of the county part, never its code.</param>
        /// <param name="radii_ByReference">The references of the receiving buildings with the radii each is to be solved for.</param>
        /// <param name="radii">All radii of the run as <c>Query.SolarSolveRadii</c> gives them. What a building does not need is written into the tile as solved.</param>
        /// <param name="receiverCountMax">The most faces a building may have to be solved. One with more goes in, without neighbours, a station or a hash.</param>
        /// <param name="ePWFileLocations">The id and EPSG:2180 location of each weather station.</param>
        /// <param name="contentHashes_EPWFile">The content hash of the weather file by its id. A building whose station is not here gets no input hash.</param>
        /// <param name="solverVersion">The solver version the results will have.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The tile, or null when an argument is missing or the models or the neighbours could not be read.</returns>
        public static async Task<BuildingSolarRadiationTile?> BuildingSolarRadiationTileAsync(
            this Building2DPostgreSQLConverter? building2DPostgreSQLConverter,
            BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter,
            int countyId,
            IReadOnlyDictionary<string, List<double>>? radii_ByReference,
            IReadOnlyList<double>? radii,
            int receiverCountMax,
            IEnumerable<(int Id, double X, double Y)>? ePWFileLocations,
            IReadOnlyDictionary<int, string?>? contentHashes_EPWFile,
            int solverVersion,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            (List<(string Reference, DiGi.Analytical.Building.Classes.BuildingModel? BuildingModel, int? EPWFileId, List<double> SolvedRadii, Dictionary<string, string>? InputHashes)> Buildings, List<DiGi.Analytical.Building.Classes.BuildingModel> Neighbours)? inputs = await building2DPostgreSQLConverter.BuildingSolarRadiationInputsAsync(
                buildingModelPostgreSQLConverter,
                countyId,
                radii_ByReference,
                radii,
                receiverCountMax,
                ePWFileLocations,
                contentHashes_EPWFile,
                solverVersion,
                commandTimeout,
                cancellationToken);

            return inputs is null
                ? null
                : new BuildingSolarRadiationTile(countyId, inputs.Value.Buildings.Select(x => new BuildingSolarRadiationTileBuilding(x.Reference, x.BuildingModel, x.EPWFileId, x.SolvedRadii, x.InputHashes)), inputs.Value.Neighbours);
        }
    }
}
