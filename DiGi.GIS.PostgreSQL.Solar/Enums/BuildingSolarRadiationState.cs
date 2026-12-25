using System.ComponentModel;

namespace DiGi.GIS.PostgreSQL.Solar.Enums
{
    /// <summary>
    /// Represents how the stored solar radiation result of one building and radius compares with what it would be solved from today (D128).
    /// <para>The values rise with the need to solve again, so the state of a building over several radii is the largest of them.</para>
    /// </summary>
    public enum BuildingSolarRadiationState
    {
        /// <summary>
        /// Not compared.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// A stored result was solved from the same input.
        /// </summary>
        [Description("Up to date")] UpToDate = 1,

        /// <summary>
        /// A result is stored, but whether its input is still the same cannot be told: it carries no input hash, or the input of today is not fully known.
        /// </summary>
        [Description("Unknown age")] UnknownAge = 2,

        /// <summary>
        /// Every stored result that carries an input hash was solved from another input.
        /// </summary>
        [Description("Changed")] Changed = 3,

        /// <summary>
        /// No result is stored.
        /// </summary>
        [Description("Missing")] Missing = 4,
    }
}
