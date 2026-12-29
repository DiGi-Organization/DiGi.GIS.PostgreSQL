#### [DiGi\.GIS\.PostgreSQL\.Solar](DiGi.GIS.PostgreSQL.Solar.Overview.md 'DiGi\.GIS\.PostgreSQL\.Solar\.Overview')

## DiGi\.GIS\.PostgreSQL\.Solar Namespace
### Classes

<a name='DiGi.GIS.PostgreSQL.Solar.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken)'></a>

## Query\.BuildingSolarRadiationStatesAsync\(this Building2DPostgreSQLConverter, BuildingModelPostgreSQLConverter, BuildingSolarRadiationPostgreSQLConverter, EPWFilePostgreSQLConverter, IEnumerable\<Building2DCentroid\>, int, IReadOnlyList\<double\>, int, int, double, int, CancellationToken\) Method

Compares the stored results of buildings of a county part with what they would be solved from today, for each neighbour radius \(D128\)\.

A stored result belongs to a building by its reference, as a building model imported again gets a new id. The models are read only for buildings that hold a result with an input hash, with [DiGi\.GIS\.PostgreSQL\.Solar\.Query\.BuildingSolarRadiationInputsAsync\(DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter,DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter,System\.Int32,System\.Collections\.Generic\.IReadOnlyDictionary\{System\.String,System\.Collections\.Generic\.List\{System\.Double\}\},System\.Collections\.Generic\.IReadOnlyList\{System\.Double\},System\.Int32,System\.Collections\.Generic\.IEnumerable\{System\.ValueTuple\{System\.Int32,System\.Double,System\.Double\}\},System\.Collections\.Generic\.IReadOnlyDictionary\{System\.Int32,System\.String\},System\.Int32,System\.Int32,System\.Threading\.CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.query.buildingsolarradiationinputsasync#digi-gis-postgresql-solar-query-buildingsolarradiationinputsasync(digi-gis-postgresql-classes-building2dpostgresqlconverter-digi-gis-postgresql-classes-buildingmodelpostgresqlconverter-system-int32-system-collections-generic-ireadonlydictionary{system-string-system-collections-generic-list{system-double}}-system-collections-generic-ireadonlylist{system-double}-system-int32-system-collections-generic-ienumerable{system-valuetuple{system-int32-system-double-system-double}}-system-collections-generic-ireadonlydictionary{system-int32-system-string}-system-int32-system-int32-system-threading-cancellationtoken) 'DiGi\.GIS\.PostgreSQL\.Solar\.Query\.BuildingSolarRadiationInputsAsync\(DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter,DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter,System\.Int32,System\.Collections\.Generic\.IReadOnlyDictionary\{System\.String,System\.Collections\.Generic\.List\{System\.Double\}\},System\.Collections\.Generic\.IReadOnlyList\{System\.Double\},System\.Int32,System\.Collections\.Generic\.IEnumerable\{System\.ValueTuple\{System\.Int32,System\.Double,System\.Double\}\},System\.Collections\.Generic\.IReadOnlyDictionary\{System\.Int32,System\.String\},System\.Int32,System\.Int32,System\.Threading\.CancellationToken\)'), which the tile of a run uses too.

A centroid without a reference or with a coordinate that is no number is stepped over.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string,System.Collections.Generic.Dictionary<double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState>>?> BuildingSolarRadiationStatesAsync(this DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.Building2DCentroid?>? building2DCentroids, int countyId, System.Collections.Generic.IReadOnlyList<double>? radii, int receiverCountMax, int solverVersion, double tileSize=500.0, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.building2dpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The buildings, for the neighbours\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).buildingModelPostgreSQLConverter'></a>

`buildingModelPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.buildingmodelpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter')

The building models\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).buildingSolarRadiationPostgreSQLConverter'></a>

`buildingSolarRadiationPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.buildingsolarradiationpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter')

The stored results\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).ePWFilePostgreSQLConverter'></a>

`ePWFilePostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.EPWFilePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.epwfilepostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.EPWFilePostgreSQLConverter')

The weather files\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).building2DCentroids'></a>

`building2DCentroids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.PostgreSQL\.Classes\.Building2DCentroid](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.building2dcentroid 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DCentroid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The centroids of the buildings to compare\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the county part, never its code\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).radii'></a>

