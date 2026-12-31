using DiGi.Core.Classes;
using DiGi.EPW.Classes;
using DiGi.GIS.PostgreSQL.Solar.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.Solar.Classes
{
    /// <summary>
    /// Represents the weather file of one station together with the id of that station, so that a solve whose buildings belong to several stations knows which file each of them takes.
    /// </summary>
    public class BuildingSolarRadiationWeather : SerializableObject, IGISPostgreSQLSolarSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(EPWFile))]
        private readonly EPWFile? ePWFile;

        [JsonInclude, JsonPropertyName(nameof(EPWFileId))]
        private readonly int ePWFileId;

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationWeather"/> class.
        /// </summary>
        /// <param name="ePWFileId">The id of the weather station, the <c>epw_file</c> row id that a building of a tile carries.</param>
        /// <param name="ePWFile">The weather file of the station. It is cloned.</param>
        public BuildingSolarRadiationWeather(int ePWFileId, EPWFile? ePWFile)
        {
            this.ePWFileId = ePWFileId;
            this.ePWFile = Core.Query.Clone(ePWFile);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationWeather"/> class by copying an existing one.
        /// </summary>
        /// <param name="buildingSolarRadiationWeather">The <see cref="BuildingSolarRadiationWeather"/> to copy from.</param>
        public BuildingSolarRadiationWeather(BuildingSolarRadiationWeather? buildingSolarRadiationWeather)
            : base(buildingSolarRadiationWeather)
        {
            if (buildingSolarRadiationWeather is not null)
            {
                ePWFileId = buildingSolarRadiationWeather.ePWFileId;
                ePWFile = Core.Query.Clone(buildingSolarRadiationWeather.ePWFile);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingSolarRadiationWeather"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized data.</param>
        public BuildingSolarRadiationWeather(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a clone of the weather file, or null.
        /// </summary>
        [JsonIgnore]
        public EPWFile? EPWFile => Core.Query.Clone(ePWFile);

        /// <summary>
        /// Gets the id of the weather station.
        /// </summary>
        [JsonIgnore]
        public int EPWFileId => ePWFileId;

        /// <summary>
        /// Gets the weather file, as a clone or as the stored instance.
        /// </summary>
        /// <param name="clone">True returns a clone. False returns the stored instance, which the caller must not change.</param>
        /// <returns>The weather file, or null.</returns>
        public EPWFile? GetEPWFile(bool clone)
        {
            return clone ? Core.Query.Clone(ePWFile) : ePWFile;
        }
    }
}
