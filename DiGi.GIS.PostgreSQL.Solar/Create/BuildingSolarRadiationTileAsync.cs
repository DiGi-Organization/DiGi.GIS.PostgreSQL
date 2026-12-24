using DiGi.Geometry.Planar.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.GIS.Analytical.Solar;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Solar.Classes;
using System;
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
        /// <para>The rules are those of <c>BuildingSolarRadiationSolveTask</c>, which reads the same for its own solve: the neighbours are everything in the smallest circle around the centre of the tile that holds the circle of every receiver, a building goes with its nearest weather station, and one without a stored model goes in without a model. Whatever is changed in one of the two is changed in the other.</para>
        /// <para>The hashes are those of the models that are put in, taken from the stored objects of the same read, so a building imported again later is found as changed. Buildings and models are sorted, so the same data gives the same tile.</para>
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
            if (building2DPostgreSQLConverter is null || buildingModelPostgreSQLConverter is null || radii_ByReference is null || radii is null || radii.Count == 0 || ePWFileLocations is null)
            {
                return null;
            }

            List<BuildingModel>? buildingModels_Stored = await buildingModelPostgreSQLConverter.GetItemsByReferencesAsync(radii_ByReference.Keys, countyId, null, true, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (buildingModels_Stored is null)
            {
                return null;
            }

            double radius_Max = radii.Max();
            SortedDictionary<string, (DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, string? ContentHash, Circle2D? Circle)> receivers = new(StringComparer.Ordinal);
            foreach (BuildingModel? buildingModel_Stored in buildingModels_Stored)
            {
                // Hashed before the conversion, from the object as it is stored.
                string? contentHash = buildingModel_Stored?.Object.BuildingModelContentHash();
                if (buildingModel_Stored?.ToDiGi() is not DiGi.Analytical.Building.Classes.BuildingModel buildingModel
                    || !buildingModel.TryGetValue(GIS.Analytical.Enums.BuildingModelParameter.Reference, out string? reference)
                    || string.IsNullOrWhiteSpace(reference)
                    || !radii_ByReference.ContainsKey(reference!)
                    || receivers.ContainsKey(reference!))
                {
                    continue;
                }

                buildingModel.TryPrepareSolarReceiver(receiverCountMax, radius_Max, out _, out Circle2D? circle2D, out _, out _);
                receivers[reference!] = (buildingModel, contentHash, circle2D);
            }

            List<(DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, double XMin, double YMin, double XMax, double YMax, string? ContentHash)> neighbours = [];
            List<Circle2D> circle2Ds = [.. receivers.Values.Where(x => x.Circle is not null).Select(x => x.Circle!)];
            if (circle2Ds.Count != 0 && radius_Max > 0)
            {
                double x_Centre = circle2Ds.Average(x => x.Center!.X);
                double y_Centre = circle2Ds.Average(x => x.Center!.Y);
                double radius_Tile = circle2Ds.Max(x => Math.Sqrt(Math.Pow(x.Center!.X - x_Centre, 2) + Math.Pow(x.Center!.Y - y_Centre, 2)) + x.Radius);

                List<(int CountyId, BuildingModel BuildingModel)>? buildingModels_Neighbour = await building2DPostgreSQLConverter.BuildingModelRowsByCircle2DAsync(buildingModelPostgreSQLConverter, new Circle2D(new Point2D(x_Centre, y_Centre), radius_Tile), commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                if (buildingModels_Neighbour is null)
                {
                    return null;
                }

                foreach ((int _, BuildingModel buildingModel_Stored) in buildingModels_Neighbour)
                {
                    string? contentHash = buildingModel_Stored.Object.BuildingModelContentHash();
                    if (buildingModel_Stored.ToDiGi() is DiGi.Analytical.Building.Classes.BuildingModel buildingModel && buildingModel.GetBoundingBox() is BoundingBox3D boundingBox3D && boundingBox3D.Min is Point3D min && boundingBox3D.Max is Point3D max)
                    {
                        neighbours.Add((buildingModel, min.X, min.Y, max.X, max.Y, contentHash));
                    }
                }

                neighbours = [.. neighbours.OrderBy(x => x.BuildingModel.Guid).ThenBy(x => x.ContentHash, StringComparer.Ordinal)];
            }

            List<BuildingSolarRadiationTileBuilding> buildings = [];
            foreach ((string reference, List<double> radii_Building) in radii_ByReference.OrderBy(x => x.Key, StringComparer.Ordinal))
            {
                cancellationToken.ThrowIfCancellationRequested();

                IEnumerable<double> radii_Solved = radii.Where(x => !radii_Building.Contains(x));
                if (!receivers.TryGetValue(reference, out (DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, string? ContentHash, Circle2D? Circle) receiver))
                {
                    buildings.Add(new BuildingSolarRadiationTileBuilding(reference, null, null, radii_Solved));
                    continue;
                }

                Point2D? centre = receiver.Circle is null ? null : receiver.BuildingModel.SolarNeighbourCircle(0)?.Center;
                int? ePWFileId = centre is null ? null : ePWFileLocations.NearestEPWFileId(centre.X, centre.Y);

                Dictionary<string, string> inputHashes = [];
                if (ePWFileId is not null && contentHashes_EPWFile is not null && contentHashes_EPWFile.TryGetValue(ePWFileId.Value, out string? contentHash_EPWFile))
                {
                    foreach (double radius in radii_Building)
                    {
                        if (receiver.BuildingModel.BuildingInputHash(receiver.ContentHash, neighbours, contentHash_EPWFile, radius, solverVersion) is string inputHash)
                        {
                            inputHashes[Query.SolarRadiusText(radius)] = inputHash;
                        }
                    }
                }

                buildings.Add(new BuildingSolarRadiationTileBuilding(reference, receiver.BuildingModel, ePWFileId, radii_Solved, inputHashes));
            }

            return new BuildingSolarRadiationTile(countyId, buildings, neighbours.Select(x => x.BuildingModel));
        }
    }
}
