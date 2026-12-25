using DiGi.Core.Classes;
using DiGi.GIS.Classes;
using DiGi.GIS.Enums;
using DiGi.GIS.PostgreSQL.Enums;
using DiGi.GIS.PostgreSQL.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// Fills the geometry source of the buildings already stored, from a BDOT10k package (DiGi-Organization/DiGi.GIS.PostgreSQL#165). This is the backfill path for existing rows.
    /// <para>It never inserts and never changes an identifier: rows are matched by reference within each polygon part of the county the file names, and only the geometry source is written. Re-running the import instead would rewrite every column and could add a row, with a new identifier, beside one filed under another part.</para>
    /// <para>A run is resumable per county: a county whose parts hold no row without a source is not read again. A stored building missing from the package keeps no source, so use the package the buildings were imported from.</para>
    /// </summary>
    public class PostgreSQLBuilding2DGeometrySourceUpdateTask : ReportableBackgroundTask<long>, IGISPostgreSQLObject
    {
        private readonly AdministrativeAreal2DPostgreSQLConverter administrativeAreal2DPostgreSQLConverter;

        private readonly Building2DPostgreSQLConverter building2DPostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLBuilding2DGeometrySourceUpdateTask"/> class.
        /// </summary>
        /// <param name="gISPostgreSQLConverterManager">The manager supplying the converters of the database written.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="gISPostgreSQLConverterManager"/> is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when a required converter is not registered.</exception>
        public PostgreSQLBuilding2DGeometrySourceUpdateTask(GISPostgreSQLConverterManager? gISPostgreSQLConverterManager)
        {
            ArgumentNullException.ThrowIfNull(gISPostgreSQLConverterManager);

            administrativeAreal2DPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<AdministrativeAreal2DPostgreSQLConverter>() ?? throw new InvalidOperationException($"{nameof(AdministrativeAreal2DPostgreSQLConverter)} not registered in converter manager.");
            building2DPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<Building2DPostgreSQLConverter>() ?? throw new InvalidOperationException($"{nameof(Building2DPostgreSQLConverter)} not registered in converter manager.");
        }

        /// <summary>
        /// Gets or sets the options of the next run.
        /// </summary>
        public PostgreSQLBuilding2DGeometrySourceUpdateOptions PostgreSQLBuilding2DGeometrySourceUpdateOptions { get; set; } = new();

        /// <summary>
        /// Gets the codes of the counties of the last run that could not be written.
        /// </summary>
        public List<string> FailedCodes { get; } = [];

        /// <summary>
        /// Gets the number of counties of the last run found in the package.
        /// </summary>
        public int CountyCount { get; private set; }

        /// <summary>
        /// Gets the number of rows written by the last run.
        /// </summary>
        public long UpdatedCount { get; private set; }

        /// <inheritdoc/>
        protected override async Task<bool> ExecuteAsync(IProgress<long> progress, CancellationToken cancellationToken)
        {
            PostgreSQLBuilding2DGeometrySourceUpdateOptions ??= new();
            FailedCodes.Clear();
            CountyCount = 0;
            UpdatedCount = 0;

            string? sourcePath = PostgreSQLBuilding2DGeometrySourceUpdateOptions.SourcePath;
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: SourcePath is required and has to exist - point it at a BDOT10k package: {SourcePath}", nameof(PostgreSQLBuilding2DGeometrySourceUpdateTask), sourcePath ?? string.Empty);
                return false;
            }

            using ZipArchive zipArchive = ZipFile.OpenRead(sourcePath);
            await UpdateAsync(zipArchive, System.IO.Path.GetFileName(sourcePath), progress, cancellationToken);

            if (CountyCount == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: no {Sufix} file was found in {SourcePath}", nameof(PostgreSQLBuilding2DGeometrySourceUpdateTask), GIS.Constants.FileNameSufix.OT_BUBD_A, sourcePath!);
                return false;
            }

            Serilog.Modify.Log("{Type}: {UpdatedCount} rows written over {CountyCount} counties, {FailedCount} failed: {FailedCodes}", nameof(PostgreSQLBuilding2DGeometrySourceUpdateTask), UpdatedCount, CountyCount, FailedCodes.Count, string.Join(", ", FailedCodes));
            return FailedCodes.Count == 0;
        }

        private async Task UpdateAsync(ZipArchive zipArchive, string fileName, IProgress<long> progress, CancellationToken cancellationToken)
        {
            List<ZipArchiveEntry> zipArchiveEntries = [.. zipArchive.Entries.Where(x => x.Name.EndsWith(GIS.Constants.FileNameSufix.OT_BUBD_A, StringComparison.OrdinalIgnoreCase))];
            if (zipArchiveEntries.Count != 0)
            {
                // The county code is read from the name of the zip holding the files, as the import reads it.
                string code = System.IO.Path.GetFileNameWithoutExtension(fileName).ToUpper(CultureInfo.InvariantCulture);
                int index = code.IndexOf('_');
                if (index != -1)
                {
                    code = code[..index];
                }

                CountyCount++;

                try
                {
                    await UpdateCountyAsync(code, zipArchiveEntries, progress, cancellationToken);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: county {Code} failed: {Message}", nameof(PostgreSQLBuilding2DGeometrySourceUpdateTask), code, exception.Message);
                    FailedCodes.Add(code);
                }
            }

            foreach (ZipArchiveEntry zipArchiveEntry in zipArchive.Entries)
            {
                if (!zipArchiveEntry.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                cancellationToken.ThrowIfCancellationRequested();

                using Stream stream = zipArchiveEntry.Open();
                using ZipArchive zipArchive_Entry = new(stream, ZipArchiveMode.Read);

                await UpdateAsync(zipArchive_Entry, zipArchiveEntry.Name, progress, cancellationToken);
            }
        }

        private async Task UpdateCountyAsync(string code, List<ZipArchiveEntry> zipArchiveEntries, IProgress<long> progress, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int commandTimeout = PostgreSQLBuilding2DGeometrySourceUpdateOptions.CommandTimeout;

            HashSet<int>? countyIds = await administrativeAreal2DPostgreSQLConverter.GetIdsByCodeAsync(code, AdministrativeArealType.County, commandTimeout, cancellationToken);
            if (countyIds is null || countyIds.Count == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: no county is stored with the code {Code}", nameof(PostgreSQLBuilding2DGeometrySourceUpdateTask), code);
                FailedCodes.Add(code);
                return;
            }

            long? count_Missing = await MissingCountAsync(countyIds, commandTimeout, cancellationToken);
            if (count_Missing is null)
            {
                FailedCodes.Add(code);
                return;
            }

            if (count_Missing == 0)
            {
                Serilog.Modify.Log("{Type}: county {Code} has no building without a geometry source, not read", nameof(PostgreSQLBuilding2DGeometrySourceUpdateTask), code);
                return;
            }

            GISModel gISModel = new();
            foreach (ZipArchiveEntry zipArchiveEntry in zipArchiveEntries)
            {
                cancellationToken.ThrowIfCancellationRequested();

                using Stream stream = zipArchiveEntry.Open();
                GIS.Modify.AddRange(gISModel, stream);
            }

            Dictionary<string, BuildingGeometrySource> geometrySources_ByReference = [];
            foreach (GIS.Classes.Building2D building2D in gISModel.GetObjects<GIS.Classes.Building2D>() ?? [])
            {
                if (building2D.Reference is string reference)
                {
                    geometrySources_ByReference[reference] = building2D.GeometrySource;
                }
            }

            if (geometrySources_ByReference.Count == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: county {Code}: no building could be read from the package", nameof(PostgreSQLBuilding2DGeometrySourceUpdateTask), code);
                FailedCodes.Add(code);
                return;
            }

            long updatedCount_County = 0;
            foreach (int countyId in countyIds.OrderBy(x => x))
            {
                long? updatedCount = await building2DPostgreSQLConverter.UpdateGeometrySourcesAsync(countyId, geometrySources_ByReference, PostgreSQLBuilding2DGeometrySourceUpdateOptions.BatchSize, commandTimeout, cancellationToken);
                if (updatedCount is null)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: county part {CountyId} of {Code} could not be written", nameof(PostgreSQLBuilding2DGeometrySourceUpdateTask), countyId, code);
                    FailedCodes.Add(code);
                    return;
                }

                updatedCount_County += updatedCount.Value;
                UpdatedCount += updatedCount.Value;
                progress.Report(UpdatedCount);
            }

            long? count_Left = await MissingCountAsync(countyIds, commandTimeout, cancellationToken);
            Serilog.Modify.Log("{Type}: county {Code}: {BuildingCount} buildings read, {UpdatedCount} rows written, {MissingCount} left without a source", nameof(PostgreSQLBuilding2DGeometrySourceUpdateTask), code, geometrySources_ByReference.Count, updatedCount_County, count_Left?.ToString(CultureInfo.InvariantCulture) ?? "an unknown number");
        }

        private async Task<long?> MissingCountAsync(IEnumerable<int> countyIds, int commandTimeout, CancellationToken cancellationToken)
        {
            List<Building2DGeometrySourceSummaryResult>? building2DGeometrySourceSummaryResults = await building2DPostgreSQLConverter.GetGeometrySourceSummariesByCountyIdsAsync(countyIds, commandTimeout, cancellationToken);

            return building2DGeometrySourceSummaryResults?.Where(x => x.GeometrySource == BuildingGeometrySource.Undefined).Sum(x => x.Count);
        }
    }
}
