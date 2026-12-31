#### [DiGi\.GIS\.PostgreSQL\.Solar\.Compute](DiGi.GIS.PostgreSQL.Solar.Compute.Overview.md 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Overview')

## DiGi\.GIS\.PostgreSQL\.Solar\.Classes Namespace
### Classes

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob'></a>

## BuildingSolarRadiationSolveJob Class

Holds one building and radius of a batch solar radiation solve: the receiving building, its receiver normals, the neighbour radius and the weather it is solved with \(DiGi\.GIS\.PostgreSQL\#139\)\.

The building model is shared by the jobs of its other radii and may be read by several solves at once; a solve only reads it.

```csharp
public class BuildingSolarRadiationSolveJob
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → BuildingSolarRadiationSolveJob
### Constructors

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.BuildingSolarRadiationSolveJob(DiGi.Analytical.Building.Classes.BuildingModel,string,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double,int,int,DiGi.EPW.Classes.EPWFile)'></a>

## BuildingSolarRadiationSolveJob\(BuildingModel, string, Dictionary\<string,Vector3D\>, double, int, int, EPWFile\) Constructor

Initializes a new instance of the [BuildingSolarRadiationSolveJob](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveJob') class\.

```csharp
public BuildingSolarRadiationSolveJob(DiGi.Analytical.Building.Classes.BuildingModel buildingModel, string reference, System.Collections.Generic.Dictionary<string,DiGi.Geometry.Spatial.Classes.Vector3D> normals, double radius, int countyId, int ePWFileId, DiGi.EPW.Classes.EPWFile ePWFile);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.BuildingSolarRadiationSolveJob(DiGi.Analytical.Building.Classes.BuildingModel,string,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double,int,int,DiGi.EPW.Classes.EPWFile).buildingModel'></a>

`buildingModel` [DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')

The receiving building model, stamped with its building information\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.BuildingSolarRadiationSolveJob(DiGi.Analytical.Building.Classes.BuildingModel,string,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double,int,int,DiGi.EPW.Classes.EPWFile).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference of the building\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.BuildingSolarRadiationSolveJob(DiGi.Analytical.Building.Classes.BuildingModel,string,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double,int,int,DiGi.EPW.Classes.EPWFile).normals'></a>

`normals` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

The outward normal of each receiving surface, by the surface's reference\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.BuildingSolarRadiationSolveJob(DiGi.Analytical.Building.Classes.BuildingModel,string,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double,int,int,DiGi.EPW.Classes.EPWFile).radius'></a>

`radius` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The neighbour radius, in m, exactly as it is stored; 0 is the building alone\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.BuildingSolarRadiationSolveJob(DiGi.Analytical.Building.Classes.BuildingModel,string,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double,int,int,DiGi.EPW.Classes.EPWFile).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The county part the result is filed under\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.BuildingSolarRadiationSolveJob(DiGi.Analytical.Building.Classes.BuildingModel,string,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double,int,int,DiGi.EPW.Classes.EPWFile).ePWFileId'></a>

`ePWFileId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the weather file\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.BuildingSolarRadiationSolveJob(DiGi.Analytical.Building.Classes.BuildingModel,string,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double,int,int,DiGi.EPW.Classes.EPWFile).ePWFile'></a>

`ePWFile` [DiGi\.EPW\.Classes\.EPWFile](https://learn.microsoft.com/en-us/dotnet/api/digi.epw.classes.epwfile 'DiGi\.EPW\.Classes\.EPWFile')

The weather file\.
### Properties

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.BuildingModel'></a>

## BuildingSolarRadiationSolveJob\.BuildingModel Property

Gets the receiving building model\.

```csharp
public DiGi.Analytical.Building.Classes.BuildingModel BuildingModel { get; }
```

#### Property Value
[DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.CountyId'></a>

## BuildingSolarRadiationSolveJob\.CountyId Property

Gets the county part the result is filed under\.

```csharp
public int CountyId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.EPWFile'></a>

## BuildingSolarRadiationSolveJob\.EPWFile Property

Gets the weather file\.

```csharp
public DiGi.EPW.Classes.EPWFile EPWFile { get; }
```

#### Property Value
[DiGi\.EPW\.Classes\.EPWFile](https://learn.microsoft.com/en-us/dotnet/api/digi.epw.classes.epwfile 'DiGi\.EPW\.Classes\.EPWFile')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.EPWFileId'></a>

## BuildingSolarRadiationSolveJob\.EPWFileId Property

Gets the id of the weather file\.

```csharp
public int EPWFileId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.Normals'></a>

## BuildingSolarRadiationSolveJob\.Normals Property

Gets the outward normal of each receiving surface, by the surface's reference\.

```csharp
public System.Collections.Generic.Dictionary<string,DiGi.Geometry.Spatial.Classes.Vector3D> Normals { get; }
```

#### Property Value
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.Radius'></a>

## BuildingSolarRadiationSolveJob\.Radius Property

Gets the neighbour radius, in m, exactly as it is stored\.

```csharp
public double Radius { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob.Reference'></a>

## BuildingSolarRadiationSolveJob\.Reference Property

Gets the reference of the building\.

```csharp
public string Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions'></a>

## BuildingSolarRadiationSolveOptions Class

Provides the values one solar radiation solve of a [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile') runs with, whoever calls it \(DiGi\.GIS\.PostgreSQL\#185\)\.

The caller validates them; the solve does not check ranges. The defaults are those of `PostgreSQLBuildingSolarRadiationSolveOptions`.

```csharp
public class BuildingSolarRadiationSolveOptions : DiGi.Core.Classes.SerializableOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → BuildingSolarRadiationSolveOptions
### Constructors

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.BuildingSolarRadiationSolveOptions()'></a>

## BuildingSolarRadiationSolveOptions\(\) Constructor

Initializes a new instance of the [BuildingSolarRadiationSolveOptions](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions') class\.

```csharp
public BuildingSolarRadiationSolveOptions();
```

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.BuildingSolarRadiationSolveOptions(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions)'></a>

## BuildingSolarRadiationSolveOptions\(BuildingSolarRadiationSolveOptions\) Constructor

Initializes a new instance of the [BuildingSolarRadiationSolveOptions](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions') class by copying an existing one\.

```csharp
public BuildingSolarRadiationSolveOptions(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions? buildingSolarRadiationSolveOptions);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.BuildingSolarRadiationSolveOptions(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions).buildingSolarRadiationSolveOptions'></a>

`buildingSolarRadiationSolveOptions` [BuildingSolarRadiationSolveOptions](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions')

The [BuildingSolarRadiationSolveOptions](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions') to copy from\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.BuildingSolarRadiationSolveOptions(System.Text.Json.Nodes.JsonObject)'></a>

## BuildingSolarRadiationSolveOptions\(JsonObject\) Constructor

Initializes a new instance of the [BuildingSolarRadiationSolveOptions](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions') class from a [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public BuildingSolarRadiationSolveOptions(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.BuildingSolarRadiationSolveOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the serialized data\.
### Properties

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.BuildingBatchSize'></a>

## BuildingSolarRadiationSolveOptions\.BuildingBatchSize Property

Gets or sets the number of buildings solved together, after which the progress is reported\. Values below 1 are treated as 1\.

```csharp
public int BuildingBatchSize { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.BuildingCountMax'></a>

## BuildingSolarRadiationSolveOptions\.BuildingCountMax Property

Gets or sets the largest number of buildings with a pending radius that are solved, taken in tile order; null solves all of them and values below 1 are treated as 1\.

```csharp
public System.Nullable<int> BuildingCountMax { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.CasterTriangleCountMax'></a>

## BuildingSolarRadiationSolveOptions\.CasterTriangleCountMax Property

Gets or sets the largest number of shading\-only triangles one solve is run against; above it the building is skipped for that radius and counted\.

```csharp
public int CasterTriangleCountMax { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.MaxDegreeOfParallelism'></a>

## BuildingSolarRadiationSolveOptions\.MaxDegreeOfParallelism Property

Gets or sets the largest number of work items run at once; 0 or less uses half the logical processors\. The results do not depend on it\.

```csharp
public int MaxDegreeOfParallelism { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.Radii'></a>

## BuildingSolarRadiationSolveOptions\.Radii Property

Gets or sets the neighbour radii, in m, every building is solved for; each is rounded to 0\.1 m and a negative or non\-finite one is ignored\. Null or empty solves nothing\.

```csharp
public System.Collections.Generic.List<double>? Radii { get; set; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.ReceiverCountMax'></a>

## BuildingSolarRadiationSolveOptions\.ReceiverCountMax Property

Gets or sets the largest number of receiving surfaces of a building that is solved; above it the building is skipped and counted\.

```csharp
public int ReceiverCountMax { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome'></a>

## BuildingSolarRadiationSolveOutcome Class

Holds how one [BuildingSolarRadiationSolveJob](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveJob 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOutcome\.BuildingSolarRadiationSolveJob') ended: its result, or why it has none \(DiGi\.GIS\.PostgreSQL\#139\)\.

```csharp
public class BuildingSolarRadiationSolveOutcome
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → BuildingSolarRadiationSolveOutcome
### Constructors

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcome(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,DiGi.GIS.Classes.BuildingSolarRadiationResult,string,System.Exception,long,int)'></a>

## BuildingSolarRadiationSolveOutcome\(BuildingSolarRadiationSolveJob, BuildingSolarRadiationSolveOutcomeType, BuildingSolarRadiationResult, string, Exception, long, int\) Constructor

Initializes a new instance of the [BuildingSolarRadiationSolveOutcome](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOutcome') class\.

```csharp
public BuildingSolarRadiationSolveOutcome(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob buildingSolarRadiationSolveJob, DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType buildingSolarRadiationSolveOutcomeType, DiGi.GIS.Classes.BuildingSolarRadiationResult? buildingSolarRadiationResult, string? reason, System.Exception? exception, long milliseconds, int casterTriangleCount);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcome(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,DiGi.GIS.Classes.BuildingSolarRadiationResult,string,System.Exception,long,int).buildingSolarRadiationSolveJob'></a>

`buildingSolarRadiationSolveJob` [BuildingSolarRadiationSolveJob](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveJob')

The job the outcome belongs to\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcome(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,DiGi.GIS.Classes.BuildingSolarRadiationResult,string,System.Exception,long,int).buildingSolarRadiationSolveOutcomeType'></a>

`buildingSolarRadiationSolveOutcomeType` [BuildingSolarRadiationSolveOutcomeType](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationSolveOutcomeType')

How the job ended\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcome(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,DiGi.GIS.Classes.BuildingSolarRadiationResult,string,System.Exception,long,int).buildingSolarRadiationResult'></a>

`buildingSolarRadiationResult` [DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')

The result to store; set only for [Solved](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType.Solved 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationSolveOutcomeType\.Solved')\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcome(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,DiGi.GIS.Classes.BuildingSolarRadiationResult,string,System.Exception,long,int).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the job has no result; null for a solved job\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcome(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,DiGi.GIS.Classes.BuildingSolarRadiationResult,string,System.Exception,long,int).exception'></a>

`exception` [System\.Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception 'System\.Exception')

The exception a failed solve threw, or null\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcome(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,DiGi.GIS.Classes.BuildingSolarRadiationResult,string,System.Exception,long,int).milliseconds'></a>

`milliseconds` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The time spent building the shading model and solving, in ms, up to the failure for a failed job; 0 for a job over the ceiling or not solvable\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcome(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,DiGi.GIS.Classes.BuildingSolarRadiationResult,string,System.Exception,long,int).casterTriangleCount'></a>

`casterTriangleCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of caster triangles of the job's shading model; 0 when no shading model was built\.
### Properties

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationResult'></a>

## BuildingSolarRadiationSolveOutcome\.BuildingSolarRadiationResult Property

Gets the result to store; set only for [Solved](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType.Solved 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationSolveOutcomeType\.Solved')\.

```csharp
public DiGi.GIS.Classes.BuildingSolarRadiationResult? BuildingSolarRadiationResult { get; }
```

#### Property Value
[DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveJob'></a>

## BuildingSolarRadiationSolveOutcome\.BuildingSolarRadiationSolveJob Property

Gets the job the outcome belongs to\.

```csharp
public DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob BuildingSolarRadiationSolveJob { get; }
```

#### Property Value
[BuildingSolarRadiationSolveJob](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveJob 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveJob')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcomeType'></a>

## BuildingSolarRadiationSolveOutcome\.BuildingSolarRadiationSolveOutcomeType Property

Gets how the job ended\.

```csharp
public DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType BuildingSolarRadiationSolveOutcomeType { get; }
```

#### Property Value
[BuildingSolarRadiationSolveOutcomeType](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationSolveOutcomeType')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.CasterTriangleCount'></a>

## BuildingSolarRadiationSolveOutcome\.CasterTriangleCount Property

Gets the number of caster triangles of the job's shading model \- the geometry the solve cost and memory grow with \(DiGi\.GIS\.PostgreSQL\#167\); 0 when no shading model was built\.

```csharp
public int CasterTriangleCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.Exception'></a>

## BuildingSolarRadiationSolveOutcome\.Exception Property

Gets the exception a failed solve threw, or null\.

```csharp
public System.Exception? Exception { get; }
```

#### Property Value
[System\.Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception 'System\.Exception')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.Milliseconds'></a>

## BuildingSolarRadiationSolveOutcome\.Milliseconds Property

Gets the time spent building the shading model and solving, in ms, up to the failure for a failed job; 0 for a job over the ceiling or not solvable\.

```csharp
public long Milliseconds { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.Reason'></a>

## BuildingSolarRadiationSolveOutcome\.Reason Property

Gets why the job has no result; null for a solved job\.

```csharp
public string? Reason { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile'></a>

## BuildingSolarRadiationTile Class

Represents the input of one solar radiation solve: the receiving buildings of a county part and every building model that can cast shade on them \(DiGi\.GIS\.PostgreSQL\#185\)\.

The context must hold every model any receiver can see at the largest radius solved, the receivers included, as `gis/buildingmodel/itemsbycircle` returns them: a neighbour is chosen only from the context, and a receiver is left out of its own surroundings by its `Guid`.

```csharp
public class BuildingSolarRadiationTile : DiGi.Core.Classes.SerializableObject, DiGi.GIS.PostgreSQL.Solar.Interfaces.IGISPostgreSQLSolarSerializableObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → BuildingSolarRadiationTile

Implements [IGISPostgreSQLSolarSerializableObject](DiGi.GIS.PostgreSQL.Solar.Interfaces.md#DiGi.GIS.PostgreSQL.Solar.Interfaces.IGISPostgreSQLSolarSerializableObject 'DiGi\.GIS\.PostgreSQL\.Solar\.Interfaces\.IGISPostgreSQLSolarSerializableObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.BuildingSolarRadiationTile(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile)'></a>

## BuildingSolarRadiationTile\(BuildingSolarRadiationTile\) Constructor

Initializes a new instance of the [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile') class by copying an existing one\.

```csharp
public BuildingSolarRadiationTile(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile? buildingSolarRadiationTile);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.BuildingSolarRadiationTile(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile).buildingSolarRadiationTile'></a>

`buildingSolarRadiationTile` [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile')

The [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile') to copy from\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.BuildingSolarRadiationTile(int,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding_,System.Collections.Generic.IEnumerable_DiGi.Analytical.Building.Classes.BuildingModel_)'></a>

## BuildingSolarRadiationTile\(int, IEnumerable\<BuildingSolarRadiationTileBuilding\>, IEnumerable\<BuildingModel\>\) Constructor

Initializes a new instance of the [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile') class\.

```csharp
public BuildingSolarRadiationTile(int countyId, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding?>? buildings, System.Collections.Generic.IEnumerable<DiGi.Analytical.Building.Classes.BuildingModel?>? buildingModels_Context);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.BuildingSolarRadiationTile(int,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding_,System.Collections.Generic.IEnumerable_DiGi.Analytical.Building.Classes.BuildingModel_).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the county part every receiver is filed under, which its results are stored with \- the part, never the county code\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.BuildingSolarRadiationTile(int,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding_,System.Collections.Generic.IEnumerable_DiGi.Analytical.Building.Classes.BuildingModel_).buildings'></a>

`buildings` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[BuildingSolarRadiationTileBuilding](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileBuilding')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The receiving buildings, in the order they are solved\. Each is cloned and null items are skipped\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.BuildingSolarRadiationTile(int,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding_,System.Collections.Generic.IEnumerable_DiGi.Analytical.Building.Classes.BuildingModel_).buildingModels_Context'></a>

`buildingModels_Context` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The building models that can cast shade, the receivers included\. Each is cloned and null items are skipped\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.BuildingSolarRadiationTile(System.Text.Json.Nodes.JsonObject)'></a>

## BuildingSolarRadiationTile\(JsonObject\) Constructor

Initializes a new instance of the [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile') class from a [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public BuildingSolarRadiationTile(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.BuildingSolarRadiationTile(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the serialized data\.
### Properties

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.BuildingModels_Context'></a>

## BuildingSolarRadiationTile\.BuildingModels\_Context Property

Gets clones of the building models that can cast shade, or null\.

```csharp
public System.Collections.Generic.List<DiGi.Analytical.Building.Classes.BuildingModel>? BuildingModels_Context { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.Buildings'></a>

## BuildingSolarRadiationTile\.Buildings Property

Gets clones of the receiving buildings, in solve order, or null\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding>? Buildings { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[BuildingSolarRadiationTileBuilding](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileBuilding')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.CountyId'></a>

## BuildingSolarRadiationTile\.CountyId Property

Gets the id of the county part every receiver is filed under\.

```csharp
public int CountyId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.GetBuildingModels_Context(bool)'></a>

## BuildingSolarRadiationTile\.GetBuildingModels\_Context\(bool\) Method

Gets the building models that can cast shade, as clones or as the stored instances\.

```csharp
public System.Collections.Generic.List<DiGi.Analytical.Building.Classes.BuildingModel>? GetBuildingModels_Context(bool clone);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.GetBuildingModels_Context(bool).clone'></a>

`clone` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True returns clones\. False returns the stored instances in a new list; the caller must not change them\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The building models, or null\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.GetBuildings(bool)'></a>

## BuildingSolarRadiationTile\.GetBuildings\(bool\) Method

Gets the receiving buildings, as clones or as the stored instances\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding>? GetBuildings(bool clone);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile.GetBuildings(bool).clone'></a>

`clone` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True returns clones\. False returns the stored instances in a new list; the caller must not change them\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[BuildingSolarRadiationTileBuilding](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileBuilding')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The receiving buildings, or null\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding'></a>

## BuildingSolarRadiationTileBuilding Class

Represents one receiving building of a [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile'): its model, the weather station it is solved with and the radii it needs no solve for \(DiGi\.GIS\.PostgreSQL\#185\)\.

```csharp
public class BuildingSolarRadiationTileBuilding : DiGi.Core.Classes.SerializableObject, DiGi.GIS.PostgreSQL.Solar.Interfaces.IGISPostgreSQLSolarSerializableObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → BuildingSolarRadiationTileBuilding

Implements [IGISPostgreSQLSolarSerializableObject](DiGi.GIS.PostgreSQL.Solar.Interfaces.md#DiGi.GIS.PostgreSQL.Solar.Interfaces.IGISPostgreSQLSolarSerializableObject 'DiGi\.GIS\.PostgreSQL\.Solar\.Interfaces\.IGISPostgreSQLSolarSerializableObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding)'></a>

## BuildingSolarRadiationTileBuilding\(BuildingSolarRadiationTileBuilding\) Constructor

Initializes a new instance of the [BuildingSolarRadiationTileBuilding](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileBuilding') class by copying an existing one\.

```csharp
public BuildingSolarRadiationTileBuilding(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding? buildingSolarRadiationTileBuilding);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding).buildingSolarRadiationTileBuilding'></a>

`buildingSolarRadiationTileBuilding` [BuildingSolarRadiationTileBuilding](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileBuilding')

The [BuildingSolarRadiationTileBuilding](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileBuilding') to copy from\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(string,DiGi.Analytical.Building.Classes.BuildingModel,System.Nullable_int_,System.Collections.Generic.IEnumerable_double_,System.Collections.Generic.IReadOnlyDictionary_string,string_)'></a>

## BuildingSolarRadiationTileBuilding\(string, BuildingModel, Nullable\<int\>, IEnumerable\<double\>, IReadOnlyDictionary\<string,string\>\) Constructor

Initializes a new instance of the [BuildingSolarRadiationTileBuilding](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileBuilding') class\.

```csharp
public BuildingSolarRadiationTileBuilding(string? reference, DiGi.Analytical.Building.Classes.BuildingModel? buildingModel, System.Nullable<int> ePWFileId, System.Collections.Generic.IEnumerable<double>? solvedRadii, System.Collections.Generic.IReadOnlyDictionary<string,string>? inputHashes=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(string,DiGi.Analytical.Building.Classes.BuildingModel,System.Nullable_int_,System.Collections.Generic.IEnumerable_double_,System.Collections.Generic.IReadOnlyDictionary_string,string_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The `building_2d` reference of the building\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(string,DiGi.Analytical.Building.Classes.BuildingModel,System.Nullable_int_,System.Collections.Generic.IEnumerable_double_,System.Collections.Generic.IReadOnlyDictionary_string,string_).buildingModel'></a>

`buildingModel` [DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')

The building model, stamped with its reference; null when the building has no stored model, which the solve counts as not solvable\. It is cloned\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(string,DiGi.Analytical.Building.Classes.BuildingModel,System.Nullable_int_,System.Collections.Generic.IEnumerable_double_,System.Collections.Generic.IReadOnlyDictionary_string,string_).ePWFileId'></a>

`ePWFileId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id of the weather station the building is solved with, the `epw_file` row id a result is stored with; null when the building has none\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(string,DiGi.Analytical.Building.Classes.BuildingModel,System.Nullable_int_,System.Collections.Generic.IEnumerable_double_,System.Collections.Generic.IReadOnlyDictionary_string,string_).solvedRadii'></a>

`solvedRadii` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The neighbour radii, in m, already stored for the building, which are skipped; null or empty when every radius is to be solved\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(string,DiGi.Analytical.Building.Classes.BuildingModel,System.Nullable_int_,System.Collections.Generic.IEnumerable_double_,System.Collections.Generic.IReadOnlyDictionary_string,string_).inputHashes'></a>

`inputHashes` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The hash of everything the building is solved from \(`Query.BuildingInputHash`\) for each radius to be solved, by `Query.SolarRadiusText`, or null when it is not known\. The solve does not use it: whoever stores the results takes it from its own copy of the tile \(DiGi\.Node\#15\)\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(System.Text.Json.Nodes.JsonObject)'></a>

## BuildingSolarRadiationTileBuilding\(JsonObject\) Constructor

Initializes a new instance of the [BuildingSolarRadiationTileBuilding](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileBuilding') class from a [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public BuildingSolarRadiationTileBuilding(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingSolarRadiationTileBuilding(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the serialized data\.
### Properties

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.BuildingModel'></a>

## BuildingSolarRadiationTileBuilding\.BuildingModel Property

Gets a clone of the building model, or null when the building has no stored model\.

```csharp
public DiGi.Analytical.Building.Classes.BuildingModel? BuildingModel { get; }
```

#### Property Value
[DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.EPWFileId'></a>

## BuildingSolarRadiationTileBuilding\.EPWFileId Property

Gets the id of the weather station the building is solved with, or null\.

```csharp
public System.Nullable<int> EPWFileId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.InputHashes'></a>

## BuildingSolarRadiationTileBuilding\.InputHashes Property

Gets a copy of the input hashes of the building by the text of their radius \(`Query.SolarRadiusText`\), or null when they are not known\.

```csharp
public System.Collections.Generic.Dictionary<string,string>? InputHashes { get; }
```

#### Property Value
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.Reference'></a>

## BuildingSolarRadiationTileBuilding\.Reference Property

Gets the `building_2d` reference of the building\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.SolvedRadii'></a>

## BuildingSolarRadiationTileBuilding\.SolvedRadii Property

Gets a copy of the neighbour radii, in m, already stored for the building, or null\.

```csharp
public System.Collections.Generic.List<double>? SolvedRadii { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')
### Methods

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.Clone()'></a>

## BuildingSolarRadiationTileBuilding\.Clone\(\) Method

Creates a copy of the building through the copy constructor, without a JSON round trip\.

```csharp
public override DiGi.Core.Interfaces.ISerializableObject? Clone();
```

Implements [Clone\(\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1.clone 'DiGi\.Core\.Interfaces\.ICloneableObject\`1\.Clone')

#### Returns
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')  
The copy\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.GetBuildingModel(bool)'></a>

## BuildingSolarRadiationTileBuilding\.GetBuildingModel\(bool\) Method

Gets the building model, as a clone or as the stored instance\.

```csharp
public DiGi.Analytical.Building.Classes.BuildingModel? GetBuildingModel(bool clone);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding.GetBuildingModel(bool).clone'></a>

`clone` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True returns a clone\. False returns the stored instance, which the caller must not change; the solve entry only stamps its building information, which is idempotent\.

#### Returns
[DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')  
The building model, or null when the building has no stored model\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult'></a>

## BuildingSolarRadiationTileResult Class

Represents what solving a [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile') gave: the results to store and how every building and radius ended \(DiGi\.GIS\.PostgreSQL\#185\)\.

Every count but [ProcessedBuildingCount](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.ProcessedBuildingCount 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult\.ProcessedBuildingCount') is of building and radius solves, not of buildings.

```csharp
public class BuildingSolarRadiationTileResult : DiGi.Core.Classes.SerializableResult, DiGi.GIS.PostgreSQL.Solar.Interfaces.IGISPostgreSQLSolarSerializableObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → BuildingSolarRadiationTileResult

Implements [IGISPostgreSQLSolarSerializableObject](DiGi.GIS.PostgreSQL.Solar.Interfaces.md#DiGi.GIS.PostgreSQL.Solar.Interfaces.IGISPostgreSQLSolarSerializableObject 'DiGi\.GIS\.PostgreSQL\.Solar\.Interfaces\.IGISPostgreSQLSolarSerializableObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult)'></a>

## BuildingSolarRadiationTileResult\(BuildingSolarRadiationTileResult\) Constructor

Initializes a new instance of the [BuildingSolarRadiationTileResult](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult') class by copying an existing one\.

```csharp
public BuildingSolarRadiationTileResult(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult? buildingSolarRadiationTileResult);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult).buildingSolarRadiationTileResult'></a>

`buildingSolarRadiationTileResult` [BuildingSolarRadiationTileResult](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult')

The [BuildingSolarRadiationTileResult](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult') to copy from\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long)'></a>

## BuildingSolarRadiationTileResult\(int, IEnumerable\<BuildingSolarRadiationResult\>, long, long, long, long, long, IEnumerable\<string\>, long\) Constructor

Initializes a new instance of the [BuildingSolarRadiationTileResult](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult') class\.

```csharp
public BuildingSolarRadiationTileResult(int countyId, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.BuildingSolarRadiationResult?>? buildingSolarRadiationResults, long processedBuildingCount, long skippedExistingCount, long notSolvableCount, long overCeilingCount, long failedCount, System.Collections.Generic.IEnumerable<string>? failureSamples, long outOfMemoryCount=0L);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the county part every result is filed under\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long).buildingSolarRadiationResults'></a>

`buildingSolarRadiationResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The solved results, in job order\. Each is cloned and null items are skipped\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long).processedBuildingCount'></a>

`processedBuildingCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of buildings considered, whatever happened to them\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long).skippedExistingCount'></a>

`skippedExistingCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of building and radius solves skipped because a result was already stored\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long).notSolvableCount'></a>

`notSolvableCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of building and radius solves stepped over because the building cannot be solved\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long).overCeilingCount'></a>

`overCeilingCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of building and radius solves stepped over because a ceiling was exceeded\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long).failedCount'></a>

`failedCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of building and radius solves that failed or gave a result that cannot be stored\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long).failureSamples'></a>

`failureSamples` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A bounded sample of the failure descriptions\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,long,long,long,long,long,System.Collections.Generic.IEnumerable_string_,long).outOfMemoryCount'></a>

`outOfMemoryCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of those failures that ran out of memory even when solved on their own \(DiGi\-Organization/DiGi\.Node\#59\)\. 0 when none, or for a result stored before the count existed\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(System.Text.Json.Nodes.JsonObject)'></a>

## BuildingSolarRadiationTileResult\(JsonObject\) Constructor

Initializes a new instance of the [BuildingSolarRadiationTileResult](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult') class from a [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public BuildingSolarRadiationTileResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationTileResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the serialized data\.
### Properties

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.BuildingSolarRadiationResults'></a>

## BuildingSolarRadiationTileResult\.BuildingSolarRadiationResults Property

Gets clones of the solved results, in job order, or null\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.Classes.BuildingSolarRadiationResult>? BuildingSolarRadiationResults { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.CountyId'></a>

## BuildingSolarRadiationTileResult\.CountyId Property

Gets the id of the county part every result is filed under\.

```csharp
public int CountyId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.FailedCount'></a>

## BuildingSolarRadiationTileResult\.FailedCount Property

Gets the number of building and radius solves that failed or gave a result that cannot be stored\.

```csharp
public long FailedCount { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.FailureSamples'></a>

## BuildingSolarRadiationTileResult\.FailureSamples Property

Gets a copy of the bounded sample of failure descriptions, or null; the counts are never capped\.

```csharp
public System.Collections.Generic.List<string>? FailureSamples { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.NotSolvableCount'></a>

## BuildingSolarRadiationTileResult\.NotSolvableCount Property

Gets the number of building and radius solves stepped over because the building has no stored model, cannot be located, has no closed external envelope or has no weather\.

```csharp
public long NotSolvableCount { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.OutOfMemoryCount'></a>

## BuildingSolarRadiationTileResult\.OutOfMemoryCount Property

Gets the number of those failures that ran out of memory even when solved on their own \(DiGi\-Organization/DiGi\.Node\#59\), or 0 for a result stored before the count existed\.

```csharp
public long OutOfMemoryCount { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.OverCeilingCount'></a>

## BuildingSolarRadiationTileResult\.OverCeilingCount Property

Gets the number of building and radius solves stepped over because the receiver ceiling or the caster triangle ceiling was exceeded\.

```csharp
public long OverCeilingCount { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.ProcessedBuildingCount'></a>

## BuildingSolarRadiationTileResult\.ProcessedBuildingCount Property

Gets the number of buildings considered, whatever happened to them\.

```csharp
public long ProcessedBuildingCount { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.SkippedExistingCount'></a>

## BuildingSolarRadiationTileResult\.SkippedExistingCount Property

Gets the number of building and radius solves skipped because a result was already stored\.

```csharp
public long SkippedExistingCount { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.SolvedCount'></a>

## BuildingSolarRadiationTileResult\.SolvedCount Property

Gets the number of building and radius results solved\.

```csharp
public long SolvedCount { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')
### Methods

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.GetBuildingSolarRadiationResults(bool)'></a>

## BuildingSolarRadiationTileResult\.GetBuildingSolarRadiationResults\(bool\) Method

Gets the solved results, as clones or as the stored instances\.

```csharp
public System.Collections.Generic.List<DiGi.GIS.Classes.BuildingSolarRadiationResult>? GetBuildingSolarRadiationResults(bool clone);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.GetBuildingSolarRadiationResults(bool).clone'></a>

`clone` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True returns clones\. False returns the stored instances in a new list; the caller must not change them\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The solved results, or null\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather'></a>

## BuildingSolarRadiationWeather Class

Represents the weather file of one station together with the id of that station, so that a solve whose buildings belong to several stations knows which file each of them takes\.

```csharp
public class BuildingSolarRadiationWeather : DiGi.Core.Classes.SerializableObject, DiGi.GIS.PostgreSQL.Solar.Interfaces.IGISPostgreSQLSolarSerializableObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → BuildingSolarRadiationWeather

Implements [IGISPostgreSQLSolarSerializableObject](DiGi.GIS.PostgreSQL.Solar.Interfaces.md#DiGi.GIS.PostgreSQL.Solar.Interfaces.IGISPostgreSQLSolarSerializableObject 'DiGi\.GIS\.PostgreSQL\.Solar\.Interfaces\.IGISPostgreSQLSolarSerializableObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.BuildingSolarRadiationWeather(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather)'></a>

## BuildingSolarRadiationWeather\(BuildingSolarRadiationWeather\) Constructor

Initializes a new instance of the [BuildingSolarRadiationWeather](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationWeather') class by copying an existing one\.

```csharp
public BuildingSolarRadiationWeather(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather? buildingSolarRadiationWeather);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.BuildingSolarRadiationWeather(DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather).buildingSolarRadiationWeather'></a>

`buildingSolarRadiationWeather` [BuildingSolarRadiationWeather](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationWeather')

The [BuildingSolarRadiationWeather](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationWeather') to copy from\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.BuildingSolarRadiationWeather(int,DiGi.EPW.Classes.EPWFile)'></a>

## BuildingSolarRadiationWeather\(int, EPWFile\) Constructor

Initializes a new instance of the [BuildingSolarRadiationWeather](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationWeather') class\.

```csharp
public BuildingSolarRadiationWeather(int ePWFileId, DiGi.EPW.Classes.EPWFile? ePWFile);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.BuildingSolarRadiationWeather(int,DiGi.EPW.Classes.EPWFile).ePWFileId'></a>

`ePWFileId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the weather station, the `epw_file` row id that a building of a tile carries\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.BuildingSolarRadiationWeather(int,DiGi.EPW.Classes.EPWFile).ePWFile'></a>

`ePWFile` [DiGi\.EPW\.Classes\.EPWFile](https://learn.microsoft.com/en-us/dotnet/api/digi.epw.classes.epwfile 'DiGi\.EPW\.Classes\.EPWFile')

The weather file of the station\. It is cloned\.

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.BuildingSolarRadiationWeather(System.Text.Json.Nodes.JsonObject)'></a>

## BuildingSolarRadiationWeather\(JsonObject\) Constructor

Initializes a new instance of the [BuildingSolarRadiationWeather](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationWeather') class from a [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public BuildingSolarRadiationWeather(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.BuildingSolarRadiationWeather(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the serialized data\.
### Properties

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.EPWFile'></a>

## BuildingSolarRadiationWeather\.EPWFile Property

Gets a clone of the weather file, or null\.

```csharp
public DiGi.EPW.Classes.EPWFile? EPWFile { get; }
```

#### Property Value
[DiGi\.EPW\.Classes\.EPWFile](https://learn.microsoft.com/en-us/dotnet/api/digi.epw.classes.epwfile 'DiGi\.EPW\.Classes\.EPWFile')

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.EPWFileId'></a>

## BuildingSolarRadiationWeather\.EPWFileId Property

Gets the id of the weather station\.

```csharp
public int EPWFileId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.GetEPWFile(bool)'></a>

## BuildingSolarRadiationWeather\.GetEPWFile\(bool\) Method

Gets the weather file, as a clone or as the stored instance\.

```csharp
public DiGi.EPW.Classes.EPWFile? GetEPWFile(bool clone);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather.GetEPWFile(bool).clone'></a>

`clone` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True returns a clone\. False returns the stored instance, which the caller must not change\.

#### Returns
[DiGi\.EPW\.Classes\.EPWFile](https://learn.microsoft.com/en-us/dotnet/api/digi.epw.classes.epwfile 'DiGi\.EPW\.Classes\.EPWFile')  
The weather file, or null\.