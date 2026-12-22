using System.Collections.Generic;
using DiGi.GIS.PostgreSQL.Classes;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Maps a dataset key of the open building datasets import to the attribute keys its footprints are counted by (DiGi.GIS.PostgreSQL#160).
        /// <para>The table is seeded from the release register's <c>attribute_names</c> (GET gis/openbuilding/datasets), so it holds one entry per key the releases of that dataset actually carry. A role states which paper quantity a key stands for; a null role counts the key without interpreting it.</para>
        /// </summary>
        /// <param name="datasetKey">The dataset key to resolve.</param>
        /// <returns>The attribute keys the dataset is counted by, or null when the key names no dataset.</returns>
        public static List<OpenBuildingAttribute>? OpenBuildingAttributes(string? datasetKey)
        {
            if (string.IsNullOrWhiteSpace(datasetKey))
            {
                return null;
            }

            switch (datasetKey!.Trim().ToUpperInvariant())
            {
                // The flag vocabulary is the real EUBUCCO v0.2 source values seen in the pilot files (DiGi.GIS.PostgreSQL#133): "estimated" is EUBUCCO's own marker for a model-estimated value, and the msft value is deliberately in neither set - it is Microsoft ML model output whose measured-or-estimated classification is the paper's definition to confirm on the pilot run (DiGi.GIS.PostgreSQL#160).
                case "EUBUCCO":
                    return
                    [
                        new OpenBuildingAttribute("city_id"),
                        new OpenBuildingAttribute("construction_year", Constants.OpenBuildingAttributeRole.YearBuilt, "construction_year_source", ["gov-poland", "osm"], ["estimated"]),
                        new OpenBuildingAttribute("construction_year_confidence_lower"),
                        new OpenBuildingAttribute("construction_year_confidence_upper"),
                        new OpenBuildingAttribute("construction_year_source"),
                        new OpenBuildingAttribute("construction_year_source_ids"),
                        new OpenBuildingAttribute("fid"),
                        new OpenBuildingAttribute("floors", Constants.OpenBuildingAttributeRole.Levels, "floors_source", ["gov-poland", "osm"], ["estimated"]),
                        new OpenBuildingAttribute("floors_confidence_lower"),
                        new OpenBuildingAttribute("floors_confidence_upper"),
                        new OpenBuildingAttribute("floors_source"),
                        new OpenBuildingAttribute("floors_source_ids"),
                        new OpenBuildingAttribute("geometry_source"),
                        new OpenBuildingAttribute("geometry_source_id"),
                        new OpenBuildingAttribute("height", Constants.OpenBuildingAttributeRole.Height, "height_source", ["gov-poland", "osm"], ["estimated"]),
                        new OpenBuildingAttribute("height_confidence_lower"),
                        new OpenBuildingAttribute("height_confidence_upper"),
                        new OpenBuildingAttribute("height_source"),
                        new OpenBuildingAttribute("height_source_ids"),
                        new OpenBuildingAttribute("id"),
                        new OpenBuildingAttribute("region_id"),
                        new OpenBuildingAttribute("subtype", Constants.OpenBuildingAttributeRole.Function, "subtype_source", ["gov-poland", "osm"], ["estimated"]),
                        new OpenBuildingAttribute("subtype_confidence"),
                        new OpenBuildingAttribute("subtype_raw"),
                        new OpenBuildingAttribute("subtype_source"),
                        new OpenBuildingAttribute("subtype_source_ids"),
                        new OpenBuildingAttribute("type", Constants.OpenBuildingAttributeRole.Function, "type_source", ["gov-poland", "osm"], ["estimated"]),
                        new OpenBuildingAttribute("type_confidence"),
                        new OpenBuildingAttribute("type_source"),
                        new OpenBuildingAttribute("type_source_ids")
                    ];

                case "OVERTURE":
                    return
                    [
                        new OpenBuildingAttribute("bbox"),
                        new OpenBuildingAttribute("class", Constants.OpenBuildingAttributeRole.Function),
                        new OpenBuildingAttribute("facade_color"),
                        new OpenBuildingAttribute("facade_material"),
                        new OpenBuildingAttribute("has_parts"),
                        new OpenBuildingAttribute("height", Constants.OpenBuildingAttributeRole.Height),
                        new OpenBuildingAttribute("id"),
                        new OpenBuildingAttribute("is_underground"),
                        new OpenBuildingAttribute("level"),
                        new OpenBuildingAttribute("min_floor"),
                        new OpenBuildingAttribute("min_height"),
                        new OpenBuildingAttribute("names"),
                        new OpenBuildingAttribute("num_floors", Constants.OpenBuildingAttributeRole.Levels),
                        new OpenBuildingAttribute("num_floors_underground"),
                        new OpenBuildingAttribute("roof_color"),
                        new OpenBuildingAttribute("roof_direction"),
                        new OpenBuildingAttribute("roof_height"),
                        new OpenBuildingAttribute("roof_material"),
                        new OpenBuildingAttribute("roof_orientation"),
                        new OpenBuildingAttribute("roof_shape"),
                        new OpenBuildingAttribute("sources"),
                        new OpenBuildingAttribute("subtype", Constants.OpenBuildingAttributeRole.Function),
                        new OpenBuildingAttribute("version")
                    ];

                case "OSM":
                    return
                    [
                        new OpenBuildingAttribute("building", Constants.OpenBuildingAttributeRole.Function),
                        new OpenBuildingAttribute("building:architecture"),
                        new OpenBuildingAttribute("building:colour"),
                        new OpenBuildingAttribute("building:condition"),
                        new OpenBuildingAttribute("building:facade:colour"),
                        new OpenBuildingAttribute("building:fireproof"),
                        new OpenBuildingAttribute("building:flats"),
                        new OpenBuildingAttribute("building:floor"),
                        new OpenBuildingAttribute("building:floor_area"),
                        new OpenBuildingAttribute("building:foundation"),
                        new OpenBuildingAttribute("building:level"),
                        new OpenBuildingAttribute("building:level:-1"),
                        new OpenBuildingAttribute("building:levels", Constants.OpenBuildingAttributeRole.Levels),
                        new OpenBuildingAttribute("building:levels:aboveground"),
                        new OpenBuildingAttribute("building:levels:roof"),
                        new OpenBuildingAttribute("building:levels:underground"),
                        new OpenBuildingAttribute("building:material"),
                        new OpenBuildingAttribute("building:material:concrete"),
                        new OpenBuildingAttribute("building:max_level"),
                        new OpenBuildingAttribute("building:min_level"),
                        new OpenBuildingAttribute("building:name"),
                        new OpenBuildingAttribute("building:part"),
                        new OpenBuildingAttribute("building:parts"),
                        new OpenBuildingAttribute("building:prefabricated"),
                        new OpenBuildingAttribute("building:roof"),
                        new OpenBuildingAttribute("building:shape"),
                        new OpenBuildingAttribute("building:start_date", Constants.OpenBuildingAttributeRole.YearBuilt),
                        new OpenBuildingAttribute("building:style"),
                        new OpenBuildingAttribute("building:underground"),
                        new OpenBuildingAttribute("building:usage:pl"),
                        new OpenBuildingAttribute("building:use"),
                        new OpenBuildingAttribute("building:use:parking"),
                        new OpenBuildingAttribute("building:use:pl"),
                        new OpenBuildingAttribute("building:use:residential"),
                        new OpenBuildingAttribute("building:use:retail"),
                        new OpenBuildingAttribute("building:walls"),
                        new OpenBuildingAttribute("building:wikipedia"),
                        new OpenBuildingAttribute("building_1"),
                        new OpenBuildingAttribute("buildingpart"),
                        new OpenBuildingAttribute("buildingpart:verticalpassage"),
                        new OpenBuildingAttribute("buildingpart:verticalpassage:floorrange"),
                        new OpenBuildingAttribute("source"),
                        // The standard OpenStreetMap tag for the construction year; building:start_date above is its rare variant. Both carry the role and are counted per key, so their counts are not additive - one object may carry both.
                        new OpenBuildingAttribute("start_date", Constants.OpenBuildingAttributeRole.YearBuilt),
                        // Not in the pilot release's keys, because the reader of that import did not keep the tag: it counts zero until the extract is imported again.
                        new OpenBuildingAttribute("height", Constants.OpenBuildingAttributeRole.Height)
                    ];

                case "DBSM":
                    return
                    [
                        new OpenBuildingAttribute("area"),
                        new OpenBuildingAttribute("epoch"),
                        new OpenBuildingAttribute("eub_data"),
                        new OpenBuildingAttribute("fid"),
                        new OpenBuildingAttribute("floor_area_m2"),
                        new OpenBuildingAttribute("height", Constants.OpenBuildingAttributeRole.Height),
                        new OpenBuildingAttribute("msb_data"),
                        new OpenBuildingAttribute("osm_data"),
                        new OpenBuildingAttribute("pv_data"),
                        new OpenBuildingAttribute("rooftop_pv_potential_MWh_per_y"),
                        new OpenBuildingAttribute("shapefactor"),
                        new OpenBuildingAttribute("source"),
                        new OpenBuildingAttribute("unique_id"),
                        new OpenBuildingAttribute("use", Constants.OpenBuildingAttributeRole.Function)
                    ];

                case "MICROSOFT":
                    return
                    [
                        new OpenBuildingAttribute("confidence"),
                        new OpenBuildingAttribute("height", Constants.OpenBuildingAttributeRole.Height)
                    ];

                case "GHS_OBAT":
                    return
                    [
                        new OpenBuildingAttribute("adm1"),
                        new OpenBuildingAttribute("area"),
                        new OpenBuildingAttribute("country"),
                        new OpenBuildingAttribute("epoch"),
                        new OpenBuildingAttribute("fid"),
                        new OpenBuildingAttribute("height", Constants.OpenBuildingAttributeRole.Height),
                        new OpenBuildingAttribute("id"),
                        new OpenBuildingAttribute("perimeter"),
                        new OpenBuildingAttribute("shapefactor"),
                        new OpenBuildingAttribute("use", Constants.OpenBuildingAttributeRole.Function)
                    ];

                default:
                    return null;
            }
        }
    }
}