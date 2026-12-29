using DiGi.GIS.PostgreSQL.Solar.Compute;
using DiGi.Solar.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DiGi.GIS.PostgreSQL.Solar
{
    public static partial class Query
    {
        /// <summary>
        /// Computes the hash of everything a solar radiation result of one building and radius is solved from (DiGi.GIS.PostgreSQL#186).
        /// <para>Hashed: the content of the building, the contents of the neighbours <see cref="Compute.Query.SolarNeighbourBuildingModels"/> chooses, in any order, the content of the weather file, the radius as it is solved and stored, the solver version, and the angle tolerance, distance tolerance and solver type the solve runs with. Two results with the same hash were solved from the same input.</para>
        /// <para>A content hash is that of the object as it is stored (<c>BuildingModelContentHash</c> for a model, <c>CanonicalContentHash</c> of <c>EPWFile.ToJsonObject()</c> for the weather file). Null means the input is not fully known, never that it is empty.</para>
        /// </summary>
        /// <param name="buildingModel">The receiving building model.</param>
        /// <param name="contentHash">The content hash of the receiving model.</param>
        /// <param name="neighbours">The candidate neighbour models with their planar bounding boxes and content hashes. The receiver may be among them.</param>
        /// <param name="contentHash_EPWFile">The content hash of the weather file.</param>
        /// <param name="radius">The neighbour radius, in m.</param>
        /// <param name="solverVersion">The solver version the result is stored under.</param>
        /// <returns>The 64-character hash, or null when the model, the radius or a content hash - of the building, the weather file or a chosen neighbour - is missing.</returns>
        public static string? BuildingInputHash(this DiGi.Analytical.Building.Classes.BuildingModel? buildingModel, string? contentHash, IEnumerable<(DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, double XMin, double YMin, double XMax, double YMax, string? ContentHash)>? neighbours, string? contentHash_EPWFile, double radius, int solverVersion)
        {
            if (buildingModel is null || string.IsNullOrWhiteSpace(contentHash) || string.IsNullOrWhiteSpace(contentHash_EPWFile))
            {
                return null;
            }

            List<double>? radii = new double[] { radius }.SolarSolveRadii();
            if (radii is null || radii.Count != 1)
            {
                return null;
            }

            List<(DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, double XMin, double YMin, double XMax, double YMax)> neighbours_Candidate = [];
            Dictionary<DiGi.Analytical.Building.Classes.BuildingModel, string?> contentHashes_ByBuildingModel = [];
            foreach ((DiGi.Analytical.Building.Classes.BuildingModel buildingModel_Neighbour, double xMin, double yMin, double xMax, double yMax, string? contentHash_Neighbour) in neighbours ?? [])
            {
                if (buildingModel_Neighbour is null)
                {
                    continue;
                }

                neighbours_Candidate.Add((buildingModel_Neighbour, xMin, yMin, xMax, yMax));
                contentHashes_ByBuildingModel.TryAdd(buildingModel_Neighbour, contentHash_Neighbour);
            }

            // The choice the solve makes, applied to the same candidates.
            List<string> contentHashes_Neighbour = [];
            foreach (DiGi.Analytical.Building.Classes.BuildingModel buildingModel_Neighbour in buildingModel.SolarNeighbourBuildingModels(neighbours_Candidate, radii[0]) ?? [])
            {
                string? contentHash_Neighbour = contentHashes_ByBuildingModel[buildingModel_Neighbour];
                if (string.IsNullOrWhiteSpace(contentHash_Neighbour))
                {
                    return null;
                }

                contentHashes_Neighbour.Add(contentHash_Neighbour!);
            }

            contentHashes_Neighbour.Sort(StringComparer.Ordinal);

            // Named one by one: serialized options would carry their time series, which defaults to the current time.
            ShadingSolverOptions shadingSolverOptions = Analytical.Solar.Create.SolarShadingSolverOptions();

            // The leading number is the version of this text; change it whenever a line is added, removed or written differently.
            StringBuilder stringBuilder = new();
            stringBuilder.Append("1\n").Append(contentHash).Append('\n');
            foreach (string contentHash_Neighbour in contentHashes_Neighbour)
            {
                stringBuilder.Append("n:").Append(contentHash_Neighbour).Append('\n');
            }

            stringBuilder.Append(contentHash_EPWFile).Append('\n')
                .Append(radii[0].ToString("R", CultureInfo.InvariantCulture)).Append('\n')
                .Append(solverVersion.ToString(CultureInfo.InvariantCulture)).Append('\n')
                .Append(shadingSolverOptions.AngleTolerance.ToString("R", CultureInfo.InvariantCulture)).Append('\n')
                .Append(shadingSolverOptions.Tolerance.ToString("R", CultureInfo.InvariantCulture)).Append('\n')
                .Append(shadingSolverOptions.ShadingSolverType.ToString());

            return DiGi.GIS.Query.ContentHash(Encoding.UTF8.GetBytes(stringBuilder.ToString()));
        }
    }
}
