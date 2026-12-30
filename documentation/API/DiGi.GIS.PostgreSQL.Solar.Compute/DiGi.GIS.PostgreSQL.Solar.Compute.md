#### [DiGi\.GIS\.PostgreSQL\.Solar\.Compute](DiGi.GIS.PostgreSQL.Solar.Compute.Overview.md 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Overview')

## DiGi\.GIS\.PostgreSQL\.Solar\.Compute Namespace
### Classes

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,DiGi.EPW.Classes.EPWFile,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.IProgress_long_,System.Threading.CancellationToken)'></a>

## Create\.BuildingSolarRadiationTileResult\(this BuildingSolarRadiationTile, EPWFile, BuildingSolarRadiationSolveOptions, IProgress\<long\>, CancellationToken\) Method

Solves the annual solar radiation of the receiving buildings of a tile with one weather file, without writing anything and without any network call \(DiGi\.GIS\.PostgreSQL\#185\)\.

Every building is solved with [ePWFile](DiGi.GIS.PostgreSQL.Solar.Compute.md#DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,DiGi.EPW.Classes.EPWFile,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.IProgress_long_,System.Threading.CancellationToken).ePWFile 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Create\.BuildingSolarRadiationTileResult\(this DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile, DiGi\.EPW\.Classes\.EPWFile, DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions, System\.IProgress\<long\>, System\.Threading\.CancellationToken\)\.ePWFile'), and its result is stored under the station id the building carries, so the buildings of a tile must belong to the station the file is of. A building with no station id is counted as not solvable. See the other overload for how a tile is solved.

```csharp
public static DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult? BuildingSolarRadiationTileResult(this DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile? buildingSolarRadiationTile, DiGi.EPW.Classes.EPWFile? ePWFile, DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions? buildingSolarRadiationSolveOptions, System.IProgress<long>? progress=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,DiGi.EPW.Classes.EPWFile,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.IProgress_long_,System.Threading.CancellationToken).buildingSolarRadiationTile'></a>

`buildingSolarRadiationTile` [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile')

The receiving buildings and the models that can shade them\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,DiGi.EPW.Classes.EPWFile,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.IProgress_long_,System.Threading.CancellationToken).ePWFile'></a>

`ePWFile` [DiGi\.EPW\.Classes\.EPWFile](https://learn.microsoft.com/en-us/dotnet/api/digi.epw.classes.epwfile 'DiGi\.EPW\.Classes\.EPWFile')

The weather file\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,DiGi.EPW.Classes.EPWFile,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.IProgress_long_,System.Threading.CancellationToken).buildingSolarRadiationSolveOptions'></a>

`buildingSolarRadiationSolveOptions` [BuildingSolarRadiationSolveOptions](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions')

The values the solve runs with, validated by the caller\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,DiGi.EPW.Classes.EPWFile,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.IProgress_long_,System.Threading.CancellationToken).progress'></a>

`progress` [System\.IProgress&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')

Receives the number of buildings considered so far, after each batch\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,DiGi.EPW.Classes.EPWFile,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.IProgress_long_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[BuildingSolarRadiationTileResult](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult')  
The results and counts, or null when the tile, the weather file or the options are null or no radius is usable\.

#### Exceptions

[System\.OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception 'System\.OperationCanceledException')  
The [cancellationToken](DiGi.GIS.PostgreSQL.Solar.Compute.md#DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,DiGi.EPW.Classes.EPWFile,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.IProgress_long_,System.Threading.CancellationToken).cancellationToken 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Create\.BuildingSolarRadiationTileResult\(this DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile, DiGi\.EPW\.Classes\.EPWFile, DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions, System\.IProgress\<long\>, System\.Threading\.CancellationToken\)\.cancellationToken') was cancelled\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.EPW.Classes.EPWFile_,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.Action_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_,System.IProgress_long_,System.Threading.CancellationToken)'></a>

## Create\.BuildingSolarRadiationTileResult\(this BuildingSolarRadiationTile, IReadOnlyDictionary\<int,EPWFile\>, BuildingSolarRadiationSolveOptions, Action\<BuildingSolarRadiationSolveOutcome\>, IProgress\<long\>, CancellationToken\) Method

Solves the annual solar radiation of the receiving buildings of a tile, each with the weather file of its station, without writing anything and without any network call \(DiGi\.GIS\.PostgreSQL\#185\)\. The batch solve and the solver node both solve through it, so a result does not depend on the caller\.

The buildings are solved in tile order, at most [BuildingBatchSize](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions.BuildingBatchSize 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions\.BuildingBatchSize') at a time. Radii already stored for a building are skipped. A building with no model, that cannot be located, has no closed envelope or has no weather is counted as not solvable, one above a ceiling as over the ceiling. The neighbours of a building and radius are the context models whose planar bounding box lies within or intersects the building's circle (`SolarNeighbourCircle`).

The building information of the receivers' stored models is overwritten (`UpdateBuildingInformation`, idempotent). Only the CPU is used.

```csharp
public static DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult? BuildingSolarRadiationTileResult(this DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile? buildingSolarRadiationTile, System.Collections.Generic.IReadOnlyDictionary<int,DiGi.EPW.Classes.EPWFile?>? ePWFiles, DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions? buildingSolarRadiationSolveOptions, System.Action<DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome>? action=null, System.IProgress<long>? progress=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.EPW.Classes.EPWFile_,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.Action_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_,System.IProgress_long_,System.Threading.CancellationToken).buildingSolarRadiationTile'></a>

`buildingSolarRadiationTile` [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile')

The receiving buildings and the models that can shade them\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.EPW.Classes.EPWFile_,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.Action_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_,System.IProgress_long_,System.Threading.CancellationToken).ePWFiles'></a>

`ePWFiles` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.EPW\.Classes\.EPWFile](https://learn.microsoft.com/en-us/dotnet/api/digi.epw.classes.epwfile 'DiGi\.EPW\.Classes\.EPWFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The weather files by station id; a building whose station has none here is counted as not solvable\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.EPW.Classes.EPWFile_,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.Action_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_,System.IProgress_long_,System.Threading.CancellationToken).buildingSolarRadiationSolveOptions'></a>

`buildingSolarRadiationSolveOptions` [BuildingSolarRadiationSolveOptions](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions')

The values the solve runs with, validated by the caller\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.EPW.Classes.EPWFile_,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.Action_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_,System.IProgress_long_,System.Threading.CancellationToken).action'></a>

`action` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[BuildingSolarRadiationSolveOutcome](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

Receives the outcome of every job, in job order, once its batch is solved \- the place to log an exception or add up the solve time\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.EPW.Classes.EPWFile_,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.Action_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_,System.IProgress_long_,System.Threading.CancellationToken).progress'></a>

`progress` [System\.IProgress&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')

Receives the number of buildings considered so far, after each batch\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.EPW.Classes.EPWFile_,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.Action_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_,System.IProgress_long_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[BuildingSolarRadiationTileResult](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult')  
The results and counts, or null when the tile, the weather files or the options are null or no radius is usable\.

#### Exceptions

[System\.OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception 'System\.OperationCanceledException')  
The [cancellationToken](DiGi.GIS.PostgreSQL.Solar.Compute.md#DiGi.GIS.PostgreSQL.Solar.Compute.Create.BuildingSolarRadiationTileResult(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.EPW.Classes.EPWFile_,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions,System.Action_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_,System.IProgress_long_,System.Threading.CancellationToken).cancellationToken 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Create\.BuildingSolarRadiationTileResult\(this DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile, System\.Collections\.Generic\.IReadOnlyDictionary\<int,DiGi\.EPW\.Classes\.EPWFile\>, DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions, System\.Action\<DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOutcome\>, System\.IProgress\<long\>, System\.Threading\.CancellationToken\)\.cancellationToken') was cancelled\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Modify.TryPrepareSolarReceiver(thisDiGi.Analytical.Building.Classes.BuildingModel,int,double,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,DiGi.Geometry.Planar.Classes.Circle2D,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,string)'></a>

## Modify\.TryPrepareSolarReceiver\(this BuildingModel, int, double, Dictionary\<string,Vector3D\>, Circle2D, BuildingSolarRadiationSolveOutcomeType, string\) Method

Prepares a building model to receive in a solar radiation solve: stamps its building information, takes the outward normals of its receiving surfaces and its neighbour circle \(DiGi\.GIS\.PostgreSQL\#185\)\.

The single test of whether a building can be solved, shared by the solve entry and by the batch engine, which reads the neighbours of the receivers that pass it.

```csharp
public static bool TryPrepareSolarReceiver(this DiGi.Analytical.Building.Classes.BuildingModel? buildingModel, int receiverCountMax, double radius, out System.Collections.Generic.Dictionary<string,DiGi.Geometry.Spatial.Classes.Vector3D>? normals, out DiGi.Geometry.Planar.Classes.Circle2D? circle2D, out DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType buildingSolarRadiationSolveOutcomeType, out string? reason);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Modify.TryPrepareSolarReceiver(thisDiGi.Analytical.Building.Classes.BuildingModel,int,double,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,DiGi.Geometry.Planar.Classes.Circle2D,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,string).buildingModel'></a>

`buildingModel` [DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')

The building model; its building information is overwritten \(`UpdateBuildingInformation`, idempotent\)\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Modify.TryPrepareSolarReceiver(thisDiGi.Analytical.Building.Classes.BuildingModel,int,double,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,DiGi.Geometry.Planar.Classes.Circle2D,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,string).receiverCountMax'></a>

`receiverCountMax` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number of receiving surfaces a building may have\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Modify.TryPrepareSolarReceiver(thisDiGi.Analytical.Building.Classes.BuildingModel,int,double,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,DiGi.Geometry.Planar.Classes.Circle2D,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,string).radius'></a>

`radius` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The radius, in m, of the neighbour circle\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Modify.TryPrepareSolarReceiver(thisDiGi.Analytical.Building.Classes.BuildingModel,int,double,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,DiGi.Geometry.Planar.Classes.Circle2D,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,string).normals'></a>

`normals` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

The outward normal of each receiving surface, by the surface's reference; null when the building is not solvable\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Modify.TryPrepareSolarReceiver(thisDiGi.Analytical.Building.Classes.BuildingModel,int,double,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,DiGi.Geometry.Planar.Classes.Circle2D,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,string).circle2D'></a>

`circle2D` [DiGi\.Geometry\.Planar\.Classes\.Circle2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.circle2d 'DiGi\.Geometry\.Planar\.Classes\.Circle2D')

The neighbour circle at [radius](DiGi.GIS.PostgreSQL.Solar.Compute.md#DiGi.GIS.PostgreSQL.Solar.Compute.Modify.TryPrepareSolarReceiver(thisDiGi.Analytical.Building.Classes.BuildingModel,int,double,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,DiGi.Geometry.Planar.Classes.Circle2D,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,string).radius 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Modify\.TryPrepareSolarReceiver\(this DiGi\.Analytical\.Building\.Classes\.BuildingModel, int, double, System\.Collections\.Generic\.Dictionary\<string,DiGi\.Geometry\.Spatial\.Classes\.Vector3D\>, DiGi\.Geometry\.Planar\.Classes\.Circle2D, DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationSolveOutcomeType, string\)\.radius'); null when the building is not solvable\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Modify.TryPrepareSolarReceiver(thisDiGi.Analytical.Building.Classes.BuildingModel,int,double,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,DiGi.Geometry.Planar.Classes.Circle2D,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,string).buildingSolarRadiationSolveOutcomeType'></a>

`buildingSolarRadiationSolveOutcomeType` [BuildingSolarRadiationSolveOutcomeType](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationSolveOutcomeType')

Why the building is not prepared; [Undefined](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType.Undefined 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationSolveOutcomeType\.Undefined') when it is\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Modify.TryPrepareSolarReceiver(thisDiGi.Analytical.Building.Classes.BuildingModel,int,double,System.Collections.Generic.Dictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,DiGi.Geometry.Planar.Classes.Circle2D,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The description of a not solvable building; null when the building is prepared, is over the receiver ceiling or is null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the building can be solved\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Query.IsOutOfMemory(thisSystem.Exception)'></a>

## Query\.IsOutOfMemory\(this Exception\) Method

Gets whether an exception was, or was caused by, a lack of memory \(DiGi\-Organization/DiGi\.Node\#59\)\.

True when the exception itself is an [System\.OutOfMemoryException](https://learn.microsoft.com/en-us/dotnet/api/system.outofmemoryexception 'System\.OutOfMemoryException'), when any exception of its [System\.Exception\.InnerException](https://learn.microsoft.com/en-us/dotnet/api/system.exception.innerexception 'System\.Exception\.InnerException') chain is one, or when any exception of an [System\.AggregateException](https://learn.microsoft.com/en-us/dotnet/api/system.aggregateexception 'System\.AggregateException')'s [System\.AggregateException\.InnerExceptions](https://learn.microsoft.com/en-us/dotnet/api/system.aggregateexception.innerexceptions 'System\.AggregateException\.InnerExceptions') is one, recursively.

Used to recognise which building and radius solves of a batch ran out of memory; it mirrors DiGi.Node.UI's DiGi.Node.Worker `Query.IsOutOfMemory` and never throws.

```csharp
public static bool IsOutOfMemory(this System.Exception? exception);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Query.IsOutOfMemory(thisSystem.Exception).exception'></a>

`exception` [System\.Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception 'System\.Exception')

The exception to test, or null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the exception or anything that caused it is an [System\.OutOfMemoryException](https://learn.microsoft.com/en-us/dotnet/api/system.outofmemoryexception 'System\.OutOfMemoryException'); false for null and for every other exception\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Query.OutOfMemoryCount(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_)'></a>

## Query\.OutOfMemoryCount\(this IEnumerable\<BuildingSolarRadiationSolveOutcome\>\) Method

Counts how many outcomes of a batch solar radiation solve ended for lack of memory \(DiGi\-Organization/DiGi\.Node\#59\)\.

An outcome is counted when [IsOutOfMemory\(this Exception\)](DiGi.GIS.PostgreSQL.Solar.Compute.md#DiGi.GIS.PostgreSQL.Solar.Compute.Query.IsOutOfMemory(thisSystem.Exception) 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Query\.IsOutOfMemory\(this System\.Exception\)') is true for its [Exception](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome.Exception 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOutcome\.Exception'); only the failed outcomes carry an exception, so the others are never counted.

Used by the tile result to tell how many of its failures were for lack of memory, so that a job whose solve still ran out of memory when solved alone can fail the job with `MemoryLimit` (DiGi-Organization/DiGi.Node#59); it never throws.

```csharp
public static long OutOfMemoryCount(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome>? buildingSolarRadiationSolveOutcomes);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Query.OutOfMemoryCount(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome_).buildingSolarRadiationSolveOutcomes'></a>

`buildingSolarRadiationSolveOutcomes` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[BuildingSolarRadiationSolveOutcome](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOutcome 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The outcomes of the batch solve to count, or null\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
The number of outcomes whose exception was, or was caused by, an [System\.OutOfMemoryException](https://learn.microsoft.com/en-us/dotnet/api/system.outofmemoryexception 'System\.OutOfMemoryException'); 0 for a null sequence\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Query.OutOfMemoryMessage(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult)'></a>

## Query\.OutOfMemoryMessage\(this BuildingSolarRadiationTileResult\) Method

Tells why a tile cannot be stored: how many building and radius solves ran out of memory even when each was solved on its own \(DiGi\-Organization/DiGi\.Node\#59\)\.

The count comes from [OutOfMemoryCount](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.OutOfMemoryCount 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult\.OutOfMemoryCount'), which is 0 for a result stored before the count existed, so such a result never gives a message.

The step throws the returned sentence as an [System\.OutOfMemoryException](https://learn.microsoft.com/en-us/dotnet/api/system.outofmemoryexception 'System\.OutOfMemoryException'), so the job fails with reason `MemoryLimit` (DiGi-Organization/DiGi.Node#59).

```csharp
public static string? OutOfMemoryMessage(this DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult? buildingSolarRadiationTileResult);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Query.OutOfMemoryMessage(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult).buildingSolarRadiationTileResult'></a>

`buildingSolarRadiationTileResult` [BuildingSolarRadiationTileResult](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult')

The result of solving a tile, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
One invariant\-culture sentence naming how many building and radius solves ran out of memory even when each was solved on its own, for example '2 building and radius solves ran out of memory even when each was solved on its own'; null when the result is null or its [OutOfMemoryCount](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult.OutOfMemoryCount 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult\.OutOfMemoryCount') is 0\.

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Query.SolarSolveRadii(thisSystem.Collections.Generic.IEnumerable_double_)'></a>

## Query\.SolarSolveRadii\(this IEnumerable\<double\>\) Method

Gets the neighbour radii a solar radiation solve solves and stores, from the radii asked for \(DiGi\.GIS\.PostgreSQL\#185\)\.

Each is rounded once to the value it is solved and stored under (`SolarRadiusKey`); a negative or non-finite radius is ignored, and the radii are distinct and ascending.

```csharp
public static System.Collections.Generic.List<double>? SolarSolveRadii(this System.Collections.Generic.IEnumerable<double>? radii);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Compute.Query.SolarSolveRadii(thisSystem.Collections.Generic.IEnumerable_double_).radii'></a>

`radii` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The radii asked for, in m\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The radii, empty when none is usable, or null when [radii](DiGi.GIS.PostgreSQL.Solar.Compute.md#DiGi.GIS.PostgreSQL.Solar.Compute.Query.SolarSolveRadii(thisSystem.Collections.Generic.IEnumerable_double_).radii 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Query\.SolarSolveRadii\(this System\.Collections\.Generic\.IEnumerable\<double\>\)\.radii') is null\.