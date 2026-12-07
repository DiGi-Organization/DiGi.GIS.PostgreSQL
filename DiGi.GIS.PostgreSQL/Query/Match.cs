using DiGi.GIS.Classes;
using DiGi.GIS.Enums;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Finds the <see cref="StatisticalUnit"/> matching the specified PostgreSQL <see cref="AdministrativeAreal2D"/> within the provided root statistical unit hierarchy.
        /// </summary>
        /// <param name="rootStatisticalUnit">The root statistical unit hierarchy.</param>
        /// <param name="administrativeAreal2D">The administrative area to match.</param>
        /// <returns>The matching <see cref="StatisticalUnit"/> if found; otherwise, null.</returns>
        public static StatisticalUnit? Match(this StatisticalUnit? rootStatisticalUnit, Classes.AdministrativeAreal2D? administrativeAreal2D)
        {
            if (rootStatisticalUnit is null || administrativeAreal2D is null)
            {
                return null;
            }

            return Match(rootStatisticalUnit, administrativeAreal2D.Name, administrativeAreal2D.Code, administrativeAreal2D.AdministrativeArealType);
        }

        /// <summary>
        /// Finds the <see cref="StatisticalUnit"/> matching the specified <see cref="AdministrativeAreal2DReference"/> within the provided root statistical unit hierarchy.
        /// </summary>
        /// <param name="rootStatisticalUnit">The root statistical unit hierarchy.</param>
        /// <param name="administrativeAreal2DReference">The administrative area reference to match.</param>
        /// <returns>The matching <see cref="StatisticalUnit"/> if found; otherwise, null.</returns>
        public static StatisticalUnit? Match(this StatisticalUnit? rootStatisticalUnit, AdministrativeAreal2DReference? administrativeAreal2DReference)
        {
            if (rootStatisticalUnit is null || administrativeAreal2DReference is null)
            {
                return null;
            }

            return Match(rootStatisticalUnit, administrativeAreal2DReference.Name, administrativeAreal2DReference.Code, administrativeAreal2DReference.AdministrativeArealType);
        }

        /// <summary>
        /// Finds the <see cref="StatisticalUnit"/> of a reference within the hierarchy, using the reference's territorial ancestor chain; for a subdivision, without containers.
        /// <para>See <see cref="Match(StatisticalUnit?, AdministrativeAreal2DReference?, AdministrativeAreal2DReferencePath?, IEnumerable{string?}?)"/>: a Warsaw subdivision then reaches its district only when it is a district itself.</para>
        /// </summary>
        /// <param name="rootStatisticalUnit">The root statistical unit hierarchy.</param>
        /// <param name="administrativeAreal2DReference">The reference to match.</param>
        /// <param name="administrativeAreal2DReferencePath">The reference's territorial ancestor chain, giving its municipality.</param>
        /// <returns>The matching <see cref="StatisticalUnit"/> if found; otherwise, null.</returns>
        public static StatisticalUnit? Match(this StatisticalUnit? rootStatisticalUnit, AdministrativeAreal2DReference? administrativeAreal2DReference, AdministrativeAreal2DReferencePath? administrativeAreal2DReferencePath)
        {
            return Match(rootStatisticalUnit, administrativeAreal2DReference, administrativeAreal2DReferencePath, null);
        }

        /// <summary>
        /// Finds the <see cref="StatisticalUnit"/> of a reference within the hierarchy, using the reference's territorial ancestor chain (DiGi-Organization/DiGi.GIS.PostgreSQL#148).
        /// <para><b>A subdivision</b> takes its municipality's unit - the path's municipality matched by <see cref="Match(StatisticalUnit?, AdministrativeAreal2DReference?)"/> - except where that municipality has district units (<see cref="DistrictStatisticalUnits"/>, Warsaw): there it takes the district whose name is the subdivision's own or, failing that, one of <paramref name="names_Container"/> (the subdivisions containing it, smallest first, as <see cref="ContainerIds"/> orders them), and the municipality when none is. A district's name is compared without its " - dzielnica" suffix, a subdivision's without a leading "Dzielnica", both upper-case. A subdivision is never matched by its name alone: the names of villages, estates and neighbourhoods repeat across the country, and before #148 a Warsaw neighbourhood took the unit of a same-named village elsewhere. Without a path, or a path without a municipality, a subdivision matches nothing.</para>
        /// <para><b>Any other reference</b> is matched by its own name and code, falling back to the path's municipality when it does not match.</para>
        /// </summary>
        /// <param name="rootStatisticalUnit">The root statistical unit hierarchy.</param>
        /// <param name="administrativeAreal2DReference">The reference to match.</param>
        /// <param name="administrativeAreal2DReferencePath">The reference's territorial ancestor chain, giving its municipality.</param>
        /// <param name="names_Container">The names of the subdivisions containing a subdivision, smallest first, or null when not known; read only where the municipality has district units.</param>
        /// <returns>The matching <see cref="StatisticalUnit"/> if found; otherwise, null.</returns>
        public static StatisticalUnit? Match(this StatisticalUnit? rootStatisticalUnit, AdministrativeAreal2DReference? administrativeAreal2DReference, AdministrativeAreal2DReferencePath? administrativeAreal2DReferencePath, IEnumerable<string?>? names_Container)
        {
            if (rootStatisticalUnit is null || administrativeAreal2DReference is null)
            {
                return null;
            }

            AdministrativeAreal2DReference? municipalityReference = administrativeAreal2DReferencePath?[Enums.AdministrativeArealType.Municipality];

            if (administrativeAreal2DReference.AdministrativeArealType != Enums.AdministrativeArealType.Subdivision)
            {
                StatisticalUnit? statisticalUnit = Match(rootStatisticalUnit, administrativeAreal2DReference);
                if (statisticalUnit is not null || municipalityReference is null)
                {
                    return statisticalUnit;
                }

                return Match(rootStatisticalUnit, municipalityReference);
            }

            if (municipalityReference is null)
            {
                return null;
            }

            StatisticalUnit? statisticalUnit_Municipality = Match(rootStatisticalUnit, municipalityReference);
            if (statisticalUnit_Municipality is null)
            {
                return null;
            }

            List<StatisticalUnit> statisticalUnits_District = DistrictStatisticalUnits(rootStatisticalUnit, statisticalUnit_Municipality);
            if (statisticalUnits_District.Count == 0)
            {
                return statisticalUnit_Municipality;
            }

            List<string?> names = [administrativeAreal2DReference.Name, .. names_Container ?? []];
            foreach (string? name in names)
            {
                string name_Subdivision = name?.Trim().ToUpperInvariant() ?? string.Empty;
                if (name_Subdivision.StartsWith("DZIELNICA ", StringComparison.Ordinal))
                {
                    name_Subdivision = name_Subdivision.Substring("DZIELNICA ".Length).Trim();
                }

                if (string.IsNullOrWhiteSpace(name_Subdivision))
                {
                    continue;
                }

                foreach (StatisticalUnit statisticalUnit_District in statisticalUnits_District)
                {
                    string name_District = statisticalUnit_District.Name?.Trim().ToUpperInvariant() ?? string.Empty;
                    int index = name_District.IndexOf(" - ", StringComparison.Ordinal);
                    if (index > 0)
                    {
                        name_District = name_District.Substring(0, index).Trim();
                    }

                    if (name_District == name_Subdivision)
                    {
                        return statisticalUnit_District;
                    }
                }
            }

            return statisticalUnit_Municipality;
        }

        /// <summary>
        /// Finds the <see cref="StatisticalUnit"/> matching the specified GIS Core <see cref="GIS.Classes.AdministrativeAreal2D"/> within the provided root statistical unit hierarchy.
        /// </summary>
        /// <param name="rootStatisticalUnit">The root statistical unit hierarchy.</param>
        /// <param name="administrativeAreal2D">The GIS administrative area to match.</param>
        /// <returns>The matching <see cref="StatisticalUnit"/> if found; otherwise, null.</returns>
        public static StatisticalUnit? Match(this StatisticalUnit? rootStatisticalUnit, GIS.Classes.AdministrativeAreal2D? administrativeAreal2D)
        {
            if (rootStatisticalUnit is null || administrativeAreal2D is null)
            {
                return null;
            }

            AdministrativeArealType? administrativeArealType = administrativeAreal2D switch
            {
                AdministrativeDivision administrativeDivision => (AdministrativeArealType?)administrativeDivision.AdministrativeDivisionType,
                AdministrativeSubdivision => Enums.AdministrativeArealType.Subdivision,
                _ => null
            };

            if (administrativeArealType is null)
            {
                return null;
            }

            return Match(rootStatisticalUnit, administrativeAreal2D.Name, administrativeAreal2D.Code, administrativeArealType.Value);
        }

        /// <summary>
        /// Finds the <see cref="StatisticalUnit"/> matching the leaf reference in the specified <see cref="AdministrativeAreal2DReferencePath"/> within the hierarchy.
        /// </summary>
        /// <param name="rootStatisticalUnit">The root statistical unit hierarchy.</param>
        /// <param name="administrativeAreal2DReferencePath">The reference path containing the territorial ancestor chain.</param>
        /// <returns>The matching <see cref="StatisticalUnit"/> if found; otherwise, null.</returns>
        public static StatisticalUnit? Match(this StatisticalUnit? rootStatisticalUnit, AdministrativeAreal2DReferencePath? administrativeAreal2DReferencePath)
        {
            if (rootStatisticalUnit is null || administrativeAreal2DReferencePath is null)
            {
                return null;
            }

            List<AdministrativeAreal2DReference> references = administrativeAreal2DReferencePath.AdministrativeAreal2DReferences;
            if (references.Count == 0)
            {
                return null;
            }

            AdministrativeAreal2DReference leaf = references[references.Count - 1];
            return Match(rootStatisticalUnit, leaf);
        }

        /// <summary>
        /// Finds the <see cref="StatisticalUnit"/> matching the specified territorial name, code, and administrative type.
        /// <para>A voivodeship, county or municipality is matched by its TERYT code (2, 4 or 7 digits) over every unit of that level first, and by its name only when no unit carries the code. A BDL unit identifier is another code space than TERYT - the voivodeship is its digits 3-4, the county its digits 8-9, the municipality its digits 10-12 - so a TERYT code is never compared with the start or the end of an identifier; the whole identifier is accepted as a code too.</para>
        /// <para>A name is compared whole, never by its ending: "DOLNOŚLĄSKIE" ends with "ŚLĄSKIE" and county names repeat across the country, so ending and unit-by-unit name matching took 3 voivodeships and 14 counties to a unit elsewhere. A county or municipality name is looked for only in the voivodeship its code names, when it has one.</para>
        /// <para>The code before the name also matters for a gmina that changed its type or county since the census: it is named by two units, the historical one holding no data from then on (DiGi-Organization/DiGi.GIS.PostgreSQL#149).</para>
        /// <para>A <see cref="Enums.AdministrativeArealType.Subdivision"/> matches nothing here: its name alone does not say where it is (DiGi-Organization/DiGi.GIS.PostgreSQL#148). Match a subdivision with its path, <see cref="Match(StatisticalUnit?, AdministrativeAreal2DReference?, AdministrativeAreal2DReferencePath?, IEnumerable{string?}?)"/>.</para>
        /// </summary>
        /// <param name="rootStatisticalUnit">The root statistical unit hierarchy.</param>
        /// <param name="name">The territorial entity name.</param>
        /// <param name="code">The territorial entity TERYT code.</param>
        /// <param name="administrativeArealType">The administrative area type.</param>
        /// <returns>The matching <see cref="StatisticalUnit"/> if found; otherwise, null.</returns>
        public static StatisticalUnit? Match(this StatisticalUnit? rootStatisticalUnit, string? name, string? code, AdministrativeArealType administrativeArealType)
        {
            if (rootStatisticalUnit is null)
            {
                return null;
            }

            if (administrativeArealType == Enums.AdministrativeArealType.Country)
            {
                return rootStatisticalUnit;
            }

            // A subdivision is not matched by its name alone: subdivision names repeat across the country, so a
            // name-only match took a Warsaw neighbourhood to a same-named village elsewhere (DiGi.GIS.PostgreSQL#148).
            // It is matched with its path instead - Match(StatisticalUnit?, AdministrativeAreal2DReference?, AdministrativeAreal2DReferencePath?, IEnumerable<string?>?).
            StatisticalUnitType statisticalUnitType;
            int length_Code;
            switch (administrativeArealType)
            {
                case Enums.AdministrativeArealType.Voivodeship:
                    statisticalUnitType = StatisticalUnitType.voivedships;
                    length_Code = 2;
                    break;

                case Enums.AdministrativeArealType.County:
                    statisticalUnitType = StatisticalUnitType.counties;
                    length_Code = 4;
                    break;

                case Enums.AdministrativeArealType.Municipality:
                    statisticalUnitType = StatisticalUnitType.municipalities;
                    length_Code = 7;
                    break;

                default:
                    return null;
            }

            IEnumerable<StatisticalUnit>? statisticalUnits = rootStatisticalUnit.GetStatisticalUnits(includeNested: true, x => x?.GetStatisticalUnitType() == statisticalUnitType);
            if (statisticalUnits is null)
            {
                return null;
            }

            string cleanName = name?.Trim().ToUpperInvariant() ?? string.Empty;
            string cleanCode = code?.Trim() ?? string.Empty;

            // The TERYT code a 12-digit BDL unit identifier stands for at the level asked for.
            string? Teryt(string? code_Unit)
            {
                if (code_Unit is null || code_Unit.Length != 12)
                {
                    return null;
                }

                string result = code_Unit.Substring(2, 2);
                if (length_Code >= 4)
                {
                    result += code_Unit.Substring(7, 2);
                }

                if (length_Code == 7)
                {
                    result += code_Unit.Substring(9, 3);
                }

                return result;
            }

            // The code first, over every unit, and only then the name.
            if (!string.IsNullOrWhiteSpace(cleanCode))
            {
                foreach (StatisticalUnit statisticalUnit in statisticalUnits)
                {
                    string? code_Unit = statisticalUnit.UnitCode?.Code;
                    if (code_Unit == cleanCode || Teryt(code_Unit) == cleanCode)
                    {
                        return statisticalUnit;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(cleanName))
            {
                return null;
            }

            // A county or municipality name repeats between voivodeships, a voivodeship name does not.
            if (length_Code > 2 && cleanCode.Length == length_Code)
            {
                string code_Voivodeship = cleanCode.Substring(0, 2);
                statisticalUnits = statisticalUnits.Where(x => Teryt(x.UnitCode?.Code)?.StartsWith(code_Voivodeship, StringComparison.Ordinal) == true);
            }

            if (administrativeArealType == Enums.AdministrativeArealType.Voivodeship)
            {
                foreach (StatisticalUnit voivodeship in statisticalUnits)
                {
                    string vName = voivodeship.Name?.Trim().ToUpperInvariant() ?? string.Empty;
                    if (vName == cleanName || vName == "WOJEWÓDZTWO " + cleanName || cleanName == "WOJEWÓDZTWO " + vName)
                    {
                        return voivodeship;
                    }
                }

                return null;
            }

            if (administrativeArealType == Enums.AdministrativeArealType.County)
            {
                foreach (StatisticalUnit county in statisticalUnits)
                {
                    string cName = county.Name?.Trim().ToUpperInvariant() ?? string.Empty;
                    int indexOD = cName.IndexOf(" OD ", StringComparison.Ordinal);
                    int indexDO = cName.IndexOf(" DO ", StringComparison.Ordinal);
                    if (indexOD > 0 || indexDO > 0)
                    {
                        indexOD = indexOD == -1 ? indexDO : indexOD;
                        indexDO = indexDO == -1 ? indexOD : indexDO;
                        cName = cName.Substring(0, Math.Min(indexOD, indexDO)).Trim();
                    }

                    if (cName == cleanName || cName == "POWIAT " + cleanName || cName == "POWIAT M. " + cleanName || cName == "POWIAT M. ST. " + cleanName || cName == "M. " + cleanName)
                    {
                        return county;
                    }
                }

                return null;
            }

            string normalizedAdminName = cleanName;
            if (normalizedAdminName.StartsWith("M. ST.", StringComparison.CurrentCulture))
            {
                normalizedAdminName = normalizedAdminName.Replace(" ", string.Empty) + " OD 2002";
            }
            else if (normalizedAdminName.StartsWith("M.", StringComparison.CurrentCulture))
            {
                normalizedAdminName = normalizedAdminName.Substring(2).Trim();
            }

            foreach (StatisticalUnit municipality in statisticalUnits)
            {
                string mName = municipality.Name?.Trim().ToUpperInvariant() ?? string.Empty;
                MunicipalityType? municipalityType = municipality.MunicipalityType();

                if (municipalityType.HasValue)
                {
                    if (normalizedAdminName.EndsWith("(GM. MIEJSKA)", StringComparison.CurrentCulture) && GIS.Query.IsUrban(municipalityType.Value))
                    {
                        mName = $"{mName} (GM. MIEJSKA)";
                    }
                    else if (normalizedAdminName.EndsWith("(GM. WIEJSKA)", StringComparison.CurrentCulture) && !GIS.Query.IsUrban(municipalityType.Value))
                    {
                        mName = $"{mName} (GM. WIEJSKA)";
                    }
                }

                if (mName == normalizedAdminName || mName == cleanName)
                {
                    return municipality;
                }
            }

            int parenStart = normalizedAdminName.LastIndexOf('(');
            if (parenStart > 0)
            {
                string baseName = normalizedAdminName.Substring(0, parenStart).Trim();
                foreach (StatisticalUnit municipality in statisticalUnits)
                {
                    string mName = municipality.Name?.Trim().ToUpperInvariant() ?? string.Empty;
                    if (mName == baseName)
                    {
                        return municipality;
                    }
                }
            }

            return null;
        }
    }
}
