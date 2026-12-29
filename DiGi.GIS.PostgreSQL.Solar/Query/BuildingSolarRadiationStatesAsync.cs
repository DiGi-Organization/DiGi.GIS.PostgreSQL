using DiGi.EPW.Classes;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Solar.Enums;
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
        /// Compares the stored results of buildings of a county part with what they would be solved from today, for each neighbour radius (D128).
        /// <para>A stored result belongs to a building by its reference, as a building model imported again gets a new id. The models are read only for buildings that hold a result with an input hash, with <see cref="BuildingSolarRadiationInputsAsync"/>, which the tile of a run uses too.</para>
        /// <para>A centroid without a reference or with a coordinate that is no number is stepped over.</para>
        /// </summary>
        /// <param name="building2DPostgreSQLConverter">The buildings, for the neighbours.</param>
        /// <param name="buildingModelPostgreSQLConverter">The building models.</param>
        /// <param name="buildingSolarRadiationPostgreSQLConverter">The stored results.</param>
        /// <param name="ePWFilePostgreSQLConverter">The weather files.</param>
        /// <param name="building2DCentroids">The centroids of the buildings to compare.</param>
        /// <param name="countyId">The id of the county part, never its code.</param>
        /// <param name="radii">The radii as <see cref="Compute.Query.SolarSolveRadii"/> gives them.</param>
        /// <param name="receiverCountMax">The most faces a building may have to be solved. The age of a result of one with more cannot be told.</param>
        /// <param name="solverVersion">The solver version a stored result must have to count.</param>
        /// <param name="tileSize">The size of the squares the models are read by, in m. It changes how much is read at once, not the answer.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The state by the reference of the building and the radius, or null when an argument is missing or the data could not be read.</returns>
        public static async Task<Dictionary<string, Dictionary<double, BuildingSolarRadiationState>>?> BuildingSolarRadiationStatesAsync(
            this Building2DPostgreSQLConverter? building2DPostgreSQLConverter,
            BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter,
            BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter,
            EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter,
            IEnumerable<Building2DCentroid?>? building2DCentroids,
            int countyId,
            IReadOnlyList<double>? radii,
            int receiverCountMax,
            int solverVersion,
            double tileSize = Constants.Distance.StateTileSize,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (building2DPostgreSQLConverter is null || buildingModelPostgreSQLConverter is null || buildingSolarRadiationPostgreSQLConverter is null || ePWFilePostgreSQLConverter is null || building2DCentroids is null || radii is null || radii.Count == 0)
            {
                return null;
            }

            Dictionary<(string Reference, double Radius), List<string?>>? inputHashes_Stored = await buildingSolarRadiationPostgreSQLConverter.GetInputHashesAsync(countyId, radii, solverVersion, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (inputHashes_Stored is null)
            {
                return null;
            }

            Dictionary<string, Dictionary<double, BuildingSolarRadiationState>> result = [];
            List<Building2DCentroid> building2DCentroids_Compared = [];
            Dictionary<string, List<double>> radii_Compared = [];
            foreach (Building2DCentroid? building2DCentroid in building2DCentroids)
            {
                string? reference = building2DCentroid?.Reference;
                if (building2DCentroid is null || string.IsNullOrWhiteSpace(reference) || !double.IsFinite(building2DCentroid.X) || !double.IsFinite(building2DCentroid.Y) || result.ContainsKey(reference!))
                {
                    continue;
                }

                Dictionary<double, BuildingSolarRadiationState> states = [];
                List<double> radii_Building = [];
                foreach (double radius in radii)
                {
                    inputHashes_Stored.TryGetValue((reference!, radius), out List<string?>? inputHashes);

                    // Without a hash of today: missing, or of unknown age. Only what carries a hash can be told apart further.
                    states[radius] = inputHashes.SolarRadiationState(null);
                    if (inputHashes is not null && inputHashes.Any(x => x is not null))
                    {
                        radii_Building.Add(radius);
                    }
                }

                result[reference!] = states;
                if (radii_Building.Count != 0)
                {
                    building2DCentroids_Compared.Add(building2DCentroid);
                    radii_Compared[reference!] = radii_Building;
                }
            }

            if (building2DCentroids_Compared.Count == 0)
            {
                return result;
            }

            List<(int Id, double X, double Y)>? ePWFileLocations = await ePWFilePostgreSQLConverter.GetEPWFileLocationsAsync(cancellationToken: cancellationToken);
            if (ePWFileLocations is null)
            {
                return null;
            }

            Dictionary<int, string?> contentHashes_EPWFile = [];
            foreach (int ePWFileId in building2DCentroids_Compared.Select(x => ePWFileLocations.NearestEPWFileId(x.X, x.Y)).OfType<int>().Distinct())
            {
                EPWFile? ePWFile = await ePWFilePostgreSQLConverter.GetEPWFileByIdAsync(ePWFileId, commandTimeout, cancellationToken);
                if (ePWFile is null)
                {
                    return null;
                }

                contentHashes_EPWFile[ePWFileId] = ePWFile.ToJsonObject().CanonicalContentHash();
            }

            foreach (List<string> references in building2DCentroids_Compared.SolarSolveTiles(tileSize) ?? [])
            {
                cancellationToken.ThrowIfCancellationRequested();

                (List<(string Reference, DiGi.Analytical.Building.Classes.BuildingModel? BuildingModel, int? EPWFileId, List<double> SolvedRadii, Dictionary<string, string>? InputHashes)> Buildings, List<DiGi.Analytical.Building.Classes.BuildingModel> Neighbours)? inputs = await building2DPostgreSQLConverter.BuildingSolarRadiationInputsAsync(
                    buildingModelPostgreSQLConverter,
                    countyId,
                    references.ToDictionary(x => x, x => radii_Compared[x]),
                    radii,
                    receiverCountMax,
                    ePWFileLocations,
                    contentHashes_EPWFile,
                    solverVersion,
                    commandTimeout,
                    cancellationToken);
                if (inputs is null)
                {
                    return null;
                }

                foreach ((string reference, DiGi.Analytical.Building.Classes.BuildingModel? _, int? _, List<double> _, Dictionary<string, string>? inputHashes_Today) in inputs.Value.Buildings)
                {
                    foreach (double radius in radii_Compared[reference])
                    {
                        string? inputHash = inputHashes_Today is not null && inputHashes_Today.TryGetValue(SolarRadiusText(radius), out string? value) ? value : null;
                        result[reference][radius] = inputHashes_Stored[(reference, radius)].SolarRadiationState(inputHash);
                    }
                }
            }

            return result;
        }
    }
}
