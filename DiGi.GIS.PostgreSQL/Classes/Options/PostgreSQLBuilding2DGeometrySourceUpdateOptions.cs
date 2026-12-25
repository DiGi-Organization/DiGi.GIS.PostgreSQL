using DiGi.Core.Classes;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// Options of <see cref="PostgreSQLBuilding2DGeometrySourceUpdateTask"/>.
    /// </summary>
    public class PostgreSQLBuilding2DGeometrySourceUpdateOptions : SerializableOptions
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLBuilding2DGeometrySourceUpdateOptions"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized data.</param>
        public PostgreSQLBuilding2DGeometrySourceUpdateOptions(JsonObject jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLBuilding2DGeometrySourceUpdateOptions"/> class with default values.
        /// </summary>
        public PostgreSQLBuilding2DGeometrySourceUpdateOptions()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLBuilding2DGeometrySourceUpdateOptions"/> class by copying an existing one.
        /// </summary>
        /// <param name="postgreSQLBuilding2DGeometrySourceUpdateOptions">The options to copy.</param>
        public PostgreSQLBuilding2DGeometrySourceUpdateOptions(PostgreSQLBuilding2DGeometrySourceUpdateOptions postgreSQLBuilding2DGeometrySourceUpdateOptions)
            : base(postgreSQLBuilding2DGeometrySourceUpdateOptions)
        {
            if (postgreSQLBuilding2DGeometrySourceUpdateOptions is not null)
            {
                BatchSize = postgreSQLBuilding2DGeometrySourceUpdateOptions.BatchSize;
                CommandTimeout = postgreSQLBuilding2DGeometrySourceUpdateOptions.CommandTimeout;
                SourcePath = postgreSQLBuilding2DGeometrySourceUpdateOptions.SourcePath;
            }
        }

        /// <summary>
        /// Gets or sets the number of references written in one statement.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(BatchSize))]
        public int BatchSize { get; set; } = 1000;

        /// <summary>
        /// Gets or sets the timeout in seconds of each database command.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(CommandTimeout))]
        public int CommandTimeout { get; set; } = 600;

        /// <summary>
        /// Gets or sets the path of the BDOT10k package: a county zip, or a zip holding county zips at any depth.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(SourcePath))]
        public string? SourcePath { get; set; } = null;
    }
}
