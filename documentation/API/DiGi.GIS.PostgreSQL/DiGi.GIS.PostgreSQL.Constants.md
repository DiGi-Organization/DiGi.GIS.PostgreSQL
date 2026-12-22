#### [DiGi\.GIS\.PostgreSQL](DiGi.GIS.PostgreSQL.Overview.md 'DiGi\.GIS\.PostgreSQL\.Overview')

## DiGi\.GIS\.PostgreSQL\.Constants Namespace
### Classes

<a name='DiGi.GIS.PostgreSQL.Constants.FileName'></a>

## FileName Class

Provides constant values for PostgreSQL configuration file names\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.GIS.PostgreSQL.Constants.FileName.PostgreSQL_Main'></a>

## FileName\.PostgreSQL\_Main Field

The filename of the main PostgreSQL configuration file\.

```csharp
public const string PostgreSQL_Main = "GIS_PostgreSQL_Main.conf";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.FileName.PostgreSQL_Storage'></a>

## FileName\.PostgreSQL\_Storage Field

The filename of the PostgreSQL storage configuration file\.

```csharp
public const string PostgreSQL_Storage = "GIS_PostgreSQL_Storage.conf";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingAttributeRole'></a>

## OpenBuildingAttributeRole Class

Provides the closed vocabulary of the `AttributeRole` member of [OpenBuildingAttributeCompletenessResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingAttributeCompletenessResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingAttributeCompletenessResult') \(DiGi\.GIS\.PostgreSQL\#160\)\.

A role states which paper quantity an attribute key stands for: the four roles block 4 of paper 01 measures (section 5.3, PB3). An attribute key with no role answers null, never an empty string - the role is what lets a consumer pick the height and function rows of every dataset without knowing each dataset's key names.

```csharp
public static class OpenBuildingAttributeRole
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → OpenBuildingAttributeRole
### Fields

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingAttributeRole.Function'></a>

## OpenBuildingAttributeRole\.Function Field

The function or type attribute \(EUBUCCO `type` and `subtype`, Overture `class` and `subtype`, OSM `building`, DBSM and GHS\-OBAT `use`\)\.

```csharp
public const string Function = "function";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingAttributeRole.Height'></a>

## OpenBuildingAttributeRole\.Height Field

The building height attribute \(EUBUCCO and Overture `height`, OSM `height`, DBSM and GHS\-OBAT `height`, Microsoft `height`\)\.

```csharp
public const string Height = "height";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingAttributeRole.Levels'></a>

## OpenBuildingAttributeRole\.Levels Field

The floors or levels attribute \(EUBUCCO `floors`, Overture `num_floors`, OSM `building:levels`\)\.

```csharp
public const string Levels = "levels";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingAttributeRole.YearBuilt'></a>

## OpenBuildingAttributeRole\.YearBuilt Field

The construction year or age attribute \(EUBUCCO `construction_year`, OSM `building:start_date`\)\.

```csharp
public const string YearBuilt = "yearbuilt";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingMatchSizeClass'></a>

## OpenBuildingMatchSizeClass Class

The footprint size classes the open building matching reports omission and commission by \(DiGi\.GIS\.PostgreSQL\#127\)\.

Detection of buildings is reliable above 50 m² and not below it (ISPRS urban object detection benchmark, Rottensteiner et al., 2014), and BDOT10k holds many small farm and utility buildings, so a single minimum-area cut hides where the datasets disagree. The classes are reported rather than excluded: below 10 m², 10 to 50 m², and 50 m² and more.

```csharp
public static class OpenBuildingMatchSizeClass
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → OpenBuildingMatchSizeClass
### Fields

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingMatchSizeClass.Bounds'></a>

## OpenBuildingMatchSizeClass\.Bounds Field

The upper bounds in square metres of every size class but the last, ascending: a footprint belongs to the first class whose bound exceeds its area, and to the last class when none does\.

```csharp
public static readonly IReadOnlyList<double> Bounds;
```

#### Field Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingPlanningMeasure'></a>

## OpenBuildingPlanningMeasure Class

Constants of the planning measures of the open building datasets \(DiGi\.GIS\.PostgreSQL\#128; paper 01, result block 5\)\.

```csharp
public static class OpenBuildingPlanningMeasure
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → OpenBuildingPlanningMeasure
### Fields

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingPlanningMeasure.DatasetKey_BDOT10k'></a>

## OpenBuildingPlanningMeasure\.DatasetKey\_BDOT10k Field

The dataset key under which the measures of BDOT10k \(`building_2d`\) are computed and stored: the reference every open dataset is compared with\.

```csharp
public const string DatasetKey_BDOT10k = "bdot10k";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Properties

<a name='DiGi.GIS.PostgreSQL.Constants.OpenBuildingPlanningMeasure.NearestDistanceBounds'></a>

## OpenBuildingPlanningMeasure\.NearestDistanceBounds Property

The upper bounds, in metres, of the bins of the stored nearest\-building distance histogram\. Bin `i` counts the distances above bound `i - 1` and at most bound `i` \(the first bin holds the zeros, touching and overlapping footprints\); one further bin counts what lies above the last bound or has no neighbour within the search cap\. Stored per unit so distances can be pooled over units, which medians cannot\.

```csharp
public static System.Collections.Generic.IReadOnlyList<double> NearestDistanceBounds { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.GIS.PostgreSQL.Constants.PopulationDensity'></a>

## PopulationDensity Class

Provides the population\-per\-cell boundaries of the density classes of [PopulationDensityClass](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass 'DiGi\.GIS\.PostgreSQL\.Enums\.PopulationDensityClass') \(DiGi\.GIS\.PostgreSQL\#106\)\.

The census grid cell is 1 km², so a cell's population is its population density per square kilometre and the bands read directly against persons/km². The boundaries are upper bounds: a class holds every value up to and including its maximum, and the next class starts one person above it.

```csharp
public static class PopulationDensity
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → PopulationDensity
### Fields

<a name='DiGi.GIS.PostgreSQL.Constants.PopulationDensity.High_Maximum'></a>

## PopulationDensity\.High\_Maximum Field

The inclusive upper bound, in persons per km², of the [High](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass.High 'DiGi\.GIS\.PostgreSQL\.Enums\.PopulationDensityClass\.High') class \(5000\)\.

```csharp
public const int High_Maximum = 5000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Constants.PopulationDensity.Low_Maximum'></a>

## PopulationDensity\.Low\_Maximum Field

The inclusive upper bound, in persons per km², of the [Low](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass.Low 'DiGi\.GIS\.PostgreSQL\.Enums\.PopulationDensityClass\.Low') class \(200\)\.

```csharp
public const int Low_Maximum = 200;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Constants.PopulationDensity.Medium_Maximum'></a>

## PopulationDensity\.Medium\_Maximum Field

The inclusive upper bound, in persons per km², of the [Medium](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass.Medium 'DiGi\.GIS\.PostgreSQL\.Enums\.PopulationDensityClass\.Medium') class \(1000\)\.

```csharp
public const int Medium_Maximum = 1000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Constants.PopulationDensity.VeryLow_Maximum'></a>

## PopulationDensity\.VeryLow\_Maximum Field

The inclusive upper bound, in persons per km², of the [VeryLow](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass.VeryLow 'DiGi\.GIS\.PostgreSQL\.Enums\.PopulationDensityClass\.VeryLow') class \(50\)\.

```csharp
public const int VeryLow_Maximum = 50;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Constants.PrimarySource'></a>

## PrimarySource Class

Provides the closed vocabulary of the `primary_source` column of the open building footprint tables \(DiGi\.GIS\.PostgreSQL\#125\)\.

Every stored row carries exactly one of these values, normalised from the row's per-object provenance by [PrimarySource\(JsonObject\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.PrimarySource(System.Text.Json.Nodes.JsonObject) 'DiGi\.GIS\.PostgreSQL\.Query\.PrimarySource\(System\.Text\.Json\.Nodes\.JsonObject\)'). The vocabulary feeds figure R1 (the provenance diagram), so the values are part of the published output and must not drift.

```csharp
public static class PrimarySource
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → PrimarySource
### Fields

<a name='DiGi.GIS.PostgreSQL.Constants.PrimarySource.Esri'></a>

## PrimarySource\.Esri Field

The geometry originates in Esri \(an Esri entry of the Overture `sources` array\)\.

```csharp
public const string Esri = "esri";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.PrimarySource.Microsoft'></a>

## PrimarySource\.Microsoft Field

The geometry originates in Microsoft \(the Microsoft reader's quadkey, or a Microsoft entry of the Overture `sources` array\)\.

```csharp
public const string Microsoft = "microsoft";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.PrimarySource.Osm'></a>

## PrimarySource\.Osm Field

The geometry originates in OpenStreetMap \(the OSM reader itself, an OSM\-sourced EUBUCCO or DBSM row, or an OSM entry of the Overture `sources` array\)\.

```csharp
public const string Osm = "osm";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.PrimarySource.Other'></a>

## PrimarySource\.Other Field

The origin does not fall into any of the named categories \(GHS\-OBAT model output, an ESA\-only DBSM row, an unrecognised source entry\), or the row carries no provenance at all\.

```csharp
public const string Other = "other";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.PrimarySource.Register'></a>

## PrimarySource\.Register Field

The geometry originates in an official register or government dataset \(EUBUCCO `gov-*` sources\)\.

```csharp
public const string Register = "register";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName'></a>

## TableName Class

Provides constant values for database table names used in the PostgreSQL GIS system\.

```csharp
public static class TableName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TableName
### Fields

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.AddressPoint'></a>

## TableName\.AddressPoint Field

The name of the address point table\. One row is one PRG address point, keyed by its PRG local identifier and filed under the county part it lies in, together with the `building_2d` reference it was matched to\.

```csharp
public const string AddressPoint = "address_point";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.AdministrativeAreal2D'></a>

## TableName\.AdministrativeAreal2D Field

The name of the administrative areal 2D table\.

```csharp
public const string AdministrativeAreal2D = "administrative_areal_2d";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.Building'></a>

## TableName\.Building Field

The name of the building table\.

```csharp
public const string Building = "building";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.Building2D'></a>

## TableName\.Building2D Field

The name of the building 2D table\.

```csharp
public const string Building2D = "building_2d";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.BuildingData'></a>

## TableName\.BuildingData Field

The name of the building data table\.

```csharp
public const string BuildingData = "building_data";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.BuildingDataset'></a>

## TableName\.BuildingDataset Field

The name of the open building dataset release register: one row per release of one open building dataset, carrying its version, download date, licence and SHA\-256 \(DiGi\.GIS\.PostgreSQL\#125\)\. On the Main database, beside [Building2D](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Building2D 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Building2D')\.

```csharp
public const string BuildingDataset = "building_dataset";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.BuildingDatasetMatch'></a>

## TableName\.BuildingDatasetMatch Field

The name of the link table between the open building footprints and BDOT10k [Building2D](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Building2D 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Building2D'): one row per matched pair, omission, commission or excluded footprint of one dataset, partitioned by the county part that owns the row \(DiGi\.GIS\.PostgreSQL\#127\)\. On the Storage database, beside the footprint tables it is derived from\.

```csharp
public const string BuildingDatasetMatch = "building_dataset_match";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.BuildingDatasetPlanningMeasure'></a>

## TableName\.BuildingDatasetPlanningMeasure Field

The name of the planning measure table of the open building datasets: built\-up area, nearest\-building distance and roof area of BDOT10k and of each dataset per county part, municipality and grid cell \(DiGi\.GIS\.PostgreSQL\#128\)\. Partitioned by county\_id like the footprint tables, on the Storage database\.

```csharp
public const string BuildingDatasetPlanningMeasure = "building_dataset_planning_measure";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.BuildingHeatDemand'></a>

## TableName\.BuildingHeatDemand Field

The name of the building heat demand table on the Storage database\. One row is the stored monthly heat demand of one building model for one method version, partitioned by county part\. Written by `DiGi.GIS.PostgreSQL.Energy` \(DiGi\.GIS\.PostgreSQL\#143\); summarised here without the energy engine \(DiGi\.GIS\.PostgreSQL\#146\)\.

```csharp
public const string BuildingHeatDemand = "building_heat_demand";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.BuildingModel'></a>

## TableName\.BuildingModel Field

The name of the building model table\.

```csharp
public const string BuildingModel = "building_model";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.BuildingShapeLabel'></a>

## TableName\.BuildingShapeLabel Field

The name of the building shape label table: one manual label per sample item and interpreter, unique on \(`sample_key`, `county_id`, `reference`, `interpreter`\) \(DiGi\.GIS\.PostgreSQL\#135\)\. On the Main database\.

```csharp
public const string BuildingShapeLabel = "building_shape_label";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.BuildingShapeSample'></a>

## TableName\.BuildingShapeSample Field

The name of the building shape labelling sample table: one row per footprint of a fixed, ordered sample, unique on \(`sample_key`, `county_id`, `reference`\) and on \(`sample_key`, `ordinal`\), carrying the solver shape at sampling time \(DiGi\.GIS\.PostgreSQL\#135\)\. On the Main database\.

```csharp
public const string BuildingShapeSample = "building_shape_sample";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.BuildingSolarRadiation'></a>

## TableName\.BuildingSolarRadiation Field

The name of the building solar radiation table\. One row is the stored solar radiation of one building model for one neighbour radius and solver version, partitioned by county part\.

```csharp
public const string BuildingSolarRadiation = "building_solar_radiation";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.DBSM_Building2D'></a>

## TableName\.DBSM\_Building2D Field

The name of the DBSM footprint table: one row per footprint of one DBSM release, partitioned by county part \(DiGi\.GIS\.PostgreSQL\#125\)\. On the Main database, beside [Building2D](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Building2D 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Building2D')\.

```csharp
public const string DBSM_Building2D = "dbsm_building_2d";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.EPWFile'></a>

## TableName\.EPWFile Field

The name of the EPW file table\.

```csharp
public const string EPWFile = "epw_file";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.EUBUCCO_Building2D'></a>

## TableName\.EUBUCCO\_Building2D Field

The name of the EUBUCCO footprint table: one row per footprint of one EUBUCCO release, partitioned by county part \(DiGi\.GIS\.PostgreSQL\#125\)\. On the Main database, beside [Building2D](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Building2D 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Building2D')\.

```csharp
public const string EUBUCCO_Building2D = "eubucco_building_2d";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.GHS_OBAT_Building'></a>

## TableName\.GHS\_OBAT\_Building Field

The name of the GHS\-OBAT centroid table: one row per centroid of one GHS\-OBAT release, keyed by the Overture identifier it links through and not partitioned \(DiGi\.GIS\.PostgreSQL\#125\)\. On the Main database, beside [Building2D](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Building2D 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Building2D')\.

```csharp
public const string GHS_OBAT_Building = "ghs_obat_building";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.Microsoft_Building2D'></a>

## TableName\.Microsoft\_Building2D Field

The name of the Microsoft footprint table: one row per footprint of one Microsoft release, partitioned by county part \(DiGi\.GIS\.PostgreSQL\#125\)\. On the Main database, beside [Building2D](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Building2D 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Building2D')\.

```csharp
public const string Microsoft_Building2D = "microsoft_building_2d";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OccupancyData_AdministrativeAreal2D'></a>

## TableName\.OccupancyData\_AdministrativeAreal2D Field

The name of the occupancy data administrative areal 2D table\.

```csharp
public const string OccupancyData_AdministrativeAreal2D = "occupancy_data_administrative_areal_2d";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OccupancyData_Building2D'></a>

## TableName\.OccupancyData\_Building2D Field

The name of the occupancy data building 2D table\.

```csharp
public const string OccupancyData_Building2D = "occupancy_data_building_2d";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OrtoArea'></a>

## TableName\.OrtoArea Field

The name of the full\-interpretation test area table: one row per test area, carrying its bounding box envelope, sampling grid parameters and the sampled cells inside `object` \(DiGi\.GIS\.PostgreSQL\#129\)\. On the Main database\.

```csharp
public const string OrtoArea = "orto_area";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OrtoAreaImage'></a>

## TableName\.OrtoAreaImage Field

The name of the test area image table: one materialised area tile per test area and imagery epoch, negative rows of missing or failed imagery included \(DiGi\.GIS\.PostgreSQL\#129\)\. On the Storage database beside [OrtoDatas](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoDatas')\.

```csharp
public const string OrtoAreaImage = "orto_area_image";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OrtoAreaLabel'></a>

## TableName\.OrtoAreaLabel Field

The name of the test area label table: one row per \(area, object identity, epoch, interpreter\), where the object identity is exactly one of the footprint pair or the drawn\-object identifier, unique under a `NULLS NOT DISTINCT` index \(DiGi\.GIS\.PostgreSQL\#129\)\. On the Main database\.

```csharp
public const string OrtoAreaLabel = "orto_area_label";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OrtoAreaObject'></a>

## TableName\.OrtoAreaObject Field

The name of the test area object table: one row per polygon drawn in a test area, keyed by its server\-assigned identifier and filed under `area_key` \(DiGi\.GIS\.PostgreSQL\#129\)\. On the Main database\.

```csharp
public const string OrtoAreaObject = "orto_area_object";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDataAcquisition'></a>

## TableName\.OrtoDataAcquisition Field

The name of the orthophoto acquisition table: one row per stored image of [OrtoDatas](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoDatas'), keyed by county part, building reference and requested year, holding the date, sheet and content hash read from [OrtoSheet](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoSheet 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoSheet') \(DiGi\.GIS\.PostgreSQL\#123\)\. On the Storage database, partitioned by county part like [OrtoDatas](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoDatas')\.

```csharp
public const string OrtoDataAcquisition = "orto_data_acquisition";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDatas'></a>

## TableName\.OrtoDatas Field

The name of the ortho\-datas table\.

```csharp
public const string OrtoDatas = "orto_datas";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDatas_Building2DReference_Update'></a>

## TableName\.OrtoDatas\_Building2DReference\_Update Field

The name of the ortho\-datas building 2D reference update table\.

```csharp
public const string OrtoDatas_Building2DReference_Update = "orto_datas_building_2d_reference_update";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OrtoSheet'></a>

## TableName\.OrtoSheet Field

The name of the orthophoto sheet index table: one row per sheet image of the GUGiK index, on the Storage database beside [OrtoDatas](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoDatas')\.

```csharp
public const string OrtoSheet = "orto_sheet";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.OSM_Building2D'></a>

## TableName\.OSM\_Building2D Field

The name of the OpenStreetMap footprint table: one row per footprint of one Geofabrik extract release, partitioned by county part \(DiGi\.GIS\.PostgreSQL\#125\)\. On the Main database, beside [Building2D](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Building2D 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Building2D')\.

```csharp
public const string OSM_Building2D = "osm_building_2d";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.Overture_Building2D'></a>

## TableName\.Overture\_Building2D Field

The name of the Overture footprint table: one row per footprint of one Overture release, partitioned by county part \(DiGi\.GIS\.PostgreSQL\#125\)\. On the Main database, beside [Building2D](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Building2D 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Building2D')\.

```csharp
public const string Overture_Building2D = "overture_building_2d";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.PopulationGrid'></a>

## TableName\.PopulationGrid Field

The name of the GUS census population grid table: one row per cell of the 1 km population grid of one census year, carrying the cell identifier, the census year, the population \(null where statistical secrecy hides it\) and the cell outline in EPSG:2180 \(DiGi\.GIS\.PostgreSQL\#106\)\. Not partitioned \- the grid is national and a county comparison reads it by bounding box\. On the Main database, beside [Building2D](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Building2D 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Building2D')\.

```csharp
public const string PopulationGrid = "population_grid_1km";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.StatisticalDataCollection'></a>

## TableName\.StatisticalDataCollection Field

The name of the statistical data collection table\.

```csharp
public const string StatisticalDataCollection = "statistical_data_collection";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.TerrainPoint'></a>

## TableName\.TerrainPoint Field

The name of the terrain point table\. One row is a single terrain elevation point\.

```csharp
public const string TerrainPoint = "terrain_point";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.TypologyModel'></a>

## TableName\.TypologyModel Field

The name of the typology model table\.

```csharp
public const string TypologyModel = "typology_model";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.Unit'></a>

## TableName\.Unit Field

The name of the territorial unit table\.

```csharp
public const string Unit = "unit";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Constants.TableName.YearBuiltData'></a>

## TableName\.YearBuiltData Field

The name of the year built data table\.

```csharp
public const string YearBuiltData = "year_built_data";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')