`radii` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The radii as [DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Query\.SolarSolveRadii\(System\.Collections\.Generic\.IEnumerable\{System\.Double\}\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.compute.query.solarsolveradii#digi-gis-postgresql-solar-compute-query-solarsolveradii(system-collections-generic-ienumerable{system-double}) 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Query\.SolarSolveRadii\(System\.Collections\.Generic\.IEnumerable\{System\.Double\}\)') gives them\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).receiverCountMax'></a>

`receiverCountMax` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most faces a building may have to be solved\. The age of a result of one with more cannot be told\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).solverVersion'></a>

`solverVersion` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The solver version a stored result must have to count\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).tileSize'></a>

`tileSize` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The size of the squares the models are read by, in m\. It changes how much is read at once, not the answer\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.BuildingSolarRadiationStatesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,int,double,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[BuildingSolarRadiationState](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The state by the reference of the building and the radius, or null when an argument is missing or the data could not be read\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.IsHighMemoryLoad(long,long)'></a>

## Query\.IsHighMemoryLoad\(long, long\) Method

Determines whether the machine's memory load has reached the threshold at which the garbage collector itself treats memory as scarce \- the point past which the batch solar radiation solve warns \(DiGi\.GIS\.PostgreSQL\#167\)\.

Both figures come from [System\.GCMemoryInfo](https://learn.microsoft.com/en-us/dotnet/api/system.gcmemoryinfo 'System\.GCMemoryInfo') ([System\.GCMemoryInfo\.MemoryLoadBytes](https://learn.microsoft.com/en-us/dotnet/api/system.gcmemoryinfo.memoryloadbytes 'System\.GCMemoryInfo\.MemoryLoadBytes') and [System\.GCMemoryInfo\.HighMemoryLoadThresholdBytes](https://learn.microsoft.com/en-us/dotnet/api/system.gcmemoryinfo.highmemoryloadthresholdbytes 'System\.GCMemoryInfo\.HighMemoryLoadThresholdBytes')): the load is the physical memory in use on the whole machine, not by the process alone, so a starved pagefile is seen whatever holds the memory. The threshold is the runtime's own (90 % of physical memory by default, `GCHighMemoryPercent`), so the solve sets no number of its own.

```csharp
public static bool IsHighMemoryLoad(long memoryLoadBytes, long highMemoryLoadThresholdBytes);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Query.IsHighMemoryLoad(long,long).memoryLoadBytes'></a>

`memoryLoadBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The memory load of the machine, in bytes\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.IsHighMemoryLoad(long,long).highMemoryLoadThresholdBytes'></a>

`highMemoryLoadThresholdBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The high memory load threshold, in bytes\. 0 or less \- no collection has run yet, so the figures are unknown \- is never a high load\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when [highMemoryLoadThresholdBytes](DiGi.GIS.PostgreSQL.Solar.md#DiGi.GIS.PostgreSQL.Solar.Query.IsHighMemoryLoad(long,long).highMemoryLoadThresholdBytes 'DiGi\.GIS\.PostgreSQL\.Solar\.Query\.IsHighMemoryLoad\(long, long\)\.highMemoryLoadThresholdBytes') is positive and [memoryLoadBytes](DiGi.GIS.PostgreSQL.Solar.md#DiGi.GIS.PostgreSQL.Solar.Query.IsHighMemoryLoad(long,long).memoryLoadBytes 'DiGi\.GIS\.PostgreSQL\.Solar\.Query\.IsHighMemoryLoad\(long, long\)\.memoryLoadBytes') is at or above it; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadii(thisSystem.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,bool)'></a>

## Query\.PendingSolarRadii\(this IReadOnlyDictionary\<string,Dictionary\<double,BuildingSolarRadiationState\>\>, bool\) Method

Gets the neighbour radii each building has to be solved for when only what is missing or changed is taken \(D128\)\.

A building with nothing left is not in the answer.

```csharp
public static System.Collections.Generic.Dictionary<string,System.Collections.Generic.List<double>>? PendingSolarRadii(this System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.Dictionary<double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState>>? buildingSolarRadiationStates, bool includeUnknownAge);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadii(thisSystem.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,bool).buildingSolarRadiationStates'></a>

`buildingSolarRadiationStates` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[BuildingSolarRadiationState](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The states by the reference of the building and the radius\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadii(thisSystem.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,bool).includeUnknownAge'></a>

`includeUnknownAge` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether results whose age cannot be told are solved again too\. Unknown is not changed\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
The radii by the reference of the building, or null without states\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadiiAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,bool,int,System.Threading.CancellationToken)'></a>

## Query\.PendingSolarRadiiAsync\(this BuildingSolarRadiationPostgreSQLConverter, IEnumerable\<Building2DCentroid\>, int, IReadOnlyList\<double\>, int, bool, int, CancellationToken\) Method

Gets the neighbour radii each building of a county part still has to be solved for: every radius, less those with a stored result of the solver version\.

A building with nothing left is not in the answer. A centroid without a reference or with a coordinate that is no number is stepped over.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string,System.Collections.Generic.List<double>>?> PendingSolarRadiiAsync(this DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.Building2DCentroid?>? building2DCentroids, int countyId, System.Collections.Generic.IReadOnlyList<double>? radii, int solverVersion, bool skipExisting=true, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadiiAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,bool,int,System.Threading.CancellationToken).buildingSolarRadiationPostgreSQLConverter'></a>

`buildingSolarRadiationPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.buildingsolarradiationpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter')

The stored results\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadiiAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,bool,int,System.Threading.CancellationToken).building2DCentroids'></a>

`building2DCentroids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.PostgreSQL\.Classes\.Building2DCentroid](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.building2dcentroid 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DCentroid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The centroids of the buildings of the part\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadiiAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,bool,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the county part, never its code\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadiiAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,bool,int,System.Threading.CancellationToken).radii'></a>

`radii` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The radii as [DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Query\.SolarSolveRadii\(System\.Collections\.Generic\.IEnumerable\{System\.Double\}\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.compute.query.solarsolveradii#digi-gis-postgresql-solar-compute-query-solarsolveradii(system-collections-generic-ienumerable{system-double}) 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Query\.SolarSolveRadii\(System\.Collections\.Generic\.IEnumerable\{System\.Double\}\)') gives them\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadiiAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,bool,int,System.Threading.CancellationToken).solverVersion'></a>

`solverVersion` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The solver version a stored result must have to count\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadiiAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,bool,int,System.Threading.CancellationToken).skipExisting'></a>

`skipExisting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether a stored result counts\. When false every building needs every radius and nothing is read\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadiiAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.PendingSolarRadiiAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,int,System.Collections.Generic.IReadOnlyList_double_,int,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The radii by the reference of the building, or null when the stored results could not be read\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.SolarRadiationState(thisSystem.Collections.Generic.IEnumerable_string_,string)'></a>

## Query\.SolarRadiationState\(this IEnumerable\<string\>, string\) Method

Gets how the results stored for one building and radius compare with what they would be solved from today \(D128\)\.

```csharp
public static DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState SolarRadiationState(this System.Collections.Generic.IEnumerable<string?>? inputHashes_Stored, string? inputHash);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Query.SolarRadiationState(thisSystem.Collections.Generic.IEnumerable_string_,string).inputHashes_Stored'></a>

`inputHashes_Stored` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The input hash of each stored result, null for one stored without a hash\. Several results can be stored, such as after the building model was imported again\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.SolarRadiationState(thisSystem.Collections.Generic.IEnumerable_string_,string).inputHash'></a>

`inputHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input hash of today; null when it is not fully known\.

#### Returns
[BuildingSolarRadiationState](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState')  
[Missing](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState.Missing 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState\.Missing') without a stored result, [UpToDate](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState.UpToDate 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState\.UpToDate') when one carries the hash of today, [UnknownAge](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState.UnknownAge 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState\.UnknownAge') when there is nothing to compare, otherwise [Changed](DiGi.GIS.PostgreSQL.Solar.Enums.md#DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState.Changed 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState\.Changed')\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.SolarRadiusText(double)'></a>

## Query\.SolarRadiusText\(double\) Method

Gets the text a neighbour radius is written with where it is the key of a value, as in the input hashes of a tile building\.

The radius is first rounded to the value it is solved and stored under (`SolarRadiusKey`), so a radius asked for and the radius of its result give the same text.

```csharp
public static string SolarRadiusText(double radius);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Query.SolarRadiusText(double).radius'></a>

`radius` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The neighbour radius, in m\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, the same in every culture\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.SolarSolveTiles(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,double,System.Nullable_int_)'></a>

## Query\.SolarSolveTiles\(this IEnumerable\<Building2DCentroid\>, double, Nullable\<int\>\) Method

Puts the buildings of a county part in the order the batch solar radiation solve walks them, and cuts the walk at [buildingCountMax](DiGi.GIS.PostgreSQL.Solar.md#DiGi.GIS.PostgreSQL.Solar.Query.SolarSolveTiles(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,double,System.Nullable_int_).buildingCountMax 'DiGi\.GIS\.PostgreSQL\.Solar\.Query\.SolarSolveTiles\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.Building2DCentroid\>, double, System\.Nullable\<int\>\)\.buildingCountMax') buildings\.

Buildings are grouped into square tiles of [tileSize](DiGi.GIS.PostgreSQL.Solar.md#DiGi.GIS.PostgreSQL.Solar.Query.SolarSolveTiles(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,double,System.Nullable_int_).tileSize 'DiGi\.GIS\.PostgreSQL\.Solar\.Query\.SolarSolveTiles\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.Building2DCentroid\>, double, System\.Nullable\<int\>\)\.tileSize') by their centroid; tiles go in row order (by Y, then by X) and the references of a tile in ordinal order, so a re-run walks the same batches. The cut is made after ordering: the buildings kept are the first ones of the walk, a compact cluster, and the last tile kept may be partial (DiGi.GIS.PostgreSQL#138).

A centroid that is null, has no reference or has a non-finite coordinate is stepped over; a repeated reference is kept once, at its first occurrence.

```csharp
public static System.Collections.Generic.List<System.Collections.Generic.List<string>>? SolarSolveTiles(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.Building2DCentroid?>? building2DCentroids, double tileSize, System.Nullable<int> buildingCountMax=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Solar.Query.SolarSolveTiles(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,double,System.Nullable_int_).building2DCentroids'></a>

`building2DCentroids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.PostgreSQL\.Classes\.Building2DCentroid](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.building2dcentroid 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DCentroid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The centroids of the buildings to solve\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.SolarSolveTiles(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,double,System.Nullable_int_).tileSize'></a>

`tileSize` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The edge length of a tile, in m\. Values below 1 are treated as 1\.

<a name='DiGi.GIS.PostgreSQL.Solar.Query.SolarSolveTiles(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,double,System.Nullable_int_).buildingCountMax'></a>

`buildingCountMax` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The largest number of buildings kept in all\. Null keeps every building; values below 1 are treated as 1\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The references of each tile in walk order, or null when [building2DCentroids](DiGi.GIS.PostgreSQL.Solar.md#DiGi.GIS.PostgreSQL.Solar.Query.SolarSolveTiles(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DCentroid_,double,System.Nullable_int_).building2DCentroids 'DiGi\.GIS\.PostgreSQL\.Solar\.Query\.SolarSolveTiles\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.Building2DCentroid\>, double, System\.Nullable\<int\>\)\.building2DCentroids') is null\.