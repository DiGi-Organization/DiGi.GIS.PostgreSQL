using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// One attribute key of an open building dataset, as the attribute completeness read maps it: the key itself, the paper role it stands for when it has one, and the source column that says whether a stored value was measured or estimated (DiGi.GIS.PostgreSQL#160).
    /// <para>The map is a constant table per dataset, returned by <see cref="Query.OpenBuildingAttributes(string?)"/> and seeded from the release register's <c>attribute_names</c>. An entry with a null <see cref="FlagKey"/> counts values only; an entry with a flag also splits its non-null values across <see cref="MeasuredValues"/>, <see cref="EstimatedValues"/> and - whatever falls in neither set - unknown.</para>
    /// </summary>
    public class OpenBuildingAttribute
    {
        private readonly string key;
        private readonly string? role;
        private readonly string? flagKey;
        private readonly List<string>? measuredValues;
        private readonly List<string>? estimatedValues;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingAttribute"/> class.
        /// </summary>
        /// <param name="key">The attribute key as it appears under <c>object -&gt; 'Attributes'</c>.</param>
        /// <param name="role">The paper role the key stands for (<see cref="Constants.OpenBuildingAttributeRole"/>), or null when the key carries no role.</param>
        /// <param name="flagKey">The key of the attribute whose value says whether the stored value was measured or estimated, or null when the dataset marks no value that way.</param>
        /// <param name="measuredValues">The flag values that classify a stored value as measured; used only when <paramref name="flagKey"/> is set.</param>
        /// <param name="estimatedValues">The flag values that classify a stored value as estimated; used only when <paramref name="flagKey"/> is set.</param>
        public OpenBuildingAttribute(string key, string? role = null, string? flagKey = null, IEnumerable<string>? measuredValues = null, IEnumerable<string>? estimatedValues = null)
        {
            this.key = key;
            this.role = role;
            this.flagKey = flagKey;
            this.measuredValues = measuredValues is null ? null : [.. measuredValues];
            this.estimatedValues = estimatedValues is null ? null : [.. estimatedValues];
        }

        /// <summary>
        /// Gets the attribute key as it appears under <c>object -&gt; 'Attributes'</c>.
        /// </summary>
        public string Key => key;

        /// <summary>
        /// Gets the paper role the key stands for (<see cref="Constants.OpenBuildingAttributeRole"/>), or null when the key carries no role.
        /// </summary>
        public string? Role => role;

        /// <summary>
        /// Gets the key of the attribute whose value says whether the stored value was measured or estimated, or null when the dataset marks no value that way.
        /// </summary>
        public string? FlagKey => flagKey;

        /// <summary>
        /// Gets the flag values that classify a stored value as measured, or null when <see cref="FlagKey"/> is null.
        /// </summary>
        public List<string>? MeasuredValues => measuredValues;

        /// <summary>
        /// Gets the flag values that classify a stored value as estimated, or null when <see cref="FlagKey"/> is null.
        /// </summary>
        public List<string>? EstimatedValues => estimatedValues;
    }
}
