using System.ComponentModel;

namespace DiGi.GIS.PostgreSQL.Solar.Enums
{
    /// <summary>
    /// Represents which buildings of a county part a solar radiation run takes, per radius (D128).
    /// </summary>
    public enum BuildingSelection
    {
        /// <summary>
        /// No choice; a run is refused.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Only what has no stored result.
        /// </summary>
        [Description("Missing")] Missing = 1,

        /// <summary>
        /// What has no stored result, and what was stored from another input: the building or its surroundings changed.
        /// </summary>
        [Description("Missing or changed")] MissingOrChanged = 2,

        /// <summary>
        /// Everything, stored or not.
        /// </summary>
        [Description("All")] All = 3,
    }
}
