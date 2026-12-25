#### [DiGi\.GIS\.PostgreSQL](DiGi.GIS.PostgreSQL.Overview.md 'DiGi\.GIS\.PostgreSQL\.Overview')

## DiGi\.GIS\.PostgreSQL Namespace
### Classes

<a name='DiGi.GIS.PostgreSQL.Convert'></a>

## Convert Class

```csharp
public static class Convert
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Convert
### Methods

<a name='DiGi.GIS.PostgreSQL.Convert.ToDiGi_TSerializableObject_(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject__)'></a>

## Convert\.ToDiGi\<TSerializableObject\>\(this IEnumerable\<ITableSerializableObject\<TSerializableObject\>\>\) Method

Converts a collection of table\-serializable objects \(database row envelopes\) to the DiGi serializable objects they wrap, skipping entries that cannot be converted\.

```csharp
public static System.Collections.Generic.List<TSerializableObject>? ToDiGi<TSerializableObject>(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject<TSerializableObject>>? tableSerializableObjects)
    where TSerializableObject : DiGi.Core.Interfaces.ISerializableObject;
```
#### Type parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToDiGi_TSerializableObject_(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject__).TSerializableObject'></a>

`TSerializableObject`

The type of the wrapped DiGi serializable object\.
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToDiGi_TSerializableObject_(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject__).tableSerializableObjects'></a>

`tableSerializableObjects` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.PostgreSQL\.Interfaces\.ITableSerializableObject&lt;](DiGi.GIS.PostgreSQL.Interfaces.md#DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject_ 'DiGi\.GIS\.PostgreSQL\.Interfaces\.ITableSerializableObject\<TSerializableObject\>')[TSerializableObject](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToDiGi_TSerializableObject_(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject__).TSerializableObject 'DiGi\.GIS\.PostgreSQL\.Convert\.ToDiGi\<TSerializableObject\>\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Interfaces\.ITableSerializableObject\<TSerializableObject\>\>\)\.TSerializableObject')[&gt;](DiGi.GIS.PostgreSQL.Interfaces.md#DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject_ 'DiGi\.GIS\.PostgreSQL\.Interfaces\.ITableSerializableObject\<TSerializableObject\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of [ITableSerializableObject&lt;TSerializableObject&gt;](DiGi.GIS.PostgreSQL.Interfaces.md#DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject_ 'DiGi\.GIS\.PostgreSQL\.Interfaces\.ITableSerializableObject\<TSerializableObject\>') instances to convert\. This value can be null\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[TSerializableObject](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToDiGi_TSerializableObject_(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject__).TSerializableObject 'DiGi\.GIS\.PostgreSQL\.Convert\.ToDiGi\<TSerializableObject\>\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Interfaces\.ITableSerializableObject\<TSerializableObject\>\>\)\.TSerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [TSerializableObject](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToDiGi_TSerializableObject_(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject__).TSerializableObject 'DiGi\.GIS\.PostgreSQL\.Convert\.ToDiGi\<TSerializableObject\>\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Interfaces\.ITableSerializableObject\<TSerializableObject\>\>\)\.TSerializableObject') instances, or null if [tableSerializableObjects](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToDiGi_TSerializableObject_(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Interfaces.ITableSerializableObject_TSerializableObject__).tableSerializableObjects 'DiGi\.GIS\.PostgreSQL\.Convert\.ToDiGi\<TSerializableObject\>\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Interfaces\.ITableSerializableObject\<TSerializableObject\>\>\)\.tableSerializableObjects') is null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.Analytical.Building.Classes.BuildingModel,System.Nullable_int_)'></a>

## Convert\.ToPostgreSQL\(this BuildingModel, Nullable\<int\>\) Method

Converts the specified analytical building model to a PostgreSQL\-compatible building model object, reading the reference from the building model parameters and taking the county identifier as an argument\.

The row carries the identifier of the <b>model</b> in `UniqueId` and the reference of the 2D building it describes in `Reference`, which is the addressing convention every referenced-object table follows - see [Building2DReferencedObject&lt;TUniqueObject&gt;](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DReferencedObject_TUniqueObject_ 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DReferencedObject\<TUniqueObject\>'). `(CountyId, Reference)` addresses everything held for the building; `UniqueId` addresses this one model within it.

A model is handed a fresh [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') whenever one is created, so a regenerated model carries a new identifier and is stored <b>beside</b> the one the building already had rather than replacing it. That is the intended behaviour of the table, and it makes replacing a building's model the caller's job: remove what the building holds, then write. It is not a reason to key the row on the reference instead - that pins the table to one row per building and discards every record after the first.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.BuildingModel? ToPostgreSQL(this DiGi.Analytical.Building.Classes.BuildingModel? buildingModel, System.Nullable<int> countyId=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.Analytical.Building.Classes.BuildingModel,System.Nullable_int_).buildingModel'></a>

`buildingModel` [DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')

The analytical building model to convert\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.Analytical.Building.Classes.BuildingModel,System.Nullable_int_).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The identifier of the county the building model belongs to, resolved by the caller from the administrative area code\.

#### Returns
[BuildingModel](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingModel 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModel')  
A [BuildingModel](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingModel 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModel') object if the provided building model is not null and carries both the [DiGi\.GIS\.Analytical\.Enums\.BuildingModelParameter\.Reference](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.analytical.enums.buildingmodelparameter.reference 'DiGi\.GIS\.Analytical\.Enums\.BuildingModelParameter\.Reference') parameter value and its own unique identifier; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.CityGML.Classes.Building,System.Nullable_int_)'></a>

## Convert\.ToPostgreSQL\(this Building, Nullable\<int\>\) Method

Converts a CityGML Building instance to a PostgreSQL\-compatible Building instance\.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.Building? ToPostgreSQL(this DiGi.CityGML.Classes.Building? building, System.Nullable<int> countyId=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.CityGML.Classes.Building,System.Nullable_int_).building'></a>

`building` [DiGi\.CityGML\.Classes\.Building](https://learn.microsoft.com/en-us/dotnet/api/digi.citygml.classes.building 'DiGi\.CityGML\.Classes\.Building')

The source CityGML building object to convert\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.CityGML.Classes.Building,System.Nullable_int_).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional county identifier associated with the building\.

#### Returns
[Building](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building 'DiGi\.GIS\.PostgreSQL\.Classes\.Building')  
A converted [Building](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building 'DiGi\.GIS\.PostgreSQL\.Classes\.Building') instance, or null if the input is null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.AdministrativeAreal2D)'></a>

## Convert\.ToPostgreSQL\(this AdministrativeAreal2D\) Method

Converts a GIS administrative areal 2D object to its PostgreSQL representation\.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D? ToPostgreSQL(this DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.AdministrativeAreal2D).administrativeAreal2D'></a>

`administrativeAreal2D` [DiGi\.GIS\.Classes\.AdministrativeAreal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.administrativeareal2d 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The source administrative areal 2D object to convert\.

#### Returns
[AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')  
The converted [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D') object, or null if the input is null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.Building2D,string)'></a>

## Convert\.ToPostgreSQL\(this Building2D, string\) Method

Converts a GIS Building2D instance to a PostgreSQL\-compatible Building2D instance\.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.Building2D? ToPostgreSQL(this DiGi.GIS.Classes.Building2D? building2D, string? code=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.Building2D,string).building2D'></a>

`building2D` [DiGi\.GIS\.Classes\.Building2D](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.building2d 'DiGi\.GIS\.Classes\.Building2D')

The source building 2D object to convert\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.Building2D,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An optional code associated with the building\.

#### Returns
[Building2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2D 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2D')  
A converted [Building2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2D 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2D') instance, or null if the input is null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.OrtoDatas,System.Nullable_int_)'></a>

## Convert\.ToPostgreSQL\(this OrtoDatas, Nullable\<int\>\) Method

Converts a GIS OrtoDatas instance to a PostgreSQL\-compatible OrtoDatas instance\.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.OrtoDatas? ToPostgreSQL(this DiGi.GIS.Classes.OrtoDatas? ortoDatas, System.Nullable<int> countyId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.OrtoDatas,System.Nullable_int_).ortoDatas'></a>

`ortoDatas` [DiGi\.GIS\.Classes\.OrtoDatas](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.ortodatas 'DiGi\.GIS\.Classes\.OrtoDatas')

The source GIS OrtoDatas object to convert\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.OrtoDatas,System.Nullable_int_).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The optional county identifier associated with the data\.

#### Returns
[OrtoDatas](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatas')  
A new PostgreSQL\-compatible [OrtoDatas](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatas') instance, or null if the input is null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.OrtoDatas,System.Nullable_int_,System.Nullable_int_)'></a>

## Convert\.ToPostgreSQL\(this OrtoDatas, Nullable\<int\>, Nullable\<int\>\) Method

Converts a GIS OrtoDatas instance to a PostgreSQL\-compatible OrtoDatas instance with a specified subdivision identifier\.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.OrtoDatas? ToPostgreSQL(this DiGi.GIS.Classes.OrtoDatas? ortoDatas, System.Nullable<int> countyId, System.Nullable<int> subdivisionId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.OrtoDatas,System.Nullable_int_,System.Nullable_int_).ortoDatas'></a>

`ortoDatas` [DiGi\.GIS\.Classes\.OrtoDatas](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.ortodatas 'DiGi\.GIS\.Classes\.OrtoDatas')

The source GIS OrtoDatas object to convert\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.OrtoDatas,System.Nullable_int_,System.Nullable_int_).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The optional county identifier associated with the data\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Classes.OrtoDatas,System.Nullable_int_,System.Nullable_int_).subdivisionId'></a>

`subdivisionId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The optional subdivision identifier associated with the data\.

#### Returns
[OrtoDatas](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatas')  
A new PostgreSQL\-compatible [OrtoDatas](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatas') instance, or null if the input is null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Interfaces.IOccupancyData)'></a>

## Convert\.ToPostgreSQL\(this IOccupancyData\) Method

Converts the specified occupancy data to a PostgreSQL\-compatible administrative areal 2D occupancy data object\.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DOccupancyData? ToPostgreSQL(this DiGi.GIS.Interfaces.IOccupancyData? occupancyData);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Interfaces.IOccupancyData).occupancyData'></a>

`occupancyData` [DiGi\.GIS\.Interfaces\.IOccupancyData](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.interfaces.ioccupancydata 'DiGi\.GIS\.Interfaces\.IOccupancyData')

The occupancy data to convert\.

#### Returns
[AdministrativeAreal2DOccupancyData](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DOccupancyData 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DOccupancyData')  
A [AdministrativeAreal2DOccupancyData](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DOccupancyData 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DOccupancyData') instance if the provided occupancy data is not null; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Interfaces.IOccupancyData,System.Nullable_int_)'></a>

## Convert\.ToPostgreSQL\(this IOccupancyData, Nullable\<int\>\) Method

Converts the specified occupancy data to a PostgreSQL\-compatible building 2D occupancy data object\.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyData? ToPostgreSQL(this DiGi.GIS.Interfaces.IOccupancyData? occupancyData, System.Nullable<int> countyId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Interfaces.IOccupancyData,System.Nullable_int_).occupancyData'></a>

`occupancyData` [DiGi\.GIS\.Interfaces\.IOccupancyData](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.interfaces.ioccupancydata 'DiGi\.GIS\.Interfaces\.IOccupancyData')

The occupancy data to convert\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Interfaces.IOccupancyData,System.Nullable_int_).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The optional county identifier associated with the occupancy data\.

#### Returns
[Building2DOccupancyData](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyData 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DOccupancyData')  
A [Building2DOccupancyData](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyData 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DOccupancyData') object if the provided occupancy data is not null; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Interfaces.IYearBuiltData,System.Nullable_int_)'></a>

## Convert\.ToPostgreSQL\(this IYearBuiltData, Nullable\<int\>\) Method

Converts the specified [DiGi\.GIS\.Interfaces\.IYearBuiltData](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.interfaces.iyearbuiltdata 'DiGi\.GIS\.Interfaces\.IYearBuiltData') instance to a [YearBuiltData](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.YearBuiltData 'DiGi\.GIS\.PostgreSQL\.Classes\.YearBuiltData') object for PostgreSQL storage\.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.YearBuiltData? ToPostgreSQL(this DiGi.GIS.Interfaces.IYearBuiltData? yearBuiltData, System.Nullable<int> countyId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Interfaces.IYearBuiltData,System.Nullable_int_).yearBuiltData'></a>

`yearBuiltData` [DiGi\.GIS\.Interfaces\.IYearBuiltData](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.interfaces.iyearbuiltdata 'DiGi\.GIS\.Interfaces\.IYearBuiltData')

The source year built data\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Interfaces.IYearBuiltData,System.Nullable_int_).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The county identifier associated with the data\.

#### Returns
[YearBuiltData](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.YearBuiltData 'DiGi\.GIS\.PostgreSQL\.Classes\.YearBuiltData')  
A [YearBuiltData](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.YearBuiltData 'DiGi\.GIS\.PostgreSQL\.Classes\.YearBuiltData') instance if [yearBuiltData](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToPostgreSQL(thisDiGi.GIS.Interfaces.IYearBuiltData,System.Nullable_int_).yearBuiltData 'DiGi\.GIS\.PostgreSQL\.Convert\.ToPostgreSQL\(this DiGi\.GIS\.Interfaces\.IYearBuiltData, System\.Nullable\<int\>\)\.yearBuiltData') is not null; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToSystem_ByteArrays(thisbyte[])'></a>

## Convert\.ToSystem\_ByteArrays\(this byte\[\]\) Method

Unpacks the `shading_factors` value of the [BuildingSolarRadiation](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingSolarRadiation 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingSolarRadiation') table into the shading factors of each surface, the inverse of [ToSystem\_Bytes\(this IEnumerable&lt;byte\[\]&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_byte[]_) 'DiGi\.GIS\.PostgreSQL\.Convert\.ToSystem\_Bytes\(this System\.Collections\.Generic\.IEnumerable\<byte\[\]\>\)')\.

```csharp
public static System.Collections.Generic.List<byte[]>? ToSystem_ByteArrays(this byte[]? bytes);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToSystem_ByteArrays(thisbyte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The packed value: a little\-endian `uint32` hour count `n`, then `n` bytes per surface\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
One array of `n` bytes per surface, in stored order, or null when [bytes](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToSystem_ByteArrays(thisbyte[]).bytes 'DiGi\.GIS\.PostgreSQL\.Convert\.ToSystem\_ByteArrays\(this byte\[\]\)\.bytes') is null, shorter than its header, has a zero hour count, or its length is not a whole number of surfaces\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_byte[]_)'></a>

## Convert\.ToSystem\_Bytes\(this IEnumerable\<byte\[\]\>\) Method

Packs the shading factors of every surface of a stored solar radiation result into the single `shading_factors` value of the [BuildingSolarRadiation](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingSolarRadiation 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingSolarRadiation') table\.

The layout is a little-endian `uint32` hour count `n`, then `n` bytes per surface in the order given (the order of the surfaces in the stored object). Keeping the count in the value makes it self-describing, so a later time step still unpacks with [ToSystem\_ByteArrays\(this byte\[\]\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToSystem_ByteArrays(thisbyte[]) 'DiGi\.GIS\.PostgreSQL\.Convert\.ToSystem\_ByteArrays\(this byte\[\]\)').

```csharp
public static byte[]? ToSystem_Bytes(this System.Collections.Generic.IEnumerable<byte[]?>? shadingFactors);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_byte[]_).shadingFactors'></a>

`shadingFactors` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The quantized shading factors of each surface, in surface order\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The packed value, or null when [shadingFactors](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_byte[]_).shadingFactors 'DiGi\.GIS\.PostgreSQL\.Convert\.ToSystem\_Bytes\(this System\.Collections\.Generic\.IEnumerable\<byte\[\]\>\)\.shadingFactors') is null or empty, an element is null or empty, or the elements differ in length\.

<a name='DiGi.GIS.PostgreSQL.Convert.ToSystem_Bytes(thisSystem.Text.Json.Nodes.JsonNode)'></a>

## Convert\.ToSystem\_Bytes\(this JsonNode\) Method

Converts the stored form of a `byte[]` member back to bytes\.

The DiGi serializer writes a `byte[]` as a JSON array of numbers (`Core.Create.JsonNode` treats it as an enumerable), so that is the shape a projection such as `v->'Bytes'` reads out of a stored object. A base64 string - the form System.Text.Json gives a `byte[]` - is accepted as well, so a row written that way decodes rather than fails. Any other shape answers null.

```csharp
public static byte[]? ToSystem_Bytes(this System.Text.Json.Nodes.JsonNode? jsonNode);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Convert.ToSystem_Bytes(thisSystem.Text.Json.Nodes.JsonNode).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode') holding the member\. This value can be null\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The bytes, or null when [jsonNode](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToSystem_Bytes(thisSystem.Text.Json.Nodes.JsonNode).jsonNode 'DiGi\.GIS\.PostgreSQL\.Convert\.ToSystem\_Bytes\(this System\.Text\.Json\.Nodes\.JsonNode\)\.jsonNode') is null, an element is not a byte, or the node is neither an array nor a base64 string\.

<a name='DiGi.GIS.PostgreSQL.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.GIS.PostgreSQL.Create.BuildingDataCoverageResultAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,System.Threading.CancellationToken)'></a>

## Create\.BuildingDataCoverageResultAsync\(this BuildingDataPostgreSQLConverter, Building2DPostgreSQLConverter, int, int, CancellationToken\) Method

Asynchronously measures what one county's building data holds against the buildings that county actually has\.

The comparison is made on references read from each side rather than by a join, because the two tables are in different databases - `building_2d` in the main one and `building_data` in the storage one.

The reads run sequentially on their own connections without fanning out per building or per subdivision: a coverage read that opened a connection per item is what exhausted the pool the last time this shape was written.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.BuildingDataCoverageResult?> BuildingDataCoverageResultAsync(this DiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter? buildingDataPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, int countyId, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.BuildingDataCoverageResultAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,System.Threading.CancellationToken).buildingDataPostgreSQLConverter'></a>

`buildingDataPostgreSQLConverter` [BuildingDataPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingDataPostgreSQLConverter')

The converter reading the building data side\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingDataCoverageResultAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter reading the building side\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingDataCoverageResultAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county to measure\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingDataCoverageResultAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\. Defaults to 600 seconds\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingDataCoverageResultAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe while waiting for the task to complete\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[BuildingDataCoverageResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingDataCoverageResult 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingDataCoverageResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the coverage, or null when either converter is missing or either side could not be read\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingShapeSampleItems(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingShapeSampleItem_,string,int,int)'></a>

## Create\.BuildingShapeSampleItems\(this IEnumerable\<BuildingShapeSampleItem\>, string, int, int\) Method

Draws a stratified building shape labelling sample from solved candidate footprints: each solver class is a stratum, so rare classes are present\.

Allocation: every class receives `min(n_class, size / classCount)`, which takes a class smaller than the equal quota whole; what the small classes leave unused is spread over the classes with footprints to spare in proportion to their spare counts (largest remainder, ties to the lower enum value). The sample holds `min(size, candidate count)` items.

The draw is deterministic for the same candidates and [seed](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.BuildingShapeSampleItems(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingShapeSampleItem_,string,int,int).seed 'DiGi\.GIS\.PostgreSQL\.Create\.BuildingShapeSampleItems\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.BuildingShapeSampleItem\>, string, int, int\)\.seed'), whatever their input order: candidates are sorted by (county id, ordinal reference) and deduplicated on that pair, each class is shuffled by one [System\.Random](https://learn.microsoft.com/en-us/dotnet/api/system.random 'System\.Random') seeded with [seed](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.BuildingShapeSampleItems(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingShapeSampleItem_,string,int,int).seed 'DiGi\.GIS\.PostgreSQL\.Create\.BuildingShapeSampleItems\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.BuildingShapeSampleItem\>, string, int, int\)\.seed') in enum order, and the selection is shuffled once more before ordinals 0…n−1 are assigned, so the labelling order does not group by class. Candidates without a reference, and those whose solver shape is [DiGi\.GIS\.Enums\.BuildingShape\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.enums.buildingshape.undefined 'DiGi\.GIS\.Enums\.BuildingShape\.Undefined'), are dropped; the candidates' own sample key and ordinal are ignored.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.Classes.BuildingShapeSampleItem>? BuildingShapeSampleItems(this System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.BuildingShapeSampleItem?>? buildingShapeSampleItems, string? sampleKey, int size, int seed);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.BuildingShapeSampleItems(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingShapeSampleItem_,string,int,int).buildingShapeSampleItems'></a>

`buildingShapeSampleItems` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.Classes\.BuildingShapeSampleItem](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingshapesampleitem 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The candidate footprints with their solver shape\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingShapeSampleItems(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingShapeSampleItem_,string,int,int).sampleKey'></a>

`sampleKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identity given to every item of the sample\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingShapeSampleItems(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingShapeSampleItem_,string,int,int).size'></a>

`size` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The requested number of items\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingShapeSampleItems(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingShapeSampleItem_,string,int,int).seed'></a>

`seed` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The seed of the draw\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.GIS\.Classes\.BuildingShapeSampleItem](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingshapesampleitem 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The sample items in labelling order, or null when the candidates are null, the key is blank or the size is not positive\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingSolarRadiationResult(thisDiGi.GIS.Classes.BuildingSolarRadiationResult,int,System.Collections.Generic.IList_byte[]_)'></a>

## Create\.BuildingSolarRadiationResult\(this BuildingSolarRadiationResult, int, IList\<byte\[\]\>\) Method

Creates a copy of a stored solar radiation result filed under the given county part and carrying the given shading factors, the two things that differ between the result a caller holds and the row the [BuildingSolarRadiation](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingSolarRadiation 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingSolarRadiation') table stores\.

A write passes the resolved county part and null factors: the `object` column holds the result without factors, which go to the packed `shading_factors` column. A read passes the factors unpacked from that column back. Every other member is copied as it is.

```csharp
public static DiGi.GIS.Classes.BuildingSolarRadiationResult? BuildingSolarRadiationResult(this DiGi.GIS.Classes.BuildingSolarRadiationResult? buildingSolarRadiationResult, int countyId, System.Collections.Generic.IList<byte[]?>? shadingFactors);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.BuildingSolarRadiationResult(thisDiGi.GIS.Classes.BuildingSolarRadiationResult,int,System.Collections.Generic.IList_byte[]_).buildingSolarRadiationResult'></a>

`buildingSolarRadiationResult` [DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')

The result to copy\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingSolarRadiationResult(thisDiGi.GIS.Classes.BuildingSolarRadiationResult,int,System.Collections.Generic.IList_byte[]_).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The county part the copy is filed under\.

<a name='DiGi.GIS.PostgreSQL.Create.BuildingSolarRadiationResult(thisDiGi.GIS.Classes.BuildingSolarRadiationResult,int,System.Collections.Generic.IList_byte[]_).shadingFactors'></a>

`shadingFactors` [System\.Collections\.Generic\.IList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ilist-1 'System\.Collections\.Generic\.IList\`1')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ilist-1 'System\.Collections\.Generic\.IList\`1')

The shading factors of each surface, in surface order, or null to remove every surface's factors\.

#### Returns
[DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')  
The copy, or null when [buildingSolarRadiationResult](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.BuildingSolarRadiationResult(thisDiGi.GIS.Classes.BuildingSolarRadiationResult,int,System.Collections.Generic.IList_byte[]_).buildingSolarRadiationResult 'DiGi\.GIS\.PostgreSQL\.Create\.BuildingSolarRadiationResult\(this DiGi\.GIS\.Classes\.BuildingSolarRadiationResult, int, System\.Collections\.Generic\.IList\<byte\[\]\>\)\.buildingSolarRadiationResult') is null or [shadingFactors](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.BuildingSolarRadiationResult(thisDiGi.GIS.Classes.BuildingSolarRadiationResult,int,System.Collections.Generic.IList_byte[]_).shadingFactors 'DiGi\.GIS\.PostgreSQL\.Create\.BuildingSolarRadiationResult\(this DiGi\.GIS\.Classes\.BuildingSolarRadiationResult, int, System\.Collections\.Generic\.IList\<byte\[\]\>\)\.shadingFactors') does not hold one entry per surface\.

<a name='DiGi.GIS.PostgreSQL.Create.ColumnAsync_ContentHash(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Create\.ColumnAsync\_ContentHash\(this NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously adds the nullable `content_hash` column to an existing table that does not have it yet\.

A column added to a partitioned parent reaches every partition, existing and future. `ALTER TABLE` takes an exclusive lock on the table even when the column is there, so the catalog is read first and the statement runs only when the column is missing. It is idempotent and joins the transaction the connection is in, if any.

```csharp
public static System.Threading.Tasks.Task<bool> ColumnAsync_ContentHash(this Npgsql.NpgsqlConnection? npgsqlConnection, string tableName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.ColumnAsync_ContentHash(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.ColumnAsync_ContentHash(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the table\.

<a name='DiGi.GIS.PostgreSQL.Create.ColumnAsync_ContentHash(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.ColumnAsync_ContentHash(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the column exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.ColumnAsync_GeometrySource(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.ColumnAsync\_GeometrySource\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously adds the nullable `geometry_source` column to `building_2d` when the table exists and does not have it yet \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#165\)\.

A column added to a partitioned parent reaches every partition, existing and future. `ALTER TABLE` takes an exclusive lock on the table even when the column is there, so the catalog is read first and the statement runs only when the column is missing. It is idempotent and joins the transaction the connection is in, if any.

```csharp
public static System.Threading.Tasks.Task<bool> ColumnAsync_GeometrySource(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.ColumnAsync_GeometrySource(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.ColumnAsync_GeometrySource(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.ColumnAsync_GeometrySource(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the statement succeeded; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.CountyFilingGeometry(thisDiGi.Geometry.Planar.Interfaces.IPolygonal2D)'></a>

## Create\.CountyFilingGeometry\(this IPolygonal2D\) Method

Converts the exterior ring of one county part to NetTopologySuite once and indexes it for filing, or returns null where the legacy [DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D\.InRange\(DiGi\.Geometry\.Planar\.Interfaces\.ISegmentable2D,System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d.inrange#digi-geometry-planar-interfaces-ipolygonal2d-inrange(digi-geometry-planar-interfaces-isegmentable2d-system-double) 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D\.InRange\(DiGi\.Geometry\.Planar\.Interfaces\.ISegmentable2D,System\.Double\)') call would not have converted it either\.

The result answers exactly what [DiGi\.Geometry\.Planar\.Classes\.Polygon2D\.InRange\(DiGi\.Geometry\.Planar\.Interfaces\.ISegmentable2D,System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygon2d.inrange#digi-geometry-planar-classes-polygon2d-inrange(digi-geometry-planar-interfaces-isegmentable2d-system-double) 'DiGi\.Geometry\.Planar\.Classes\.Polygon2D\.InRange\(DiGi\.Geometry\.Planar\.Interfaces\.ISegmentable2D,System\.Double\)') answers on its NetTopologySuite branch (see [InRange\(this CountyFilingGeometry, LinearRing, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.InRange(thisDiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry,NetTopologySuite.Geometries.LinearRing,double) 'DiGi\.GIS\.PostgreSQL\.Query\.InRange\(this DiGi\.GIS\.PostgreSQL\.Classes\.CountyFilingGeometry, NetTopologySuite\.Geometries\.LinearRing, double\)')), so it is built only where that branch is the one taken for a county of this size: a [DiGi\.Geometry\.Planar\.Classes\.Polygon2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygon2d 'DiGi\.Geometry\.Planar\.Classes\.Polygon2D') of more than 16 points whose conversion succeeds. Any other ring - a small part, another [DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D') type, a ring NetTopologySuite refuses - answers null and stays on the legacy call, which then decides exactly as before.

Thread safety: [NetTopologySuite\.Geometries\.Prepared\.PreparedPolygon](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.prepared.preparedpolygon 'NetTopologySuite\.Geometries\.Prepared\.PreparedPolygon') and [NetTopologySuite\.Operation\.Distance\.IndexedFacetDistance](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.operation.distance.indexedfacetdistance 'NetTopologySuite\.Operation\.Distance\.IndexedFacetDistance') build parts of their indexes lazily on first use (the point-in-area interval tree, the segment intersection finder). NetTopologySuite 2.6 guards those builds with locks, and this factory additionally forces every one of them here, on the run's thread, before any conversion worker starts - so the workers of DiGi.GIS.PostgreSQL#170 only read finished indexes. Every query allocates its own visitors, detectors and queues.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry? CountyFilingGeometry(this DiGi.Geometry.Planar.Interfaces.IPolygonal2D? polygonal2D);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.CountyFilingGeometry(thisDiGi.Geometry.Planar.Interfaces.IPolygonal2D).polygonal2D'></a>

`polygonal2D` [DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')

The exterior ring of the county part\.

#### Returns
[CountyFilingGeometry](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry 'DiGi\.GIS\.PostgreSQL\.Classes\.CountyFilingGeometry')  
The indexed county ring, or null when the legacy call keeps deciding for this ring\.

<a name='DiGi.GIS.PostgreSQL.Create.GISPostgreSQLConverterManager()'></a>

## Create\.GISPostgreSQLConverterManager\(\) Method

Creates a [GISPostgreSQLConverterManager](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager 'DiGi\.GIS\.PostgreSQL\.Classes\.GISPostgreSQLConverterManager') with all PostgreSQL converters registered\.
Reads connection configuration from `PostgreSQL_Main` and `PostgreSQL_Storage` files
in the executing assembly's directory\.

IMPORTANT: Every converter consumed by a GIS WebAPI controller (e.g. `BuildingController`,
`AdministrativeAreal2DController`) MUST be registered here. The WebAPI `InitializeAsync`
reads converters from the returned manager and adds them to the DI container. A missing
registration causes the controller's converter dependency to be [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'),
resulting in a 500 Internal Server Error at runtime.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager? GISPostgreSQLConverterManager();
```

#### Returns
[GISPostgreSQLConverterManager](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager 'DiGi\.GIS\.PostgreSQL\.Classes\.GISPostgreSQLConverterManager')  
A configured [GISPostgreSQLConverterManager](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager 'DiGi\.GIS\.PostgreSQL\.Classes\.GISPostgreSQLConverterManager') if successful; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Create.GISPostgreSQLConverterManager(string,string,string)'></a>

## Create\.GISPostgreSQLConverterManager\(string, string, string\) Method

Creates a [GISPostgreSQLConverterManager](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager 'DiGi\.GIS\.PostgreSQL\.Classes\.GISPostgreSQLConverterManager') with all PostgreSQL converters registered, reading the two connection configuration files from the given directory under the given names\.

The parameterless overload passes the executing assembly's directory and the production file names; a test passes its own `*_Test.conf` names, so the registration - which converter sits on Main and which on Storage - can be asserted without touching a host's database.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager? GISPostgreSQLConverterManager(string? directory, string? fileName_Main, string? fileName_Storage);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.GISPostgreSQLConverterManager(string,string,string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory holding the configuration files\.

<a name='DiGi.GIS.PostgreSQL.Create.GISPostgreSQLConverterManager(string,string,string).fileName_Main'></a>

`fileName_Main` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the Main database configuration file\.

<a name='DiGi.GIS.PostgreSQL.Create.GISPostgreSQLConverterManager(string,string,string).fileName_Storage'></a>

`fileName_Storage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the Storage database configuration file\.

#### Returns
[GISPostgreSQLConverterManager](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager 'DiGi\.GIS\.PostgreSQL\.Classes\.GISPostgreSQLConverterManager')  
A configured [GISPostgreSQLConverterManager](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager 'DiGi\.GIS\.PostgreSQL\.Classes\.GISPostgreSQLConverterManager') if successful; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Create.MergedStatisticalDataCollection(thisDiGi.GIS.Classes.StatisticalDataCollection,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalDataCollection_)'></a>

## Create\.MergedStatisticalDataCollection\(this StatisticalDataCollection, IEnumerable\<StatisticalDataCollection\>\) Method

Creates the statistical data of a municipality listed under several BDL units of one name \- a gmina that changed its type or county \- by merging its namesakes' collections into its own \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#149\)\.

BDL splits such a gmina's data between the units by when it was published: Czerwińsk nad Wisłą holds its population of 2008-2019 on the historical unit 071422520042 and of 2020-2025 and the 2021 census on the current 071422520043; Nowe Miasto the census and the population up to 2021 on the historical 071422520082 and only 2022 on on the current 071422520083. No one unit holds it all, in either direction.

A namesake is a distinct gmina, not the same one under another unit, when it holds the 2021 census while the result already does: a town and the rural gmina around it share a name (Płońsk 071422520011 and 071422520092, Bochnia, Gorlice - 143 pairs in one county, 22 more across counties), and each holds its own census. Such a namesake is skipped, so one gmina's numbers never fill another's gaps. A successor or predecessor never does: of two units of one gmina at most one holds the census.

The result starts from [statisticalDataCollection](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.MergedStatisticalDataCollection(thisDiGi.GIS.Classes.StatisticalDataCollection,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalDataCollection_).statisticalDataCollection 'DiGi\.GIS\.PostgreSQL\.Create\.MergedStatisticalDataCollection\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.StatisticalDataCollection\>\)\.statisticalDataCollection') - the unit the code names - and takes from [statisticalDataCollections\_Namesake](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.MergedStatisticalDataCollection(thisDiGi.GIS.Classes.StatisticalDataCollection,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalDataCollection_).statisticalDataCollections_Namesake 'DiGi\.GIS\.PostgreSQL\.Create\.MergedStatisticalDataCollection\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.StatisticalDataCollection\>\)\.statisticalDataCollections\_Namesake'), in order, every series it lacks, and every year of a yearly series it holds no value for. A value of 0 or NaN counts as missing, since BDL answers 0 for a year it has not published; a year all of them leave at 0 stays 0. Series are matched by name, as a collection keys them. The inputs are not changed.

```csharp
public static DiGi.GIS.Classes.StatisticalDataCollection? MergedStatisticalDataCollection(this DiGi.GIS.Classes.StatisticalDataCollection? statisticalDataCollection, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.StatisticalDataCollection?>? statisticalDataCollections_Namesake);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.MergedStatisticalDataCollection(thisDiGi.GIS.Classes.StatisticalDataCollection,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalDataCollection_).statisticalDataCollection'></a>

`statisticalDataCollection` [DiGi\.GIS\.Classes\.StatisticalDataCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticaldatacollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')

The collection of the unit the code names\. This value can be null\.

<a name='DiGi.GIS.PostgreSQL.Create.MergedStatisticalDataCollection(thisDiGi.GIS.Classes.StatisticalDataCollection,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalDataCollection_).statisticalDataCollections_Namesake'></a>

`statisticalDataCollections_Namesake` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.Classes\.StatisticalDataCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticaldatacollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collections of its namesakes \(`Query.NamesakeStatisticalUnits`\), most preferred first\. This value can be null\.

#### Returns
[DiGi\.GIS\.Classes\.StatisticalDataCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticaldatacollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')  
The merged collection, keeping the code and identity of [statisticalDataCollection](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.MergedStatisticalDataCollection(thisDiGi.GIS.Classes.StatisticalDataCollection,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.StatisticalDataCollection_).statisticalDataCollection 'DiGi\.GIS\.PostgreSQL\.Create\.MergedStatisticalDataCollection\(this DiGi\.GIS\.Classes\.StatisticalDataCollection, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.StatisticalDataCollection\>\)\.statisticalDataCollection') \(of the first namesake when that is null\); null when there is no collection at all\.

<a name='DiGi.GIS.PostgreSQL.Create.OpenBuildingMatchItem(int,string,System.Nullable_int_,string,DiGi.Geometry.Planar.Interfaces.IGeometry2D)'></a>

## Create\.OpenBuildingMatchItem\(int, string, Nullable\<int\>, string, IGeometry2D\) Method

Builds the matching's view of one footprint \(DiGi\.GIS\.PostgreSQL\#127\): converts its EPSG:2180 geometry to NetTopologySuite once, repairs it when it is invalid, and derives its area and centroid\.

A [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D') becomes a polygon with its holes; a [DiGi\.Geometry\.Planar\.Classes\.GeometryCollection2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.geometrycollection2d 'DiGi\.Geometry\.Planar\.Classes\.GeometryCollection2D') of faces (an OSM relation with several outer rings, a DBSM or Microsoft multipolygon) becomes one multipolygon, so the footprint is matched as the whole building the source describes. Converting here, once per footprint and run, is what keeps the overlay off the cost the open building import measured: a DiGi.Geometry overlay converts both shapes to NetTopologySuite on every call (DiGi.GIS.PostgreSQL#170).

An invalid geometry (a self-intersecting or self-touching ring, common in OSM traces) is repaired with [NetTopologySuite\.Geometries\.Utilities\.GeometryFixer](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.utilities.geometryfixer 'NetTopologySuite\.Geometries\.Utilities\.GeometryFixer') and flagged [Repaired](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem.Repaired 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchItem\.Repaired'), because an overlay of an invalid polygon can throw or measure nothing. A geometry that is missing, of another kind (a centroid), empty, of zero area, or whose repair is not polygonal leaves the item without a geometry: the run counts it as rejected and never as an omission or a commission.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem? OpenBuildingMatchItem(int countyId, string? key, System.Nullable<int> datasetId, string? primarySource, DiGi.Geometry.Planar.Interfaces.IGeometry2D? geometry2D);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.OpenBuildingMatchItem(int,string,System.Nullable_int_,string,DiGi.Geometry.Planar.Interfaces.IGeometry2D).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county part the footprint is filed under\.

<a name='DiGi.GIS.PostgreSQL.Create.OpenBuildingMatchItem(int,string,System.Nullable_int_,string,DiGi.Geometry.Planar.Interfaces.IGeometry2D).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the footprint within its county part: the BDOT10k `reference` or the dataset's `source_id`\.

<a name='DiGi.GIS.PostgreSQL.Create.OpenBuildingMatchItem(int,string,System.Nullable_int_,string,DiGi.Geometry.Planar.Interfaces.IGeometry2D).datasetId'></a>

`datasetId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The `building_dataset` register row of a dataset footprint, or null for a BDOT10k footprint\.

<a name='DiGi.GIS.PostgreSQL.Create.OpenBuildingMatchItem(int,string,System.Nullable_int_,string,DiGi.Geometry.Planar.Interfaces.IGeometry2D).primarySource'></a>

`primarySource` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The normalised primary source of a dataset footprint, or null for a BDOT10k footprint\.

<a name='DiGi.GIS.PostgreSQL.Create.OpenBuildingMatchItem(int,string,System.Nullable_int_,string,DiGi.Geometry.Planar.Interfaces.IGeometry2D).geometry2D'></a>

`geometry2D` [DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.igeometry2d 'DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D')

The stored footprint geometry in EPSG:2180\.

#### Returns
[OpenBuildingMatchItem](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchItem')  
The item, with a null geometry when the footprint cannot be matched, or null when the key is missing \- a footprint without a key cannot be written to the link table\.

<a name='DiGi.GIS.PostgreSQL.Create.OrtoDataAcquisitions(thisDiGi.GIS.Classes.OrtoDatas,int)'></a>

## Create\.OrtoDataAcquisitions\(this OrtoDatas, int\) Method

Builds the [OrtoDataAcquisition](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDataAcquisition 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoDataAcquisition') rows of one stored series: one per image, keyed by its requested year\.

Images without bytes are skipped. Two images of one year cannot both be a row, so the later one in the series wins, as it would on a re-fetch.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Classes.OrtoDataAcquisition>? OrtoDataAcquisitions(this DiGi.GIS.Classes.OrtoDatas? ortoDatas, int countyId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.OrtoDataAcquisitions(thisDiGi.GIS.Classes.OrtoDatas,int).ortoDatas'></a>

`ortoDatas` [DiGi\.GIS\.Classes\.OrtoDatas](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.ortodatas 'DiGi\.GIS\.Classes\.OrtoDatas')

The series, already re\-dated \([DiGi\.GIS\.Create\.OrtoDatas\(DiGi\.GIS\.Classes\.OrtoDatas,System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.OrtoSheet\},System\.Int32\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.create.ortodatas#digi-gis-create-ortodatas(digi-gis-classes-ortodatas-system-collections-generic-ienumerable{digi-gis-classes-ortosheet}-system-int32) 'DiGi\.GIS\.Create\.OrtoDatas\(DiGi\.GIS\.Classes\.OrtoDatas,System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.OrtoSheet\},System\.Int32\)')\)\.

<a name='DiGi.GIS.PostgreSQL.Create.OrtoDataAcquisitions(thisDiGi.GIS.Classes.OrtoDatas,int).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The county part the series is filed under\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoDataAcquisition](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDataAcquisition 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDataAcquisition')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The rows ordered by year, or null when the series or its reference is missing\.

<a name='DiGi.GIS.PostgreSQL.Create.PopulationDensityClass(System.Nullable_int_)'></a>

## Create\.PopulationDensityClass\(Nullable\<int\>\) Method

Gets the density class a census grid cell falls into, from the population the census counted in it \(DiGi\.GIS\.PostgreSQL\#106\)\.

The class is a property of the census value alone, never of the modelled sum: comparing a model against a classification the model itself would place is circular. A null population is [Masked](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass.Masked 'DiGi\.GIS\.PostgreSQL\.Enums\.PopulationDensityClass\.Masked') - statistical secrecy hides the value, which is not the same as the census reporting an empty cell - and a value outside every band is [Undefined](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass.Undefined 'DiGi\.GIS\.PostgreSQL\.Enums\.PopulationDensityClass\.Undefined'). The bands are the upper bounds of [PopulationDensity](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.PopulationDensity 'DiGi\.GIS\.PostgreSQL\.Constants\.PopulationDensity').

```csharp
public static DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass PopulationDensityClass(System.Nullable<int> population);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.PopulationDensityClass(System.Nullable_int_).population'></a>

`population` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The population of the cell, or null where statistical secrecy hides it\.

#### Returns
[PopulationDensityClass](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass 'DiGi\.GIS\.PostgreSQL\.Enums\.PopulationDensityClass')  
The density class of the cell\.

<a name='DiGi.GIS.PostgreSQL.Create.PopulationGridComparisonResultAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken)'></a>

## Create\.PopulationGridComparisonResultAsync\(this Building2DPostgreSQLConverter, Building2DOccupancyDataPostgreSQLConverter, PopulationGridPostgreSQLConverter, AdministrativeAreal2DPostgreSQLConverter, int, int, int, CancellationToken\) Method

Compares the modelled building occupancy of one county partition against one census year's 1 km population grid, cell by cell \(DiGi\.GIS\.PostgreSQL\#106\)\.

The compared cells are the union of two rules: the cells whose centre lies inside the county outline, and the cells holding at least one of the county's building centres. The first keeps the cells the census fills but the model does not reach - a border cell whose populated half belongs to the neighbour, or a cell of unoccupied buildings - so their modelled sum of zero stays a real error rather than a silent omission; the second keeps every cell the county's buildings actually land in, including a border cell whose centre falls outside the outline. County buildings whose centre lies in no stored cell (a masked or absent cell, or outside the grid's coverage) are counted in [BuildingOutsideCellCount](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonResult.BuildingOutsideCellCount 'DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonResult\.BuildingOutsideCellCount') instead of being dropped.

Reads run sequentially on their own connections without fanning out per building: occupancy arrives in batches of one thousand references through `Building2DReferencedObjectPostgreSQLConverter.GetItemsByReferencesAsync`, and the cell join runs in memory over the bounding-box prefiltered cells - the schema has no PostGIS, so the point-in-cell tests are C# geometry tests of the same kind [IdsByPoint2Ds\(this IDictionary&lt;int,PolygonalFace2D&gt;, IReadOnlyList&lt;Point2D&gt;, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.IdsByPoint2Ds(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,double) 'DiGi\.GIS\.PostgreSQL\.Query\.IdsByPoint2Ds\(this System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\>, System\.Collections\.Generic\.IReadOnlyList\<DiGi\.Geometry\.Planar\.Classes\.Point2D\>, double\)') makes.

Cells hidden by statistical secrecy carry no census value: they are compared as rows with a null error and a [Masked](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.PopulationDensityClass.Masked 'DiGi\.GIS\.PostgreSQL\.Enums\.PopulationDensityClass\.Masked') class, counted in [MaskedCellCount](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonResult.MaskedCellCount 'DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonResult\.MaskedCellCount') and left out of every metric. The metrics themselves are [Mae\(this IReadOnlyList&lt;PopulationGridComparisonItem&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Mae(thisSystem.Collections.Generic.IReadOnlyList_DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem_) 'DiGi\.GIS\.PostgreSQL\.Query\.Mae\(this System\.Collections\.Generic\.IReadOnlyList\<DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonItem\>\)'), [Bias\(this IReadOnlyList&lt;PopulationGridComparisonItem&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Bias(thisSystem.Collections.Generic.IReadOnlyList_DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem_) 'DiGi\.GIS\.PostgreSQL\.Query\.Bias\(this System\.Collections\.Generic\.IReadOnlyList\<DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonItem\>\)') and [R2\(this IReadOnlyList&lt;PopulationGridComparisonItem&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.R2(thisSystem.Collections.Generic.IReadOnlyList_DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem_) 'DiGi\.GIS\.PostgreSQL\.Query\.R2\(this System\.Collections\.Generic\.IReadOnlyList\<DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonItem\>\)').

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonResult?> PopulationGridComparisonResultAsync(this DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter? building2DOccupancyDataPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter? populationGridPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter, int countyId, int censusYear, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.PopulationGridComparisonResultAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter reading the building centres\.

<a name='DiGi.GIS.PostgreSQL.Create.PopulationGridComparisonResultAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).building2DOccupancyDataPostgreSQLConverter'></a>

`building2DOccupancyDataPostgreSQLConverter` [Building2DOccupancyDataPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DOccupancyDataPostgreSQLConverter')

The converter reading the stored per\-building occupancy\.

<a name='DiGi.GIS.PostgreSQL.Create.PopulationGridComparisonResultAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).populationGridPostgreSQLConverter'></a>

`populationGridPostgreSQLConverter` [PopulationGridPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridPostgreSQLConverter')

The converter reading the census grid\.

<a name='DiGi.GIS.PostgreSQL.Create.PopulationGridComparisonResultAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).administrativeAreal2DPostgreSQLConverter'></a>

`administrativeAreal2DPostgreSQLConverter` [AdministrativeAreal2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter')

The converter reading the county outline\.

<a name='DiGi.GIS.PostgreSQL.Create.PopulationGridComparisonResultAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county partition to compare \- an identifier, never a TERYT code, which names every part of a multi\-part county at once\.

<a name='DiGi.GIS.PostgreSQL.Create.PopulationGridComparisonResultAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).censusYear'></a>

`censusYear` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The census year of the grid to compare against \(for example 2021\)\.

<a name='DiGi.GIS.PostgreSQL.Create.PopulationGridComparisonResultAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\. A value of 0 disables the timeout\. Defaults to 600 seconds\.

<a name='DiGi.GIS.PostgreSQL.Create.PopulationGridComparisonResultAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.PopulationGridPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe while waiting for the task to complete\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[PopulationGridComparisonResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonResult 'DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the comparison, or null when a converter, the county outline or a table is missing, or when the county cannot be read\.

<a name='DiGi.GIS.PostgreSQL.Create.Reference(DiGi.Analytical.Building.Classes.BuildingModel,DiGi.Analytical.Building.Interfaces.IBuildingGuidObject,System.Nullable_int_)'></a>

## Create\.Reference\(BuildingModel, IBuildingGuidObject, Nullable\<int\>\) Method

Creates a reference chain for the specified building model, optionally anchored to a county administrative division and a specific building element\.

The reference chain is ordered from the root of the containment hierarchy inwards: [DiGi\.GIS\.Classes\.AdministrativeDivision](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.administrativedivision 'DiGi\.GIS\.Classes\.AdministrativeDivision') (if a county identifier is provided), [DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel') (by its [DiGi\.GIS\.Analytical\.Enums\.BuildingModelParameter\.Reference](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.analytical.enums.buildingmodelparameter.reference 'DiGi\.GIS\.Analytical\.Enums\.BuildingModelParameter\.Reference') parameter value or a [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') fallback), and the optional [DiGi\.Analytical\.Building\.Interfaces\.IBuildingGuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.interfaces.ibuildingguidobject 'DiGi\.Analytical\.Building\.Interfaces\.IBuildingGuidObject') element. If the chain contains only a single entry, that entry is returned directly instead of wrapped in a [DiGi\.Core\.Classes\.ComplexReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.complexreference 'DiGi\.Core\.Classes\.ComplexReference').

```csharp
public static DiGi.Core.Interfaces.IReference? Reference(DiGi.Analytical.Building.Classes.BuildingModel buildingModel, DiGi.Analytical.Building.Interfaces.IBuildingGuidObject? buildingGuidObject=null, System.Nullable<int> countyId=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.Reference(DiGi.Analytical.Building.Classes.BuildingModel,DiGi.Analytical.Building.Interfaces.IBuildingGuidObject,System.Nullable_int_).buildingModel'></a>

`buildingModel` [DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')

The analytical building model to create the reference for\.

<a name='DiGi.GIS.PostgreSQL.Create.Reference(DiGi.Analytical.Building.Classes.BuildingModel,DiGi.Analytical.Building.Interfaces.IBuildingGuidObject,System.Nullable_int_).buildingGuidObject'></a>

`buildingGuidObject` [DiGi\.Analytical\.Building\.Interfaces\.IBuildingGuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.interfaces.ibuildingguidobject 'DiGi\.Analytical\.Building\.Interfaces\.IBuildingGuidObject')

An optional specific building element \(e\.g\. component, space\) to include as the innermost reference in the chain\.

<a name='DiGi.GIS.PostgreSQL.Create.Reference(DiGi.Analytical.Building.Classes.BuildingModel,DiGi.Analytical.Building.Interfaces.IBuildingGuidObject,System.Nullable_int_).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional county identifier that anchors the reference to an [DiGi\.GIS\.Classes\.AdministrativeDivision](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.administrativedivision 'DiGi\.GIS\.Classes\.AdministrativeDivision') at the outermost level of the chain\.

#### Returns
[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')  
An [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference') representing the containment chain, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') if [buildingModel](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.Reference(DiGi.Analytical.Building.Classes.BuildingModel,DiGi.Analytical.Building.Interfaces.IBuildingGuidObject,System.Nullable_int_).buildingModel 'DiGi\.GIS\.PostgreSQL\.Create\.Reference\(DiGi\.Analytical\.Building\.Classes\.BuildingModel, DiGi\.Analytical\.Building\.Interfaces\.IBuildingGuidObject, System\.Nullable\<int\>\)\.buildingModel') is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AddressPoint(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_AddressPoint\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [AddressPoint](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.AddressPoint 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.AddressPoint') table and its indexes, together with the `pg_trgm` extension its search index needs\.

One row is one PRG address point. `reference_id` (the PRG local identifier) is the only unique key, so a re-import of a newer version replaces the row rather than appending one, and a point that now falls in a sibling county part moves with it. The table is therefore not partitioned: a partitioned table would have to put `county_id` into that key. `county_id` is the county <b>part</b> id, never a county code (`Coding - GIS Administrative Data.md`).

`search_text` is normalised in C# by [SearchText\(string\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.SearchText(string) 'DiGi\.GIS\.PostgreSQL\.Query\.SearchText\(string\)'), at import and at query time alike, and indexed with a GIN trigram index. `unaccent()` is not `IMMUTABLE`, so an index cannot be built on it, and a leading-wildcard `ILIKE` over it scans the whole table. Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_AddressPoint(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AddressPoint(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AddressPoint(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AddressPoint(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AdministrativeArea2D(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_AdministrativeArea2D\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the AdministrativeArea2D table in the PostgreSQL database\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_AdministrativeArea2D(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AdministrativeArea2D(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AdministrativeArea2D(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AdministrativeArea2D(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AdministrativeArea2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_AdministrativeArea2DReferencedObject\(this NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously creates the AdministrativeArea2DReferencedObject table for the specified table name\.

`reference` is what every read of this table filters on, so it carries an index of its own. `unique_id` needs none: the `UNIQUE` constraint on it is already an index, and a second one on the same column would only cost storage and write time.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_AdministrativeArea2DReferencedObject(this Npgsql.NpgsqlConnection? npgsqlConnection, string tableName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AdministrativeArea2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The PostgreSQL connection instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AdministrativeArea2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the table associated with the administrative area 2D referenced object\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AdministrativeArea2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_AdministrativeArea2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Building\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the partitioned [Building](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building 'DiGi\.GIS\.PostgreSQL\.Classes\.Building') table along with its supporting composite index, if it does not already exist\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Building(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2D(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Building2D\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the Building2D table in the PostgreSQL database\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Building2D(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2D(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The Npgsql connection instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2D(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2D(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReference(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Building2DReference\(this NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously creates the Building 2D reference table in the PostgreSQL database\.

The queue table carries four indexes: the unique `(county_id, reference)` that keeps a refresh from enqueuing duplicates, `created_at` and `(claimed_at ASC NULLS FIRST, created_at ASC)` serving the claim's ordering, and `attempts`, which serves the poison-row retirement run at the start of every claim (DiGi.GIS.PostgreSQL#145). Every statement is idempotent, so the index migrates a table created before it existed the next time any queue path runs.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Building2DReference(this Npgsql.NpgsqlConnection? npgsqlConnection, string? tableName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReference(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The PostgreSQL connection instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReference(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the table to be created for Building 2D references\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReference(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReference(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other methods as a token for cancelling the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Building2DReferencedObject\(this NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously creates the Building 2D Referenced Object table for the specified table name\.

The two constraints carry the addressing convention described on [Building2DReferencedObject&lt;TUniqueObject&gt;](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DReferencedObject_TUniqueObject_ 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DReferencedObject\<TUniqueObject\>'). `UNIQUE (county_id, unique_id)` makes one <b>stored object</b> the unit of a row, and the absence of any constraint on `(county_id, reference)` is deliberate: a building may hold several rows here, so writes append rather than replace.

Do not add a unique constraint on `(county_id, reference)` to stop the table growing on re-runs. It would reduce the table to one row per building and discard every record after the first. The plain index created on that pair is not a constraint and places no such restriction on what may be stored.

Indexes: `(county_id, reference)` is the primary access path and every read filters on it, so it carries an index. `(county_id, unique_id)` carries none of its own, because the `UNIQUE` constraint is already an index on exactly those columns in that order.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Building2DReferencedObject(this Npgsql.NpgsqlConnection? npgsqlConnection, string tableName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String') representing the name of the table to be created\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A [System\.Threading\.Tasks\.Task&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1') that represents the asynchronous operation\. The task result is a [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean') value indicating whether the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Building2DReferencedObject\_Partition\(this NpgsqlConnection, string, int, int, CancellationToken\) Method

Asynchronously creates a partition for the Building2DReferencedObject table based on the specified table name and county identifier\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Building2DReferencedObject_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, string tableName, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The PostgreSQL connection instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the parent table that is being partitioned\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The integer identifier of the county for which the partition is created\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReferencedObject_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the partition was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2D_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Building2D\_Partition\(this NpgsqlConnection, int, int, CancellationToken\) Method

Asynchronously creates a partition for the Building2D table associated with the specified county identifier\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Building2D_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2D_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The PostgreSQL connection instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2D_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The integer identifier of the county for which the partition is being created\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2D_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building2D_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the Building2D partition was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDataset(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingDataset\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [BuildingDataset](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingDataset 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingDataset') release register in the PostgreSQL database\.

One row is one release of one open building dataset, and `(dataset_key, version, download_date)` is unique under `NULLS NOT DISTINCT` so that a re-import of the same release revises its row rather than adding one (DiGi.GIS.PostgreSQL#125). The unique constraint already leads with `dataset_key`, so a second index on that column alone would only cost storage and write time. The table lives on the Storage database with the other open building tables (DiGi.GIS.PostgreSQL#168). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingDataset(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDataset(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDataset(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDataset(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetMatch(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingDatasetMatch\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates `building_dataset_match`, the link table between the open building footprints and BDOT10k, along with its supporting indexes \(DiGi\.GIS\.PostgreSQL\#127\)\.

One row is a pair of footprints joined by an overlap edge, or one omission, commission or excluded footprint, of one dataset, partitioned by the county part that owns the row's component. A footprint is named by its county part and key on each side - (`bdot_county_id`, `bdot_reference`) and (`source_county_id`, `source_id`) - because a key is unique only per county part and a `building_2d.id` is renumbered by a BDOT10k re-import. The unique key is `NULLS NOT DISTINCT`, since every single-footprint row leaves one side null.

The table lives on the Storage database beside the footprint tables it is derived from, so the open building import can delete the links of the rows it replaces in its own transaction. Two indexes serve the reads: a GiST index on the component's representative point for the box-scoped summary, and `(dataset_id, source_county_id)` for the import's cleanup of links whose dataset footprint it replaces. Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingDatasetMatch(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetMatch(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetMatch(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetMatch(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetMatch_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingDatasetMatch\_Partition\(this NpgsqlConnection, int, int, CancellationToken\) Method

Asynchronously creates the partition of `building_dataset_match` for one county part \(DiGi\.GIS\.PostgreSQL\#127\)\.

The statement also analyses a partition it has just created ([PartitionCommandText\(string, int\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.PartitionCommandText(string,int) 'DiGi\.GIS\.PostgreSQL\.Query\.PartitionCommandText\(string, int\)')).

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingDatasetMatch_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetMatch_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetMatch_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county part the partition holds; it names the partition and is its single list value\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetMatch_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetMatch_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the partition exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetPlanningMeasure(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingDatasetPlanningMeasure\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the planning measure table of the open building datasets \(`building_dataset_planning_measure`\) if it does not already exist, partitioned by county\_id \(DiGi\.GIS\.PostgreSQL\#128\)\.

One row per county part, dataset, unit and minimum area: a unit is a county part, a municipality or a grid cell, and the columns it does not use are null, so the unique constraint treats nulls as equal. Rows are replaced per dataset, county group and minimum area, never truncated, because every dataset and parameter set shares a county's partition.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingDatasetPlanningMeasure(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetPlanningMeasure(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetPlanningMeasure(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetPlanningMeasure(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result is true when the table exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetPlanningMeasure_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingDatasetPlanningMeasure\_Partition\(this NpgsqlConnection, int, int, CancellationToken\) Method

Creates the partition of `building_dataset_planning_measure` for one county part if it does not already exist\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingDatasetPlanningMeasure_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetPlanningMeasure_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetPlanningMeasure_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county part\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetPlanningMeasure_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingDatasetPlanningMeasure_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result is true when the partition exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingModel(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingModel\(this NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously creates the building model table of one detail level with its nullable `content_hash` column, and adds the column to a table that does not have it yet\.

A column added to the partitioned parent reaches every partition, existing and future. The column is added only when it is missing, because `ALTER TABLE` takes an exclusive lock on the table and every write runs this method. Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingModel(this Npgsql.NpgsqlConnection? npgsqlConnection, string tableName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingModel(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingModel(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the building model table\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingModel(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingModel(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table and the column exist afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingShapeLabel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingShapeLabel\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [BuildingShapeLabel](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingShapeLabel 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingShapeLabel') table, the manual building shape labels of the labelling samples\.

One row per sample item and interpreter, unique on `(sample_key, county_id, reference, interpreter)`, which is the conflict target of the label upsert: an interpreter's re-label replaces her or his own row, while a second interpreter keeps a parallel one. Every identity column is `NOT NULL`, so no `NULLS NOT DISTINCT` is needed. The table lives on the Main database beside [BuildingShapeSample](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingShapeSample 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingShapeSample') (DiGi.GIS.PostgreSQL#135). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingShapeLabel(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingShapeLabel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingShapeLabel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingShapeLabel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists or was created; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingShapeSample(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingShapeSample\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [BuildingShapeSample](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingShapeSample 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingShapeSample') table, the fixed, ordered building shape labelling samples\.

One row per footprint of a sample, unique on `(sample_key, county_id, reference)` (a reference is unique only within its county part) and on `(sample_key, ordinal)`, the labelling order every annotator follows; the second index also serves the next-item read. `solver_shape` is the [DiGi\.GIS\.Enums\.BuildingShape](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.enums.buildingshape 'DiGi\.GIS\.Enums\.BuildingShape') value the solver gave at sampling time. The table lives on the Main database (DiGi.GIS.PostgreSQL#135). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingShapeSample(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingShapeSample(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingShapeSample(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingShapeSample(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists or was created; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingSolarRadiation(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingSolarRadiation\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [BuildingSolarRadiation](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingSolarRadiation 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingSolarRadiation') table and its indexes, partitioned by county part\.

One row holds one building's [DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult'): the `object` column carries it with every surface's shading factors removed, and `shading_factors` carries those factors packed into one `bytea` ([ToSystem\_Bytes\(this IEnumerable&lt;byte\[\]&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_byte[]_) 'DiGi\.GIS\.PostgreSQL\.Convert\.ToSystem\_Bytes\(this System\.Collections\.Generic\.IEnumerable\<byte\[\]\>\)')), compressed with lz4. Keeping the factors out of the JSONB avoids a third more for base64 and lets lz4 collapse the night-time zeros.

The key `(county_id, building_model_id, radius, solver_version)` is unique and every column of it is NOT NULL, so `NULLS NOT DISTINCT` is not needed. The weather columns describe the stored summary and are not part of the key. `input_hash` is the hash of what the stored result was solved from, NULL when the writer brought none (DiGi.GIS.PostgreSQL#186). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingSolarRadiation(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingSolarRadiation(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingSolarRadiation(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingSolarRadiation(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingSolarRadiation_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_BuildingSolarRadiation\_Partition\(this NpgsqlConnection, int, int, CancellationToken\) Method

Asynchronously creates the partition of the [BuildingSolarRadiation](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingSolarRadiation 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingSolarRadiation') table for one county part\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_BuildingSolarRadiation_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingSolarRadiation_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingSolarRadiation_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the county part the partition holds\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingSolarRadiation_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_BuildingSolarRadiation_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the partition exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Building\_Partition\(this NpgsqlConnection, int, int, CancellationToken\) Method

Asynchronously creates a partition for the [Building](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building 'DiGi\.GIS\.PostgreSQL\.Classes\.Building') table based on the specified county identifier\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Building_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The unique identifier of the county for which the partition is being created\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Building_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the partition was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_EPWFile(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_EPWFile\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the epw\_file table in the PostgreSQL database\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_EPWFile(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_EPWFile(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_EPWFile(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_EPWFile(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_GHS_OBAT_Building(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_GHS\_OBAT\_Building\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [GHS\_OBAT\_Building](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.GHS_OBAT_Building 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.GHS\_OBAT\_Building') centroid table in the PostgreSQL database\.

One row is one GHS-OBAT centroid of one release, keyed by `overture_id` - the identifier the centroid links through to the Overture footprint - and filed under `county_id` (DiGi.GIS.PostgreSQL#125). Unlike the five footprint tables it is not partitioned: a centroid row is one small object, and the link key would otherwise have to carry the partition key to stay unique. `primary_source` is held here as in every other open building table because the acceptance criterion covers every stored row; the envelope columns are absent because a centroid's position lives inside `object`. The table lives on the Storage database with the other open building tables (DiGi.GIS.PostgreSQL#168). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_GHS_OBAT_Building(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_GHS_OBAT_Building(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_GHS_OBAT_Building(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_GHS_OBAT_Building(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OpenBuilding2D\(this NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously creates one of the five partitioned open building footprint tables \(EUBUCCO, Overture, OSM, DBSM, Microsoft\) along with its supporting indexes\.

The table name is an identifier, and an identifier cannot be a parameter - so it is resolved against the stored list in [IsOpenBuildingTableName\(string\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.IsOpenBuildingTableName(string) 'DiGi\.GIS\.PostgreSQL\.Query\.IsOpenBuildingTableName\(string\)') and rejected before any SQL is built, and only the names that survive are interpolated (DiGi.GIS.PostgreSQL#125; Coding - PostgreSQL.md section 5). The GHS-OBAT centroid table has its own shape and its own method.

One row is one footprint of one release, filed under the county part it lies in and keyed by `(dataset_id, county_id, source_id)` under a `NULLS NOT DISTINCT` index, so a source identifier that is null still collides like any other and a re-import cannot append a duplicate. The GiST box index on the parent is inherited by every partition and serves the bounding-box prefilter. Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OpenBuilding2D(this Npgsql.NpgsqlConnection? npgsqlConnection, string? tableName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The table to create; must be one of the five footprint table names\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OpenBuilding2D\_Partition\(this NpgsqlConnection, string, int, int, CancellationToken\) Method

Asynchronously creates a partition of one of the five partitioned open building footprint tables based on the specified county identifier\.

The statement also analyses a partition it has just created, so a fresh partition reports its row count from the first query on ([PartitionCommandText\(string, int\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.PartitionCommandText(string,int) 'DiGi\.GIS\.PostgreSQL\.Query\.PartitionCommandText\(string, int\)')). The table name is resolved against [IsOpenBuildingTableName\(string\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.IsOpenBuildingTableName(string) 'DiGi\.GIS\.PostgreSQL\.Query\.IsOpenBuildingTableName\(string\)') before any SQL is built.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OpenBuilding2D_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, string? tableName, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The partitioned parent table; must be one of the five footprint table names\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county the partition holds; it names the partition and is its single list value\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OpenBuilding2D_Partition(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the partition exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoArea(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrtoArea\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [OrtoArea](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoArea 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoArea') table, the full\-interpretation test area registry, with its supporting indexes\.

One row per test area, unique on `area_key`, the invariant location key of the area's bounding box. The envelope columns (`min_x` ... `max_y`, EPSG:2180, easting in X) carry the box for keyed and ranged lookup, served by the single-column indexes; `object` carries the whole [OrtoArea](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoArea 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoArea'), sampled cells included, so one read returns the area with its grid ([GetOrtoAreaAsync\(NpgsqlConnection, string, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter.GetOrtoAreaAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaPostgreSQLConverter\.GetOrtoAreaAsync\(Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)')). The table lives on the Main database, beside `building_2d` (DiGi.GIS.PostgreSQL#129). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrtoArea(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoArea(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoArea(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoArea(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists or was created; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaImage(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrtoAreaImage\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [OrtoAreaImage](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoAreaImage 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoAreaImage') table, the materialised area tiles of test areas, with its unique area\-and\-epoch key\.

One row per area and imagery epoch, unique on `(area_key, epoch_year)`, which is the conflict target of the tile upsert: a re-fetch replaces the row, never appends, and the negative rows of status 1 (no imagery) and 2 (fetch error) are stored with a null `bytes` to cache their answer. The envelope columns (`min_x` ... `max_y`, EPSG:2180, easting in X) carry the area box read back with the tile ([GetOrtoAreaImageAsync\(NpgsqlConnection, string, short, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaImagePostgreSQLConverter.GetOrtoAreaImageAsync(Npgsql.NpgsqlConnection,string,short,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaImagePostgreSQLConverter\.GetOrtoAreaImageAsync\(Npgsql\.NpgsqlConnection, string, short, int, System\.Threading\.CancellationToken\)')). The table lives on the Storage database beside `orto_datas` (DiGi.GIS.PostgreSQL#129). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrtoAreaImage(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaImage(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaImage(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaImage(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists or was created; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaLabel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrtoAreaLabel\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [OrtoAreaLabel](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoAreaLabel 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoAreaLabel') table, the interpretation labels of test areas, with its unique identity index\.

One row per (area, object identity, epoch, interpreter). The object identity is nullable - `county_id` with `reference` is the footprint identity, `object_id` the drawn-object identity, and exactly one of the two is set - so the unique index behind the label upsert is written `NULLS NOT DISTINCT`: rows that agree only in those NULLs conflict like any others, one interpreter's re-upsert revises her or his own row and a second interpreter keeps a parallel one ([UpdateAsync\(NpgsqlConnection, IEnumerable&lt;OrtoAreaLabel&gt;, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter.UpdateAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabel_,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaLabelPostgreSQLConverter\.UpdateAsync\(Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaLabel\>, int, int, System\.Threading\.CancellationToken\)')). `area_key` leads the index, so it also serves the read by area ([GetOrtoAreaLabelsAsync\(NpgsqlConnection, string, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter.GetOrtoAreaLabelsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaLabelPostgreSQLConverter\.GetOrtoAreaLabelsAsync\(Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)')). The table lives on the Main database, beside `building_2d` (DiGi.GIS.PostgreSQL#129). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrtoAreaLabel(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaLabel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaLabel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaLabel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists or was created; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaObject(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrtoAreaObject\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [OrtoAreaObject](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoAreaObject 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoAreaObject') table, the polygons drawn in test areas, with its supporting indexes\.

One row per drawn polygon, unique on `object_id`, the server-assigned identifier that stays stable across revisions. `area_key` carries the owning area and carries an index of its own, which is what the read by area runs on ([GetOrtoAreaObjectsAsync\(NpgsqlConnection, string, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter.GetOrtoAreaObjectsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaObjectPostgreSQLConverter\.GetOrtoAreaObjectsAsync\(Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)')); `cell_index` is null for a centroid outside every sampled cell; `created_at` stores the drawing moment from the object, not the moment the row was inserted; `object` carries the whole [OrtoAreaObject](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaObject 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaObject'), polygon included. The table lives on the Main database, beside `building_2d` (DiGi.GIS.PostgreSQL#129). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrtoAreaObject(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaObject(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaObject(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoAreaObject(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists or was created; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDataAcquisition(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrtoDataAcquisition\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [OrtoDataAcquisition](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDataAcquisition 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoDataAcquisition') table, partitioned by county part like [OrtoDatas](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoDatas')\.

One row per stored image: the key `(county_id, reference, year)` names the image by its building and its requested year ([DiGi\.GIS\.Classes\.OrtoData\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.ortodata.datetime 'DiGi\.GIS\.Classes\.OrtoData\.DateTime')). `acquisition_date` is null and `date_precision` is [DiGi\.GIS\.Enums\.OrtoDatePrecision\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.enums.ortodateprecision.undefined 'DiGi\.GIS\.Enums\.OrtoDatePrecision\.Undefined') when no index sheet dates the image; a missing row means the image was not backfilled yet. The table, not the members inside `orto_datas.object`, is the source of truth for the acquisition date (DiGi.GIS.PostgreSQL#123). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrtoDataAcquisition(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDataAcquisition(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDataAcquisition(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDataAcquisition(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists afterwards; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDataAcquisition_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrtoDataAcquisition\_Partition\(this NpgsqlConnection, int, int, CancellationToken\) Method

Asynchronously creates the partition of the [OrtoDataAcquisition](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDataAcquisition 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoDataAcquisition') table for one county part\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrtoDataAcquisition_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDataAcquisition_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The PostgreSQL connection instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDataAcquisition_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The county part the partition holds\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDataAcquisition_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDataAcquisition_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the partition exists afterwards; false when the connection is null\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDatas(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrtoDatas\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the OrtoDatas table in the PostgreSQL database\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrtoDatas(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDatas(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDatas(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDatas(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the OrtoDatas table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDatas_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrtoDatas\_Partition\(this NpgsqlConnection, int, int, CancellationToken\) Method

Asynchronously creates a partition for the OrtoDatas table based on the specified county identifier\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrtoDatas_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDatas_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The PostgreSQL connection instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDatas_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The unique identifier of the county for which the partition is being created\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDatas_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoDatas_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the partition was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoSheet(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrtoSheet\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [OrtoSheet](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoSheet 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoSheet') table, the orthophoto sheet index, with its supporting indexes\.

One row per sheet image, unique on `download_url`. The footprint box (`min_x` … `max_y`, EPSG:2180, easting in X) carries the spatial lookup: the schema has no PostGIS, so [GetOrtoSheetsByBoundingBoxAsync\(NpgsqlConnection, BoundingBox2D, double, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter.GetOrtoSheetsByBoundingBoxAsync(Npgsql.NpgsqlConnection,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter\.GetOrtoSheetsByBoundingBoxAsync\(Npgsql\.NpgsqlConnection, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, double, int, System\.Threading\.CancellationToken\)') prefilters on the box as one bounded range per axis, served by the `min_x` and `min_y` indexes, and the exact footprint test is made in C#. The table lives on the Storage database beside `orto_datas` (DiGi.GIS.PostgreSQL#122).

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrtoSheet(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoSheet(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoSheet(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_OrtoSheet(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table exists or was created; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_PopulationGrid(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_PopulationGrid\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the census population grid table in the PostgreSQL database\.

One row per cell of the GUS 1 km population grid of one census year (DiGi.GIS.PostgreSQL#106). `population` is null where statistical secrecy hides the cell's value - a hidden cell is never stored as zero, because a comparison reading it as zero would invent an error of exactly the modelled sum. The envelope columns (`min_x` … `max_y`, EPSG:2180, easting in X) carry the cell box for the GiST prefilter and `object` carries the whole [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D'), so a point-in-cell test runs in C# the way every other geometry read in this repository does - the schema has no PostGIS. The table lives on the Main database, beside `building_2d`, because a comparison statement reads the grid, the buildings, the occupancy and the county outline on one database (DiGi.GIS.PostgreSQL#106). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_PopulationGrid(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_PopulationGrid(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_PopulationGrid(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_PopulationGrid(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_StatisticalDataCollection(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_StatisticalDataCollection\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [StatisticalDataCollection](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.StatisticalDataCollection 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.StatisticalDataCollection') table in the PostgreSQL database\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_StatisticalDataCollection(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_StatisticalDataCollection(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_StatisticalDataCollection(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_StatisticalDataCollection(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_TerrainPoint(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_TerrainPoint\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the partitioned [TerrainPoint](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.TerrainPoint 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.TerrainPoint') table along with its supporting indexes in the PostgreSQL database\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_TerrainPoint(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_TerrainPoint(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_TerrainPoint(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_TerrainPoint(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_TerrainPoint_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_TerrainPoint\_Partition\(this NpgsqlConnection, int, int, CancellationToken\) Method

Asynchronously creates a partition for the [TerrainPoint](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.TerrainPoint 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.TerrainPoint') table based on the specified county identifier\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_TerrainPoint_Partition(this Npgsql.NpgsqlConnection? npgsqlConnection, int countyId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_TerrainPoint_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_TerrainPoint_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The integer identifier of the county for which the partition is created\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_TerrainPoint_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_TerrainPoint_Partition(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the partition was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Unit(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Unit\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the [Unit](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.Unit 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.Unit') table along with its supporting indexes in the PostgreSQL database\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Unit(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Unit(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Unit(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Create.TableAsync_Unit(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created successfully; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Create.Table_SolarRadiationContext(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,System.Collections.Generic.IList_double_,DiGi.Core.IO.Table.Classes.Table,bool)'></a>

## Create\.Table\_SolarRadiationContext\(IEnumerable\<BuildingSolarRadiationResult\>, IList\<double\>, Table, bool\) Method

Builds the urban\-context table of a set of buildings: per building, the annual irradiation of its walls by facing sector, of its roof and of the whole building for each neighbour radius, the shortfall of each radius against the isolated building, and the building's descriptors from `building_data` \(DiGi\.GIS\.PostgreSQL\#107, \#136\)\.

Irradiation is the area-weighted average over the usable surfaces of a group (a finite area greater than zero), in kWh/m² per year, as in [Update\_SolarRadiation\(this Table, IEnumerable&lt;BuildingSolarRadiationResult&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.Update_SolarRadiation(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_) 'DiGi\.GIS\.PostgreSQL\.Modify\.Update\_SolarRadiation\(this DiGi\.Core\.IO\.Table\.Classes\.Table, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\>\)'). A surface whose outward normal is steeper than 60° from the vertical (|n<sub>z</sub>| ≥ 0.5) counts as roof, any other as wall; a wall is filed under the cardinal sector of its normal's azimuth, the eight sectors of the solar radiation summary. A group with no usable surface is left empty.

The reduction of a group at radius r is `1 - E(r) / E(0)`: the share of the isolated building's irradiation (radius 0, `SolarRadiusIsolated`) its neighbours take away. It is written only when [radii](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.Table_SolarRadiationContext(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,System.Collections.Generic.IList_double_,DiGi.Core.IO.Table.Classes.Table,bool).radii 'DiGi\.GIS\.PostgreSQL\.Create\.Table\_SolarRadiationContext\(System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\>, System\.Collections\.Generic\.IList\<double\>, DiGi\.Core\.IO\.Table\.Classes\.Table, bool\)\.radii') holds 0 and both values exist.

The descriptors copied are the year built (calculated), storeys, building shape (calculated), settlement type, general function and the residential flag, and every `Radial …` ratio column the building data table carries. A building is written when the building data table holds its row and it has at least one result; with [residentialOnly](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.Table_SolarRadiationContext(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,System.Collections.Generic.IList_double_,DiGi.Core.IO.Table.Classes.Table,bool).residentialOnly 'DiGi\.GIS\.PostgreSQL\.Create\.Table\_SolarRadiationContext\(System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\>, System\.Collections\.Generic\.IList\<double\>, DiGi\.Core\.IO\.Table\.Classes\.Table, bool\)\.residentialOnly') only a building whose row says it is residential.

```csharp
public static DiGi.Core.IO.Table.Classes.Table? Table_SolarRadiationContext(System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.BuildingSolarRadiationResult?>? buildingSolarRadiationResults, System.Collections.Generic.IList<double>? radii, DiGi.Core.IO.Table.Classes.Table? table_BuildingData, bool residentialOnly);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.Table_SolarRadiationContext(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,System.Collections.Generic.IList_double_,DiGi.Core.IO.Table.Classes.Table,bool).buildingSolarRadiationResults'></a>

`buildingSolarRadiationResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The stored results, of any of [radii](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.Table_SolarRadiationContext(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,System.Collections.Generic.IList_double_,DiGi.Core.IO.Table.Classes.Table,bool).radii 'DiGi\.GIS\.PostgreSQL\.Create\.Table\_SolarRadiationContext\(System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.BuildingSolarRadiationResult\>, System\.Collections\.Generic\.IList\<double\>, DiGi\.Core\.IO\.Table\.Classes\.Table, bool\)\.radii'); the first result of a county part, reference and radius is used\.

<a name='DiGi.GIS.PostgreSQL.Create.Table_SolarRadiationContext(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,System.Collections.Generic.IList_double_,DiGi.Core.IO.Table.Classes.Table,bool).radii'></a>

`radii` [System\.Collections\.Generic\.IList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ilist-1 'System\.Collections\.Generic\.IList\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ilist-1 'System\.Collections\.Generic\.IList\`1')

The radii to write, in m, exactly as stored, in column order\.

<a name='DiGi.GIS.PostgreSQL.Create.Table_SolarRadiationContext(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,System.Collections.Generic.IList_double_,DiGi.Core.IO.Table.Classes.Table,bool).table_BuildingData'></a>

`table_BuildingData` [DiGi\.Core\.IO\.Table\.Classes\.Table](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.table 'DiGi\.Core\.IO\.Table\.Classes\.Table')

The building data rows of the buildings, keyed by county identifier and reference\.

<a name='DiGi.GIS.PostgreSQL.Create.Table_SolarRadiationContext(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_,System.Collections.Generic.IList_double_,DiGi.Core.IO.Table.Classes.Table,bool).residentialOnly'></a>

`residentialOnly` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to write only the buildings whose building data row is residential\.

#### Returns
[DiGi\.Core\.IO\.Table\.Classes\.Table](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.table 'DiGi\.Core\.IO\.Table\.Classes\.Table')  
The table, or null when an input is missing or the building data table has no county or reference column\.

<a name='DiGi.GIS.PostgreSQL.Create.TerrainPointDensityResult(int,long,double,System.Nullable_double_)'></a>

## Create\.TerrainPointDensityResult\(int, long, double, Nullable\<double\>\) Method

Works out how densely a county partition of the terrain point table is sampled and returns it as a [TerrainPointDensityResult\(int, long, double, Nullable&lt;double&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.TerrainPointDensityResult(int,long,double,System.Nullable_double_) 'DiGi\.GIS\.PostgreSQL\.Create\.TerrainPointDensityResult\(int, long, double, System\.Nullable\<double\>\)')\.

Every figure the result carries beyond the count and the area is derived here rather than by the constructor, which assigns and nothing more.

A figure that cannot be derived is left null rather than filled with a not-a-number. Strict JSON has no token for one, so a not-a-number reaching a response body is a serialization failure rather than a value a reader can act on.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.TerrainPointDensityResult? TerrainPointDensityResult(int countyId, long count, double area, System.Nullable<double> gridSize=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TerrainPointDensityResult(int,long,double,System.Nullable_double_).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county partition\.

<a name='DiGi.GIS.PostgreSQL.Create.TerrainPointDensityResult(int,long,double,System.Nullable_double_).count'></a>

`count` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of points stored for the county\.

<a name='DiGi.GIS.PostgreSQL.Create.TerrainPointDensityResult(int,long,double,System.Nullable_double_).area'></a>

`area` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The area the points were meant to cover, in square model units \- the partition's own outline as far as the county's subdivisions cover it, which is the territory a sampling run files under it\.

<a name='DiGi.GIS.PostgreSQL.Create.TerrainPointDensityResult(int,long,double,System.Nullable_double_).gridSize'></a>

`gridSize` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The spacing a sampling run used, when it is known\. Supplying it is what fills in [ExpectedDensity](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.TerrainPointDensityResult.ExpectedDensity 'DiGi\.GIS\.PostgreSQL\.Classes\.TerrainPointDensityResult\.ExpectedDensity') and [Completeness](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.TerrainPointDensityResult.Completeness 'DiGi\.GIS\.PostgreSQL\.Classes\.TerrainPointDensityResult\.Completeness')\.

#### Returns
[TerrainPointDensityResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.TerrainPointDensityResult 'DiGi\.GIS\.PostgreSQL\.Classes\.TerrainPointDensityResult')  
The [TerrainPointDensityResult\(int, long, double, Nullable&lt;double&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.TerrainPointDensityResult(int,long,double,System.Nullable_double_) 'DiGi\.GIS\.PostgreSQL\.Create\.TerrainPointDensityResult\(int, long, double, System\.Nullable\<double\>\)'), or null when the count is negative or the area is not a usable measurement\.

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken)'></a>

## Create\.TypologyAsync\(this BuildingDataPostgreSQLConverter, ColumnTypologyFilter\<Column\>, IEnumerable\<int\>, Column, TypologyItem, bool, int, int, CancellationToken\) Method

Asynchronously classifies the building data of the given county partitions into a typology tree, grouping it by the chained columns of a column typology filter\.

The partitions to read are named explicitly and never defaulted to all of them. A county identifier addresses one polygon part rather than a county - there are 406 parts for 380 counties - and the table holds tens of thousands of rows per part, so classifying the whole country is millions of rows in memory rather than a larger query. Grouping by county name rather than county identifier is what re-merges the parts of one county into a single node.

Only the columns the chain needs are projected, plus the reference and county identifier the pull adds itself. One connection is opened for the whole run and every partition is paged over it, because the overload opening its own connection would open one per page.

Each partition is read in physical order ([PullByPhysicalOrderAsync\(NpgsqlConnection, int, IEnumerable&lt;string&gt;, string, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter.PullByPhysicalOrderAsync(Npgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingDataPostgreSQLConverter\.PullByPhysicalOrderAsync\(Npgsql\.NpgsqlConnection, int, System\.Collections\.Generic\.IEnumerable\<string\>, string, int, int, System\.Threading\.CancellationToken\)')), sequentially rather than one random heap read per row in reference order. On a server older than PostgreSQL 14 the reference keyset is used instead. The whole read runs in one `REPEATABLE READ` transaction, so rows written by another session during the read neither repeat nor go missing, and the result is exactly the partitions as they were when the read began. Rows are still deduplicated on the primary key (the reference within each county part), whichever column [column\_Reference](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).column_Reference 'DiGi\.GIS\.PostgreSQL\.Create\.TypologyAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.BuildingDataPostgreSQLConverter, DiGi\.Typology\.Classes\.ColumnTypologyFilter\<DiGi\.Core\.IO\.Table\.Classes\.Column\>, System\.Collections\.Generic\.IEnumerable\<int\>, DiGi\.Core\.IO\.Table\.Classes\.Column, DiGi\.Typology\.Classes\.TypologyItem, bool, int, int, System\.Threading\.CancellationToken\)\.column\_Reference') names. The rows arrive in physical rather than reference order; the classification does not depend on row order, but the order of the references stored on a node follows it.

Rows are classified by [DiGi\.GIS\.Create\.Typology\(DiGi\.Core\.IO\.Table\.Classes\.Table,DiGi\.Typology\.Classes\.ColumnTypologyFilter\{DiGi\.Core\.IO\.Table\.Classes\.Column\},DiGi\.Core\.IO\.Table\.Classes\.Column,DiGi\.Typology\.Classes\.TypologyItem,System\.Boolean\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.create.typology#digi-gis-create-typology(digi-core-io-table-classes-table-digi-typology-classes-columntypologyfilter{digi-core-io-table-classes-column}-digi-core-io-table-classes-column-digi-typology-classes-typologyitem-system-boolean) 'DiGi\.GIS\.Create\.Typology\(DiGi\.Core\.IO\.Table\.Classes\.Table,DiGi\.Typology\.Classes\.ColumnTypologyFilter\{DiGi\.Core\.IO\.Table\.Classes\.Column\},DiGi\.Core\.IO\.Table\.Classes\.Column,DiGi\.Typology\.Classes\.TypologyItem,System\.Boolean\)'), whose remarks describe which rows a level excludes.

```csharp
public static System.Threading.Tasks.Task<DiGi.Typology.Classes.Typology?> TypologyAsync(this DiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter? buildingDataPostgreSQLConverter, DiGi.Typology.Classes.ColumnTypologyFilter<DiGi.Core.IO.Table.Classes.Column>? columnTypologyFilter, System.Collections.Generic.IEnumerable<int>? countyIds, DiGi.Core.IO.Table.Classes.Column? column_Reference=null, DiGi.Typology.Classes.TypologyItem? typologyItem_Root=null, bool includeReferences=true, int pageSize=5000, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).buildingDataPostgreSQLConverter'></a>

`buildingDataPostgreSQLConverter` [BuildingDataPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingDataPostgreSQLConverter')

The converter reading the building data\.

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).columnTypologyFilter'></a>

`columnTypologyFilter` [DiGi\.Typology\.Classes\.ColumnTypologyFilter&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfilter-1 'DiGi\.Typology\.Classes\.ColumnTypologyFilter\`1')[DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.columntypologyfilter-1 'DiGi\.Typology\.Classes\.ColumnTypologyFilter\`1')

The root of the filter chain describing the grouping levels\.

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The identifiers of the county partitions to read\. One identifier is one polygon part\.

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).column_Reference'></a>

`column_Reference` [DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')

The column identifying a row\. Defaults to the shared reference column\.

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).typologyItem_Root'></a>

`typologyItem_Root` [DiGi\.Typology\.Classes\.TypologyItem](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.typologyitem 'DiGi\.Typology\.Classes\.TypologyItem')

The item naming the root node\. When null the root is left unnamed\.

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).includeReferences'></a>

`includeReferences` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the identified references are stored on the nodes\.

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).pageSize'></a>

`pageSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of rows read per page\.

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\. A value of 0 disables the timeout\. Defaults to 600 seconds\.

<a name='DiGi.GIS.PostgreSQL.Create.TypologyAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.Typology.Classes.ColumnTypologyFilter_DiGi.Core.IO.Table.Classes.Column_,System.Collections.Generic.IEnumerable_int_,DiGi.Core.IO.Table.Classes.Column,DiGi.Typology.Classes.TypologyItem,bool,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe while waiting for the task to complete\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Typology\.Classes\.Typology](https://learn.microsoft.com/en-us/dotnet/api/digi.typology.classes.typology 'DiGi\.Typology\.Classes\.Typology')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the solved typology, or null when the converter, the chain or the partition list is missing, when a page could not be read \(including a non\-empty page without the reference column\), or when the partitions hold no rows at all\.

<a name='DiGi.GIS.PostgreSQL.Create.UnitComplianceResultAsync(thisDiGi.GIS.PostgreSQL.Classes.UnitPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken)'></a>

## Create\.UnitComplianceResultAsync\(this UnitPostgreSQLConverter, AdministrativeAreal2DPostgreSQLConverter, AdministrativeArealType, int, CancellationToken\) Method

Asynchronously evaluates the matching compliance of administrative area references of the specified type against BDL territorial units\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.UnitComplianceResult?> UnitComplianceResultAsync(this DiGi.GIS.PostgreSQL.Classes.UnitPostgreSQLConverter? unitPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType administrativeArealType, int commandTimeout=60, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Create.UnitComplianceResultAsync(thisDiGi.GIS.PostgreSQL.Classes.UnitPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).unitPostgreSQLConverter'></a>

`unitPostgreSQLConverter` [UnitPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.UnitPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.UnitPostgreSQLConverter')

The converter used to access stored BDL unit data and extract the statistical unit hierarchy\.

<a name='DiGi.GIS.PostgreSQL.Create.UnitComplianceResultAsync(thisDiGi.GIS.PostgreSQL.Classes.UnitPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).administrativeAreal2DPostgreSQLConverter'></a>

`administrativeAreal2DPostgreSQLConverter` [AdministrativeAreal2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter')

The converter used to retrieve administrative area references\.

<a name='DiGi.GIS.PostgreSQL.Create.UnitComplianceResultAsync(thisDiGi.GIS.PostgreSQL.Classes.UnitPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).administrativeArealType'></a>

`administrativeArealType` [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')

The administrative area type to evaluate\.

<a name='DiGi.GIS.PostgreSQL.Create.UnitComplianceResultAsync(thisDiGi.GIS.PostgreSQL.Classes.UnitPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for database commands\.

<a name='DiGi.GIS.PostgreSQL.Create.UnitComplianceResultAsync(thisDiGi.GIS.PostgreSQL.Classes.UnitPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[UnitComplianceResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.UnitComplianceResult 'DiGi\.GIS\.PostgreSQL\.Classes\.UnitComplianceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the [UnitComplianceResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.UnitComplianceResult 'DiGi\.GIS\.PostgreSQL\.Classes\.UnitComplianceResult') if successful; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken)'></a>

## Modify\.RefreshCountyIdsAsync\(this NpgsqlConnection, string, IEnumerable\<string\>, int, IEnumerable\<int\>, int, int, CancellationToken\) Method

Asynchronously moves the rows keyed on the given building references onto [countyId](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).countyId 'DiGi\.GIS\.PostgreSQL\.Modify\.RefreshCountyIdsAsync\(this Npgsql\.NpgsqlConnection, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Collections\.Generic\.IEnumerable\<int\>, int, int, System\.Threading\.CancellationToken\)\.countyId'), in a table partitioned by county\.

A building belongs to the county polygon part its footprint lies in, and `building_2d` is where that is recorded. Everything else keyed on a building has to follow it: every read of these tables filters on `county_id` first, so a row left under the part the building came from answers nothing, for anyone, ever again. This is the move that keeps them together, and it is meant to be called for the same references immediately after `Building2DPostgreSQLConverter.RefreshCountyIdsAsync` has moved the buildings themselves.

`county_id` is the <b>partition key</b>, so this is a row movement between partitions rather than an ordinary column update. The destination partition is created first, and the identifiers of the rows are preserved.

<b>Nothing is deleted.</b> A row cannot move onto a destination that already holds the same key, and two rows carrying one key under two different parts cannot both arrive; such a row stays where it is and its reference is not reported, so a caller comparing the result against what it passed in learns what is left to settle by hand.

<b>Only four tables are accepted</b> - `building`, `building_data`, `orto_datas` and `orto_data_acquisition` - and their key columns are named here rather than taken from the caller, so no identifier in the statement below comes from outside this method. Every one of them is checked against the columns the table actually has before it reaches the database. The tables holding referenced objects are keyed on `unique_id` instead and are moved by `Building2DReferencedObjectPostgreSQLConverter.RefreshCountyIdsAsync`; `building_2d` has its own method on its own converter.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.HashSet<string>?> RefreshCountyIdsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? tableName, System.Collections.Generic.IEnumerable<string>? references, int countyId, System.Collections.Generic.IEnumerable<int>? countyIds_Source=null, int batchSize=1000, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') used to connect to the PostgreSQL database\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The table to move rows in\. One of `building`, `building_data`, `orto_datas` or `orto_data_acquisition`; anything else is refused\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The building references known to belong to [countyId](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).countyId 'DiGi\.GIS\.PostgreSQL\.Modify\.RefreshCountyIdsAsync\(this Npgsql\.NpgsqlConnection, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Collections\.Generic\.IEnumerable\<int\>, int, int, System\.Threading\.CancellationToken\)\.countyId')\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county polygon part the rows should be held under\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).countyIds_Source'></a>

`countyIds_Source` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The parts the rows may currently sit under, normally the other parts of the same county code\. When null every part is searched, which cannot be pruned to a partition and reads the whole table\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of references sent in one statement\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshCountyIdsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,int,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe while waiting for the task to complete\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the references that had at least one row moved, an empty set when the table does not exist, or null when the connection was null, no references were given, or the table is not one of the four this handles\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshOrtoDatasAsync(thisDiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshOptions,System.IProgress_long_,System.Threading.CancellationToken)'></a>

## Modify\.RefreshOrtoDatasAsync\(this GISPostgreSQLConverterManager, PostgreSQLOrtoDatasRefreshOptions, IProgress\<long\>, CancellationToken\) Method

Asynchronously queues the orthophoto downloads the given counties are short of\.

This writes no orthophoto data of its own. Each county's building references are read, the ones already stored are dropped unless [OverrideExisting](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshOptions.OverrideExisting 'DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOrtoDatasRefreshOptions\.OverrideExisting') says otherwise, and the rest are appended to the queue the download task drains. What comes back is therefore work scheduled, not work done.

With [UpdateSubdivisionIds](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshOptions.UpdateSubdivisionIds 'DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOrtoDatasRefreshOptions\.UpdateSubdivisionIds') set, a second and unrelated thing happens first: each building's own subdivision identifier is pushed onto its stored row. A building whose subdivision has not been resolved is skipped rather than clearing the stored one.

A county that fails is logged with the exception that stopped it and stepped over, so one unreachable partition cannot cost the run the counties behind it. The counties are visited in ascending order, so a run started again covers them in the same order as the one it replaces.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshResult?> RefreshOrtoDatasAsync(this DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager? gISPostgreSQLConverterManager, DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshOptions? postgreSQLOrtoDatasRefreshOptions=null, System.IProgress<long>? progress=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshOrtoDatasAsync(thisDiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshOptions,System.IProgress_long_,System.Threading.CancellationToken).gISPostgreSQLConverterManager'></a>

`gISPostgreSQLConverterManager` [GISPostgreSQLConverterManager](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager 'DiGi\.GIS\.PostgreSQL\.Classes\.GISPostgreSQLConverterManager')

The manager used to retrieve the necessary PostgreSQL converters\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshOrtoDatasAsync(thisDiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshOptions,System.IProgress_long_,System.Threading.CancellationToken).postgreSQLOrtoDatasRefreshOptions'></a>

`postgreSQLOrtoDatasRefreshOptions` [PostgreSQLOrtoDatasRefreshOptions](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshOptions 'DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOrtoDatasRefreshOptions')

The options specifying how the orthophoto queue should be refreshed\. Null uses the defaults\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshOrtoDatasAsync(thisDiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshOptions,System.IProgress_long_,System.Threading.CancellationToken).progress'></a>

`progress` [System\.IProgress&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')

An optional progress reporter carrying the running total of references the queue has accepted\.

<a name='DiGi.GIS.PostgreSQL.Modify.RefreshOrtoDatasAsync(thisDiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshOptions,System.IProgress_long_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to observe while waiting for the task to complete\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[PostgreSQLOrtoDatasRefreshResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PostgreSQLOrtoDatasRefreshResult 'DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOrtoDatasRefreshResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result carries what the run queued and what it stepped over, or null when the run could not be attempted at all \- a converter missing, or the counties unreadable\.

<a name='DiGi.GIS.PostgreSQL.Modify.ResetIds(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D)'></a>

## Modify\.ResetIds\(this AdministrativeAreal2D\) Method

Resets the administrative identifiers of the specified administrative areal 2D object to null\.

```csharp
public static bool ResetIds(this DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D? administrativeAreal2D);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.ResetIds(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')

The administrative areal 2D object whose identifiers are to be reset\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the identifiers were successfully reset; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Modify.SetId(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D)'></a>

## Modify\.SetId\(this AdministrativeAreal2D, AdministrativeAreal2D\) Method

Sets the appropriate identifier on the destination administrative areal object based on the source's administrative areal type\.

```csharp
public static bool SetId(this DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D? administrativeAreal2D_Destination, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D? administrativeAreal2D_Source);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.SetId(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D).administrativeAreal2D_Destination'></a>

`administrativeAreal2D_Destination` [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')

The destination administrative areal object where the ID will be set\.

<a name='DiGi.GIS.PostgreSQL.Modify.SetId(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D).administrativeAreal2D_Source'></a>

`administrativeAreal2D_Source` [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')

The source administrative areal object providing the ID and type\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the ID was successfully set; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateAddressPointsAsync\(this AddressPointPostgreSQLConverter, Building2DPostgreSQLConverter, AdministrativeAreal2DPostgreSQLConverter, IEnumerable\<AddressPoint\>, IEnumerable\<int\>, double, bool, int, int, CancellationToken\) Method

Imports the PRG address points of one county into `address_point`: assigns every point to the county part it lies in, matches the points of each part to that part's `building_2d` footprints with [DiGi\.GIS\.Create\.AddressPointMatchResult\(System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.AddressPoint\},System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.Building2D\},System\.Double,System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.create.addresspointmatchresult#digi-gis-create-addresspointmatchresult(system-collections-generic-ienumerable{digi-gis-classes-addresspoint}-system-collections-generic-ienumerable{digi-gis-classes-building2d}-system-double-system-double) 'DiGi\.GIS\.Create\.AddressPointMatchResult\(System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.AddressPoint\},System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.Building2D\},System\.Double,System\.Double\)'), and stores the matches\.

[countyIds](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).countyIds 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateAddressPointsAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.AddressPointPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<int\>, double, bool, int, int, System\.Threading\.CancellationToken\)\.countyIds') are county part ids, normally every polygon part of one county, never a county code: 18 counties have disconnected territory stored as one row per part (`Coding - GIS Administrative Data.md`). A point is assigned to the part whose face contains it ([IdsByPoint2Ds\(this IDictionary&lt;int,PolygonalFace2D&gt;, IReadOnlyList&lt;Point2D&gt;, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.IdsByPoint2Ds(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,double) 'DiGi\.GIS\.PostgreSQL\.Query\.IdsByPoint2Ds\(this System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\>, System\.Collections\.Generic\.IReadOnlyList\<DiGi\.Geometry\.Planar\.Classes\.Point2D\>, double\)'), lowest id on overlap); a point in none of the parts is, when [retryOutside](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).retryOutside 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateAddressPointsAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.AddressPointPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<int\>, double, bool, int, int, System\.Threading\.CancellationToken\)\.retryOutside') is true, retried against the parts of other counties containing it and filed under the part it lies in ([Rescued](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AddressPointUpdateResult.Rescued 'DiGi\.GIS\.PostgreSQL\.Classes\.AddressPointUpdateResult\.Rescued')), because the commune code of a point can name a county whose boundary differs from the BDOT10k polygon its building is filed under (DiGi.GIS.PostgreSQL#109); only a point in no county part is counted as outside and not written, and so is a rescued point that matches no building of the part it lies in ([DiGi\.GIS\.Enums\.AddressPointMatchType\.Unmatched](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.enums.addresspointmatchtype.unmatched 'DiGi\.GIS\.Enums\.AddressPointMatchType\.Unmatched')), because a point of that kind is a PRG coordinate error far from its commune rather than a boundary mismatch (DiGi.GIS.PostgreSQL#118).

Known limit: a point is matched only against the buildings of its own part, so a point within [maxDistance](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).maxDistance 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateAddressPointsAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.AddressPointPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<int\>, double, bool, int, int, System\.Threading\.CancellationToken\)\.maxDistance') of a building filed under a sibling part, across the part boundary, is matched to its own part's nearest building or left unmatched.

Known limit: PRG places many points on a plot, road or verge rather than on a building, so a share of every county stays [DiGi\.GIS\.Enums\.AddressPointMatchType\.Unmatched](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.enums.addresspointmatchtype.unmatched 'DiGi\.GIS\.Enums\.AddressPointMatchType\.Unmatched') (8.5 % nationally, 5 % to 11.5 % per voivodeship, up to 36 % in a few counties; DiGi.GIS.PostgreSQL#111, #113). In the sampled worst counties the far points lie on empty plots, fields or roads, or 25 m to 60 m from a mapped building; BDOT10k coverage did not explain them, and it is not reported upstream. The 10 m [maxDistance](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).maxDistance 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateAddressPointsAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.AddressPointPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<int\>, double, bool, int, int, System\.Threading\.CancellationToken\)\.maxDistance') is kept (a larger value risks matching a neighbour's building in towns, DiGi.GIS.PostgreSQL#114).

Known limit: the import stores only what the PRG release holds. The 21.10.2026 release has 102 address points inside m. Konin (3062) for 13 574 buildings, and GUGiK's own geocoder finds no Konin street address either, so the city has almost no address points until a later release carries them (DiGi.GIS.PostgreSQL.UI#35). A county whose coverage is far below its neighbours' should be checked against the source file before the import is suspected.

Re-running an import replaces each point's row unless the stored PRG version is newer ([UpdateAsync\(NpgsqlConnection, int, IEnumerable&lt;AddressPointMatch&gt;, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter.UpdateAsync(Npgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPointMatch_,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.AddressPointPostgreSQLConverter\.UpdateAsync\(Npgsql\.NpgsqlConnection, int, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPointMatch\>, int, int, System\.Threading\.CancellationToken\)')). All three converters read and write the Main database.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.AddressPointUpdateResult?> UpdateAddressPointsAsync(this DiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter? addressPointPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.AddressPoint?>? addressPoints, System.Collections.Generic.IEnumerable<int>? countyIds, double maxDistance=10.0, bool retryOutside=true, int batchSize=1000, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).addressPointPostgreSQLConverter'></a>

`addressPointPostgreSQLConverter` [AddressPointPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.AddressPointPostgreSQLConverter')

The converter of the address point table\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter the building footprints of each part are read through\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).administrativeAreal2DPostgreSQLConverter'></a>

`administrativeAreal2DPostgreSQLConverter` [AdministrativeAreal2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter')

The converter the county part polygons are read through\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).addressPoints'></a>

`addressPoints` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.Classes\.AddressPoint](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.addresspoint 'DiGi\.GIS\.Classes\.AddressPoint')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The address points of the county\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county part ids of the county\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).maxDistance'></a>

`maxDistance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance, in m, within which a point outside every footprint is assigned to the nearest one\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).retryOutside'></a>

`retryOutside` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to retry a point that lies in none of [countyIds](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).countyIds 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateAddressPointsAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.AddressPointPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.AddressPoint\>, System\.Collections\.Generic\.IEnumerable\<int\>, double, bool, int, int, System\.Threading\.CancellationToken\)\.countyIds') against the county parts of other counties that contain it; false to count it as outside\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of rows written per statement\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateAddressPointsAsync(thisDiGi.GIS.PostgreSQL.Classes.AddressPointPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,System.Collections.Generic.IEnumerable_int_,double,bool,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to observe\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[AddressPointUpdateResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AddressPointUpdateResult 'DiGi\.GIS\.PostgreSQL\.Classes\.AddressPointUpdateResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result counts the points by outcome and the rows written, or is null when a converter, the points or the parts are missing, the parts have no readable polygon, or a read or the write could not run\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateBuildingDataYearBuiltAsync\(this BuildingDataPostgreSQLConverter, YearBuiltDataPostgreSQLConverter, Building2DPostgreSQLConverter, IEnumerable\<int\>, IEnumerable\<string\>, int, int, CancellationToken\) Method

Recomputes the three derived year built columns of `building_data` \- predicted, user and calculated \- from the stored year built history of explicit county parts, writing NULL where the history no longer holds a value\.

The columns are derived, so after a prediction run or a user entry is removed they are stale until something derives them again. The building data run cannot clear them: it emits no row for a building with no value left. This names every building in scope through `IO.Modify.Update_Building2D_YearBuilt`'s references parameter instead, so a building whose history is now empty is written with three unset cells and `PushAsync` stores NULL in each.

The buildings in scope are [references](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).references 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateBuildingDataYearBuiltAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.BuildingDataPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.YearBuiltDataPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Collections\.Generic\.IEnumerable\<string\>, int, int, System\.Threading\.CancellationToken\)\.references'), or, when it is null, every building holding a `year_built_data` row or a `building_data` row under the parts. The history is read from the main database and the rows from the storage one - no join crosses them. Each building is written under the part its `building_data` row is filed under; one with no such row is resolved through `building_2d` and written only when its history holds a value, so a recompute never adds empty rows.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.BuildingDataYearBuiltUpdateResult?> UpdateBuildingDataYearBuiltAsync(this DiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter? buildingDataPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter? yearBuiltDataPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, System.Collections.Generic.IEnumerable<int>? countyIds, System.Collections.Generic.IEnumerable<string>? references, int batchSize=1000, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).buildingDataPostgreSQLConverter'></a>

`buildingDataPostgreSQLConverter` [BuildingDataPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingDataPostgreSQLConverter')

The converter of the building data table, in the storage database\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).yearBuiltDataPostgreSQLConverter'></a>

`yearBuiltDataPostgreSQLConverter` [YearBuiltDataPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.YearBuiltDataPostgreSQLConverter')

The converter of the stored year built history, in the main database\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter used to resolve the part of a building that holds no building data row yet\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county parts in scope\. Normally every polygon part of one county\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The references of the buildings to recompute, or null for every building of the parts\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of references read per statement and rows written per batch\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateBuildingDataYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.BuildingDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to observe\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[BuildingDataYearBuiltUpdateResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingDataYearBuiltUpdateResult 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingDataYearBuiltUpdateResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result counts the buildings considered, written with a value and cleared, or is null when a converter or the parts are missing, or a read or the write could not run\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateIds(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D)'></a>

## Modify\.UpdateIds\(this AdministrativeAreal2D, AdministrativeAreal2D\) Method

Updates the identification properties of the destination administrative areal object using values from the source object\.

```csharp
public static bool UpdateIds(this DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D? administrativeAreal2D_Destination, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D? administrativeAreal2D_Source);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateIds(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D).administrativeAreal2D_Destination'></a>

`administrativeAreal2D_Destination` [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')

The destination AdministrativeAreal2D object to be updated\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateIds(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D).administrativeAreal2D_Source'></a>

`administrativeAreal2D_Source` [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')

The source AdministrativeAreal2D object containing the new identification values\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the IDs were successfully updated; otherwise, false if either the destination or source object is null\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateIds(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_,double)'></a>

## Modify\.UpdateIds\(this AdministrativeAreal2D, IEnumerable\<AdministrativeAreal2D\>, double\) Method

Finds the parent of the destination administrative areal object among the given sources by geometry, and updates its identification properties from that parent\.

The sources are expected to be one administrative level, and all of it - the search is by geometry, not by an existing identifier. A source is chosen by containment of a sample point taken from the destination (its bounding box centroid, falling back to an internal point of its polygon); where several sources contain that point, the smallest of them wins as the most specific.

When no source contains the point, the destination is assigned to the source covering the <b>majority of its own area</b> instead. The BDOT10k settlement layer (`OT_ADMS_A`) and the administrative-division layer (`OT_ADJA_A`) are digitised independently, so a handful of settlements sit just outside every municipality polygon and their sample point lands in a gap. Requiring a majority - rather than any overlap - leaves a destination whose level genuinely holds no parent unassigned, so the caller can search the next level up instead of filing it under a neighbour it merely shares a border with. Full account: https://github.com/DiGi-Organization/DiGi.GIS.PostgreSQL/issues/14.

```csharp
public static bool UpdateIds(this DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D? administrativeAreal2D_Destination, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D>? administrativeAreal2Ds_Source, double tolerance=0.001);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateIds(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_,double).administrativeAreal2D_Destination'></a>

`administrativeAreal2D_Destination` [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')

The destination AdministrativeAreal2D object to be updated\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateIds(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_,double).administrativeAreal2Ds_Source'></a>

`administrativeAreal2Ds_Source` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The candidate source AdministrativeAreal2D objects, one administrative level, to be searched for a parent\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateIds(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used by the containment checks\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if a parent was found and the IDs were updated; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateOrtoDatasAcquisitionAsync\(this OrtoDatasPostgreSQLConverter, OrtoSheetPostgreSQLConverter, IEnumerable\<int\>, int, int, int, int, int, CancellationToken\) Method

Backfills the acquisition date, sheet and content hash of every stored image of the given county parts from the orthophoto sheet index \(`orto_sheet`\), DiGi\.GIS\#18\.

Per county part: the sheets covering the box of its stored series are read once ([GetOrtoSheetsByBoundingBoxAsync\(NpgsqlConnection, BoundingBox2D, double, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter.GetOrtoSheetsByBoundingBoxAsync(Npgsql.NpgsqlConnection,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter\.GetOrtoSheetsByBoundingBoxAsync\(Npgsql\.NpgsqlConnection, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, double, int, System\.Threading\.CancellationToken\)')) and bucketed into a grid of 1 km cells, a one-pass index built for this walk only. Every series is then re-dated against the sheets of the cell of its first image's centre ([DiGi\.GIS\.Create\.OrtoDatas\(DiGi\.GIS\.Classes\.OrtoDatas,System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.OrtoSheet\},System\.Int32\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.create.ortodatas#digi-gis-create-ortodatas(digi-gis-classes-ortodatas-system-collections-generic-ienumerable{digi-gis-classes-ortosheet}-system-int32) 'DiGi\.GIS\.Create\.OrtoDatas\(DiGi\.GIS\.Classes\.OrtoDatas,System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.OrtoSheet\},System\.Int32\)')), so one image is tested against a few dozen sheets, not every sheet of the part.

The partition is walked in physical order ([PullByPhysicalOrderAsync\(NpgsqlConnection, int, string, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter.PullByPhysicalOrderAsync(Npgsql.NpgsqlConnection,int,string,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.PullByPhysicalOrderAsync\(Npgsql\.NpgsqlConnection, int, string, int, int, System\.Threading\.CancellationToken\)')), and the dates are written to [OrtoDataAcquisition](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoDataAcquisition 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoDataAcquisition'), one row per image ([UpdateOrtoDataAcquisitionsAsync\(NpgsqlConnection, int, IEnumerable&lt;OrtoDataAcquisition&gt;, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter.UpdateOrtoDataAcquisitionsAsync(Npgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OrtoDataAcquisition_,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.UpdateOrtoDataAcquisitionsAsync\(Npgsql\.NpgsqlConnection, int, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDataAcquisition\>, int, int, System\.Threading\.CancellationToken\)')); `orto_datas` is only read. Nothing therefore moves ahead of the walk and every row is read once - the id check below is a guard, not a skip (DiGi.GIS.PostgreSQL#123: rewriting `object` cost about 0.5 MB per row, bloated the partition and read every rewritten row twice). A row whose acquisition rows already say the same is not written, so a re-run writes nothing. The walk and the writes use two connections to the Storage database, which holds all three tables.

Series rewritten by the first backfill (DiGi.GIS.PostgreSQL.UI#37, county part 55417) keep the acquisition members inside `object`; they are harmless and ignored, and the side table is the source of truth.

A page the server cannot read because a stored series is unreadable (`XX001`/`XX002`, [IsDataCorrupted\(this Exception\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.IsDataCorrupted(thisSystem.Exception) 'DiGi\.GIS\.PostgreSQL\.Query\.IsDataCorrupted\(this System\.Exception\)')) does not end the walk (DiGi.GIS.PostgreSQL#178): the page is read again up to [retryCount](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).retryCount 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateOrtoDatasAcquisitionAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<int\>, int, int, int, int, int, System\.Threading\.CancellationToken\)\.retryCount') times, [retryDelay](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).retryDelay 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateOrtoDatasAcquisitionAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<int\>, int, int, int, int, int, System\.Threading\.CancellationToken\)\.retryDelay') milliseconds times the attempt number apart, because such faults have been transient in production (a flaky read path, not damage on disk). Npgsql breaks the read connection on such an error, so it is reopened before every further read. When it still fails, the page's ids and references are listed without the series ([PullReferencesByPhysicalOrderAsync\(NpgsqlConnection, int, string, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter.PullReferencesByPhysicalOrderAsync(Npgsql.NpgsqlConnection,int,string,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.PullReferencesByPhysicalOrderAsync\(Npgsql\.NpgsqlConnection, int, string, int, int, System\.Threading\.CancellationToken\)')) and each row is read on its own ([GetOrtoDatasByIdAsync\(NpgsqlConnection, int, long, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter.GetOrtoDatasByIdAsync(Npgsql.NpgsqlConnection,int,long,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.GetOrtoDatasByIdAsync\(Npgsql\.NpgsqlConnection, int, long, int, System\.Threading\.CancellationToken\)')); a row that still cannot be read is logged at warning level with its county part, id, reference and the server's message, counted in [Skipped](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasAcquisitionUpdateResult.Skipped 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasAcquisitionUpdateResult\.Skipped'), and the walk goes on. Any other error - a lost connection, a timeout, an unreadable heap page that stops the listing itself - still ends the call as before.

[countyIds](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).countyIds 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateOrtoDatasAcquisitionAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<int\>, int, int, int, int, int, System\.Threading\.CancellationToken\)\.countyIds') are county part ids: rows are re-dated where they are filed and never move (`Coding - GIS Administrative Data.md`). Import the sheet index first ([UpdateOrtoSheetsAsync\(this OrtoSheetPostgreSQLConverter, HttpClient, IEnumerable&lt;int&gt;, int, int, TimeSpan, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Modify\.UpdateOrtoSheetsAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter, System\.Net\.Http\.HttpClient, System\.Collections\.Generic\.IEnumerable\<int\>, int, int, System\.TimeSpan, int, int, System\.Threading\.CancellationToken\)')): without it every image is recorded as undated.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.OrtoDatasAcquisitionUpdateResult?> UpdateOrtoDatasAcquisitionAsync(this DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter? ortoDatasPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter? ortoSheetPostgreSQLConverter, System.Collections.Generic.IEnumerable<int>? countyIds, int lastYear, int pageSize=100, int commandTimeout=300, int retryCount=3, int retryDelay=1000, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).ortoDatasPostgreSQLConverter'></a>

`ortoDatasPostgreSQLConverter` [OrtoDatasPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter')

The converter of the `orto_datas` table\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).ortoSheetPostgreSQLConverter'></a>

`ortoSheetPostgreSQLConverter` [OrtoSheetPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter')

The converter of the `orto_sheet` table\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county part ids to walk\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).lastYear'></a>

`lastYear` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last year requested when the series were fetched \(`OrtoDatasOptions.Years`\)\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).pageSize'></a>

`pageSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of rows read per page; a stored series is several hundred kilobytes\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).retryCount'></a>

`retryCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many times a page whose series cannot be read is read again before its rows are read one by one\. Zero goes straight to the rows\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).retryDelay'></a>

`retryDelay` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The delay in milliseconds before the first re\-read; the n\-th re\-read waits n times as long\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoDatasAcquisitionAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to observe\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatasAcquisitionUpdateResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasAcquisitionUpdateResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasAcquisitionUpdateResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result counts the rows and images, with [Changed](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasAcquisitionUpdateResult.Changed 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasAcquisitionUpdateResult\.Changed') the rows whose acquisition rows were inserted or changed and [Skipped](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasAcquisitionUpdateResult.Skipped 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasAcquisitionUpdateResult\.Skipped') the rows whose series could not be read, or is null when a converter or the county parts are missing, a connection cannot be opened, a table cannot be created, or a read or write cannot run\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateOrtoSheetsAsync\(this OrtoSheetPostgreSQLConverter, HttpClient, IEnumerable\<int\>, int, int, TimeSpan, int, int, CancellationToken\) Method

Imports the GUGiK orthophoto sheet index into `orto_sheet`, one index year \(`SkorowidzOrtofomapy<year>`\) after another\.

Each year is counted ([DiGi\.GIS\.Query\.OrtoSheetCountAsync\(System\.Net\.Http\.HttpClient,System\.String,DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D,System\.Int32,System\.TimeSpan,System\.Threading\.CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.query.ortosheetcountasync#digi-gis-query-ortosheetcountasync(system-net-http-httpclient-system-string-digi-geometry-planar-classes-boundingbox2d-system-int32-system-timespan-system-threading-cancellationtoken) 'DiGi\.GIS\.Query\.OrtoSheetCountAsync\(System\.Net\.Http\.HttpClient,System\.String,DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D,System\.Int32,System\.TimeSpan,System\.Threading\.CancellationToken\)')), read in full ([DiGi\.GIS\.Query\.OrtoSheetsAsync\(System\.Net\.Http\.HttpClient,System\.String,DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D,System\.Int32,System\.Int32,System\.TimeSpan,System\.Nullable\{System\.DateTimeOffset\},System\.Threading\.CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.query.ortosheetsasync#digi-gis-query-ortosheetsasync(system-net-http-httpclient-system-string-digi-geometry-planar-classes-boundingbox2d-system-int32-system-int32-system-timespan-system-nullable{system-datetimeoffset}-system-threading-cancellationtoken) 'DiGi\.GIS\.Query\.OrtoSheetsAsync\(System\.Net\.Http\.HttpClient,System\.String,DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D,System\.Int32,System\.Int32,System\.TimeSpan,System\.Nullable\{System\.DateTimeOffset\},System\.Threading\.CancellationToken\)')), reduced to the canonical row of each duplicate group within the year ([DiGi\.GIS\.Query\.OrtoSheetDuplicateGroups\(System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.OrtoSheet\}\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.query.ortosheetduplicategroups#digi-gis-query-ortosheetduplicategroups(system-collections-generic-ienumerable{digi-gis-classes-ortosheet}) 'DiGi\.GIS\.Query\.OrtoSheetDuplicateGroups\(System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.OrtoSheet\}\)')), and stored ([UpdateAsync\(NpgsqlConnection, IEnumerable&lt;OrtoSheet&gt;, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter.UpdateAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.OrtoSheet_,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter\.UpdateAsync\(Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.OrtoSheet\>, int, int, System\.Threading\.CancellationToken\)')). Duplicates across years are removed by the table itself: it is unique on the download file and keeps the earliest listing. Only re-registrations of one image under different files in different years survive (324 groups in the national index of 2026-11-03); they carry the same date and do not change any acquisition date.

A year the service answers no count for is recorded as missing and skipped; a year whose rows read differ from its count, or cannot be read, is recorded as mismatched, and what was read is stored. Re-running the import refreshes every row. One year at a time keeps memory to one year's rows (124 074 in 2015, the largest); a caller reporting progress calls it once per year. The converter reads and writes the Storage database.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.OrtoSheetUpdateResult?> UpdateOrtoSheetsAsync(this DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter? ortoSheetPostgreSQLConverter, System.Net.Http.HttpClient? httpClient, System.Collections.Generic.IEnumerable<int>? years, int pageSize, int retryCount, System.TimeSpan retryDelay, int batchSize=1000, int commandTimeout=120, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken).ortoSheetPostgreSQLConverter'></a>

`ortoSheetPostgreSQLConverter` [OrtoSheetPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter')

The converter of the sheet table\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client the index service is read with\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken).years'></a>

`years` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The index years to import\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken).pageSize'></a>

`pageSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of rows per WFS page\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken).retryCount'></a>

`retryCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of times a transient failure is retried\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken).retryDelay'></a>

`retryDelay` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The delay before the first retry\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of rows written per statement\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Modify.UpdateOrtoSheetsAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter,System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_int_,int,int,System.TimeSpan,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to observe\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoSheetUpdateResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoSheetUpdateResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetUpdateResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result counts the years and rows, or is null when the converter, the client or the years are missing, or a write could not run\.

<a name='DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_)'></a>

## Modify\.Update\_ExternalComponentsArea\(this Table, IEnumerable\<BuildingModel\>\) Method

Classifies the components of the stored [DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')s into the 35 “External Components Area” columns of the given table, keyed by county identifier and reference\.

A wall is filed under the sector of its outward normal’s azimuth, a roof under its tilt band (flat below 5°, then [5°, 20°], (20°, 45°] and above 45°) crossed with the same sectors, and a floor under the floor column; the total column is the sum of the 34 breakdowns. A building that arrives with a stored model gets a row in which every empty bucket is 0, so a zero row and an absent row stay distinguishable.

The wall outward and roof upward normals are the normals of the faces of the model’s external envelope, built by [DiGi\.Analytical\.Building\.Classes\.BuildingModel\.GetExternalShell\(System\.Nullable\{DiGi\.Geometry\.Core\.Enums\.Side\},System\.Nullable\{DiGi\.Geometry\.Core\.Enums\.Orientation\},System\.Nullable\{DiGi\.Geometry\.Core\.Enums\.Orientation\},System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel.getexternalshell#digi-analytical-building-classes-buildingmodel-getexternalshell(system-nullable{digi-geometry-core-enums-side}-system-nullable{digi-geometry-core-enums-orientation}-system-nullable{digi-geometry-core-enums-orientation}-system-double) 'DiGi\.Analytical\.Building\.Classes\.BuildingModel\.GetExternalShell\(System\.Nullable\{DiGi\.Geometry\.Core\.Enums\.Side\},System\.Nullable\{DiGi\.Geometry\.Core\.Enums\.Orientation\},System\.Nullable\{DiGi\.Geometry\.Core\.Enums\.Orientation\},System\.Double\)') with [DiGi\.Geometry\.Core\.Enums\.Side\.External](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.core.enums.side.external 'DiGi\.Geometry\.Core\.Enums\.Side\.External'), so each face direction is resolved once over the envelope instead of being guessed from the component’s stored geometry. That method states the selection rule for every consumer: a component bounding exactly one space is external, one bounding two is an internal partition, one bounding none is part of no envelope. Every envelope face carries the [DiGi\.Core\.Interfaces\.IUniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniquereference 'DiGi\.Core\.Interfaces\.IUniqueReference') of the component it was built from, which is how a face is matched back to its component; a component the envelope carries is classified from its face, one it does not carry is excluded from the external area and counted in the result when it bounds two spaces, and is a defect in the model’s space structure otherwise - a component bounding one space that the envelope still leaves out has no polygonal face.

A model that carries components but no envelope at all - fewer than the four external faces a closed solid needs, typically a sliver footprint with walls and no roof or floor - is degenerate: nothing gives its components an outward normal, so it gets no row and its reference is listed in [DegenerateReferences](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.ExternalComponentsAreaResult.DegenerateReferences 'DiGi\.GIS\.PostgreSQL\.Classes\.ExternalComponentsAreaResult\.DegenerateReferences'). A model refused as a defect gets no row either and is listed with its reason in [FailedReferences](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.ExternalComponentsAreaResult.FailedReferences 'DiGi\.GIS\.PostgreSQL\.Classes\.ExternalComponentsAreaResult\.FailedReferences'); neither stops the classification of the other models, and neither leaves a partial row, because a row is only built once its model is classified.

The finest tolerance at which the envelope edge-pairs into a closed surface is recorded beside the areas - the closing tolerance column, null when the envelope closes at no rung of the ladder 1e-6 to 0.2 m or the model carries no external components. Ray parity is sound only for a closed face set, so a null closing tolerance is the signal that the row’s sector and tilt values may rest on an arbitrary face side; such a model is counted in the result, not failed.

The calculated height of the building is recorded beside the areas - the Z extent (max Z minus min Z) of the rehydrated model's bounding box, in meters (DiGi-Organization/DiGi.GIS.IO#20). It is null, and the cell left unset rather than written as 0, when the model carries no component geometry. It follows the row: a degenerate or refused model gets no row, so no height.

A component the method cannot classify - a wall whose normal is vertical, so its azimuth is undefined - is skipped and counted in the result.

A reference can arrive several times (several stored versions of the model); the first record of a given county and reference is the one that is written and the rest are stepped over, so the collection has to reach this method in the caller’s order of preference - the converter returns the newest record first.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.ExternalComponentsAreaResult Update_ExternalComponentsArea(this DiGi.Core.IO.Table.Classes.Table? table, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.BuildingModel>? buildingModels);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_).table'></a>

`table` [DiGi\.Core\.IO\.Table\.Classes\.Table](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.table 'DiGi\.Core\.IO\.Table\.Classes\.Table')

The table to fill with the classification\.

<a name='DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_).buildingModels'></a>

`buildingModels` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[BuildingModel](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingModel 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The envelopes of stored building models, most preferred record first\.

#### Returns
[ExternalComponentsAreaResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.ExternalComponentsAreaResult 'DiGi\.GIS\.PostgreSQL\.Classes\.ExternalComponentsAreaResult')  
The outcome of the classification: the number of components skipped because they bound two spaces or their target bucket is undefined, the number of models whose external envelope does not close on the tolerance ladder, and the references of the degenerate and the refused models \- the counts 0 and the lists empty when every component was classified over a closed envelope\. The tallies cover the written rows only\.

<a name='DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_,System.Collections.Generic.IEnumerable_DiGi.Analytical.Building.Classes.PartyWallResult_)'></a>

## Modify\.Update\_ExternalComponentsArea\(this Table, IEnumerable\<BuildingModel\>, IEnumerable\<PartyWallResult\>\) Method

Classifies the components of the stored building models into the 35 “External Components Area” columns, as [Update\_ExternalComponentsArea\(this Table, IEnumerable&lt;BuildingModel&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_) 'DiGi\.GIS\.PostgreSQL\.Modify\.Update\_ExternalComponentsArea\(this DiGi\.Core\.IO\.Table\.Classes\.Table, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModel\>\)') does, and files the wall area each building shares with adjacent buildings into the 9 party wall area columns \(DiGi\-Organization/DiGi\.GIS\.Analytical\#4\)\.

The party walls come from [DiGi\.Analytical\.Building\.Query\.PartyWalls\(System\.Collections\.Generic\.IEnumerable\{DiGi\.Analytical\.Building\.Classes\.BuildingModel\},System\.Collections\.Generic\.IEnumerable\{DiGi\.Analytical\.Building\.Classes\.BuildingModel\},System\.Double,System\.Double,System\.Double,System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.query.partywalls#digi-analytical-building-query-partywalls(system-collections-generic-ienumerable{digi-analytical-building-classes-buildingmodel}-system-collections-generic-ienumerable{digi-analytical-building-classes-buildingmodel}-system-double-system-double-system-double-system-double) 'DiGi\.Analytical\.Building\.Query\.PartyWalls\(System\.Collections\.Generic\.IEnumerable\{DiGi\.Analytical\.Building\.Classes\.BuildingModel\},System\.Collections\.Generic\.IEnumerable\{DiGi\.Analytical\.Building\.Classes\.BuildingModel\},System\.Double,System\.Double,System\.Double,System\.Double\)') and are matched to the walls by the identifier of the wall component. The shared area of a wall is filed under the sector of that wall's envelope face - the sector the wall itself is filed under - and is capped at the wall's area, so a wall shared with two overlapping neighbours never counts more than itself. The external wall columns stay gross: they include the party walls, and the net external area of a sector is its external column minus its party column.

With [partyWallResults](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_,System.Collections.Generic.IEnumerable_DiGi.Analytical.Building.Classes.PartyWallResult_).partyWallResults 'DiGi\.GIS\.PostgreSQL\.Modify\.Update\_ExternalComponentsArea\(this DiGi\.Core\.IO\.Table\.Classes\.Table, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModel\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.Analytical\.Building\.Classes\.PartyWallResult\>\)\.partyWallResults') null the party wall columns are not touched; with an empty collection they are written as 0, so a building with no party wall and a building not examined stay distinguishable.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.ExternalComponentsAreaResult Update_ExternalComponentsArea(this DiGi.Core.IO.Table.Classes.Table? table, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.BuildingModel>? buildingModels, System.Collections.Generic.IEnumerable<DiGi.Analytical.Building.Classes.PartyWallResult?>? partyWallResults);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_,System.Collections.Generic.IEnumerable_DiGi.Analytical.Building.Classes.PartyWallResult_).table'></a>

`table` [DiGi\.Core\.IO\.Table\.Classes\.Table](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.table 'DiGi\.Core\.IO\.Table\.Classes\.Table')

The table to fill with the classification\.

<a name='DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_,System.Collections.Generic.IEnumerable_DiGi.Analytical.Building.Classes.PartyWallResult_).buildingModels'></a>

`buildingModels` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[BuildingModel](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingModel 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The envelopes of stored building models, most preferred record first\.

<a name='DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_,System.Collections.Generic.IEnumerable_DiGi.Analytical.Building.Classes.PartyWallResult_).partyWallResults'></a>

`partyWallResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Analytical\.Building\.Classes\.PartyWallResult](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.partywallresult 'DiGi\.Analytical\.Building\.Classes\.PartyWallResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The party walls of the models, or null to leave the party wall columns alone\.

#### Returns
[ExternalComponentsAreaResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.ExternalComponentsAreaResult 'DiGi\.GIS\.PostgreSQL\.Classes\.ExternalComponentsAreaResult')  
The outcome of the classification, as for [Update\_ExternalComponentsArea\(this Table, IEnumerable&lt;BuildingModel&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Modify.Update_ExternalComponentsArea(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.BuildingModel_) 'DiGi\.GIS\.PostgreSQL\.Modify\.Update\_ExternalComponentsArea\(this DiGi\.Core\.IO\.Table\.Classes\.Table, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModel\>\)')\.

<a name='DiGi.GIS.PostgreSQL.Modify.Update_Id(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DReference_)'></a>

## Modify\.Update\_Id\(this Table, IEnumerable\<Building2DReference\>\) Method

Updates the Id column of the table based on the provided building2DReferences\. If a matching row is found \(based on CountyId and Reference\), it updates the Id value\. If no matching row is found, it adds a new row with the CountyId, Reference, and Id values\.

```csharp
public static void Update_Id(this DiGi.Core.IO.Table.Classes.Table? table, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.Building2DReference>? building2DReferences);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.Update_Id(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DReference_).table'></a>

`table` [DiGi\.Core\.IO\.Table\.Classes\.Table](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.table 'DiGi\.Core\.IO\.Table\.Classes\.Table')

The table to update

<a name='DiGi.GIS.PostgreSQL.Modify.Update_Id(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DReference_).building2DReferences'></a>

`building2DReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The building2DReferences to use for updating

<a name='DiGi.GIS.PostgreSQL.Modify.Update_Occupancy(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyData_)'></a>

## Modify\.Update\_Occupancy\(this Table, IEnumerable\<Building2DOccupancyData\>\) Method

Updates the occupancy data in the specified table based on the provided collection of building occupancy records\.

The occupancy table holds one row per stored object rather than one per building, so a reference can arrive here several times. The first record of a given county and reference is the one that is written and the rest are stepped over, which means the collection has to reach this method in the caller's order of preference - the converter returns the newest record first, so passing its result straight through stores the newest.

```csharp
public static void Update_Occupancy(this DiGi.Core.IO.Table.Classes.Table? table, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyData>? building2DOccupancyDatas);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.Update_Occupancy(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyData_).table'></a>

`table` [DiGi\.Core\.IO\.Table\.Classes\.Table](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.table 'DiGi\.Core\.IO\.Table\.Classes\.Table')

The PostgreSQL table to be updated\.

<a name='DiGi.GIS.PostgreSQL.Modify.Update_Occupancy(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyData_).building2DOccupancyDatas'></a>

`building2DOccupancyDatas` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2DOccupancyData](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyData 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DOccupancyData')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of [Building2DOccupancyData](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DOccupancyData 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DOccupancyData') objects containing the new occupancy information, most preferred record first\.

<a name='DiGi.GIS.PostgreSQL.Modify.Update_SolarRadiation(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_)'></a>

## Modify\.Update\_SolarRadiation\(this Table, IEnumerable\<BuildingSolarRadiationResult\>\) Method

Aggregates the yearly solar radiation of the stored [DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')s into the 25 “Solar radiation” columns of the given table, keyed by county identifier and reference\.

Irradiation is the area-weighted average over the building’s usable surfaces (a finite area greater than zero); energy is their sum. A surface is filed under the cardinal sector of its outward normal’s azimuth, in the same eight sectors as the external components area columns. The first record of a given county and reference is the one written and the rest are stepped over, so the collection has to reach this method in the caller’s order of preference - the converter returns the newest first.

A surface with no usable area is skipped and counted. A usable surface with no classifiable facing direction - a missing or vertical outward normal, typically a flat roof - counts toward the building totals but toward no direction sector. A direction with no usable surface is left null, and a building with no usable surface is left null rather than zeroed.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.SolarRadiationSummaryResult Update_SolarRadiation(this DiGi.Core.IO.Table.Classes.Table? table, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.BuildingSolarRadiationResult>? results);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Modify.Update_SolarRadiation(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_).table'></a>

`table` [DiGi\.Core\.IO\.Table\.Classes\.Table](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.table 'DiGi\.Core\.IO\.Table\.Classes\.Table')

The table to fill with the yearly solar radiation summary\.

<a name='DiGi.GIS.PostgreSQL.Modify.Update_SolarRadiation(thisDiGi.Core.IO.Table.Classes.Table,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingSolarRadiationResult_).results'></a>

`results` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The stored solar radiation results, most preferred record of a county and reference first\.

#### Returns
[SolarRadiationSummaryResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.SolarRadiationSummaryResult 'DiGi\.GIS\.PostgreSQL\.Classes\.SolarRadiationSummaryResult')  
The outcome of the aggregation: the buildings written and the surfaces aggregated, plus the ones skipped or without a classifiable sector\.

<a name='DiGi.GIS.PostgreSQL.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.GIS.PostgreSQL.Query.AddressPointsByCountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,double)'></a>

## Query\.AddressPointsByCountyId\(this IDictionary\<int,PolygonalFace2D\>, IEnumerable\<AddressPoint\>, double\) Method

Files each address point under the county part whose face contains it, without touching the database\.

A point that lies in none of the faces is returned separately rather than filed anywhere, so a caller can retry it against the faces of other counties (`Modify.UpdateAddressPointsAsync`). The decision is the one [IdsByPoint2Ds\(this IDictionary&lt;int,PolygonalFace2D&gt;, IReadOnlyList&lt;Point2D&gt;, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.IdsByPoint2Ds(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,double) 'DiGi\.GIS\.PostgreSQL\.Query\.IdsByPoint2Ds\(this System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\>, System\.Collections\.Generic\.IReadOnlyList\<DiGi\.Geometry\.Planar\.Classes\.Point2D\>, double\)') makes: lowest identifier wins where faces overlap.

```csharp
public static System.Nullable<(System.Collections.Generic.Dictionary<int,System.Collections.Generic.List<DiGi.GIS.Classes.AddressPoint>> AddressPoints_ByCountyId,System.Collections.Generic.List<DiGi.GIS.Classes.AddressPoint> AddressPoints_Outside)> AddressPointsByCountyId(this System.Collections.Generic.IDictionary<int,DiGi.Geometry.Planar.Classes.PolygonalFace2D>? polygonalFace2Ds_ById, System.Collections.Generic.IEnumerable<DiGi.GIS.Classes.AddressPoint?>? addressPoints, double tolerance=0.001);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.AddressPointsByCountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,double).polygonalFace2Ds_ById'></a>

`polygonalFace2Ds_ById` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The county part faces to decide against, keyed by county part id\.

<a name='DiGi.GIS.PostgreSQL.Query.AddressPointsByCountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,double).addressPoints'></a>

`addressPoints` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.Classes\.AddressPoint](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.addresspoint 'DiGi\.GIS\.Classes\.AddressPoint')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The address points to file\. Points without a location are returned as outside\.

<a name='DiGi.GIS.PostgreSQL.Query.AddressPointsByCountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.AddressPoint_,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance a point may lie outside a face and still be counted as within it\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.GIS\.Classes\.AddressPoint](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.addresspoint 'DiGi\.GIS\.Classes\.AddressPoint')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.GIS\.Classes\.AddressPoint](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.addresspoint 'DiGi\.GIS\.Classes\.AddressPoint')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The points filed under the county part id containing them, and the points lying in none of the faces; or null when an argument is null\.

<a name='DiGi.GIS.PostgreSQL.Query.AdministrativeArealType(thisDiGi.GIS.Classes.AdministrativeAreal2D)'></a>

## Query\.AdministrativeArealType\(this AdministrativeAreal2D\) Method

Determines the administrative areal type based on the provided administrative areal object\.

```csharp
public static DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType AdministrativeArealType(this DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.AdministrativeArealType(thisDiGi.GIS.Classes.AdministrativeAreal2D).administrativeAreal2D'></a>

`administrativeAreal2D` [DiGi\.GIS\.Classes\.AdministrativeAreal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.administrativeareal2d 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The administrative areal object to evaluate\.

#### Returns
[AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')  
The corresponding [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')\.

<a name='DiGi.GIS.PostgreSQL.Query.AdministrativeArealType(thisDiGi.GIS.Enums.AdministrativeDivisionType)'></a>

## Query\.AdministrativeArealType\(this AdministrativeDivisionType\) Method

Maps a GIS administrative division type to the PostgreSQL administrative areal type\.

```csharp
public static DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType AdministrativeArealType(this DiGi.GIS.Enums.AdministrativeDivisionType administrativeDivisionType);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.AdministrativeArealType(thisDiGi.GIS.Enums.AdministrativeDivisionType).administrativeDivisionType'></a>

`administrativeDivisionType` [DiGi\.GIS\.Enums\.AdministrativeDivisionType](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.enums.administrativedivisiontype 'DiGi\.GIS\.Enums\.AdministrativeDivisionType')

The GIS administrative division type\.

#### Returns
[AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')  
The corresponding [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')\.

<a name='DiGi.GIS.PostgreSQL.Query.AdministrativeCodeKey(string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType)'></a>

## Query\.AdministrativeCodeKey\(string, AdministrativeArealType\) Method

Gets the leading slice of an administrative code that names its ancestor at the given administrative areal type\.

A code carries the whole chain above it: the first 2 characters name the voivodeship, the first 4 the county, and the first 6 the municipality. The 7th character of a municipality code is the gmina <i>type</i> digit - a town and the rural area of one urban-rural gmina carry `4` and `5` against the gmina's own `3` - so the municipality slice is 6 characters, not the whole code. Verified against the stored table: every one of the 100 354 subdivision rows carries a 7-character code whose 4-character prefix is an existing county code, and 99.72% of the rows that already resolved agree with their municipality at 6 characters.

Returns [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') for [Country](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType.Country 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType\.Country'), which has no such relation - every country row's code is `10`, which is also the voivodeship code of łódzkie, so slicing 2 characters there would match one voivodeship's chain rather than the country. A caller that gets [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') has no code constraint to apply and must fall back to searching the whole level.

<b>A code is not a key.</b> 18 county codes and 64 municipality codes name several rows, one per polygon part, so a slice identifies a <i>set</i> of candidate rows and geometry still has to choose between them. See https://github.com/DiGi-Organization/DiGi.GIS.PostgreSQL/issues/1.

```csharp
public static string? AdministrativeCodeKey(string? code, DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType administrativeArealType);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.AdministrativeCodeKey(string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The administrative code to slice\.

<a name='DiGi.GIS.PostgreSQL.Query.AdministrativeCodeKey(string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).administrativeArealType'></a>

`administrativeArealType` [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')

The administrative areal type of the ancestor being named\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The leading slice of [code](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.AdministrativeCodeKey(string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).code 'DiGi\.GIS\.PostgreSQL\.Query\.AdministrativeCodeKey\(string, DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType\)\.code') naming the ancestor, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the type has no code relation or the code is too short to reach it\.

<a name='DiGi.GIS.PostgreSQL.Query.Bias(thisSystem.Collections.Generic.IReadOnlyList_DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem_)'></a>

## Query\.Bias\(this IReadOnlyList\<PopulationGridComparisonItem\>\) Method

Gets the bias of a census grid comparison: the mean of `modelled − census` over the cells whose census value is present \(DiGi\.GIS\.PostgreSQL\#106\)\.

Positive means the model puts more people into the compared cells than the census counted, negative means fewer - the direction a mean absolute error cannot show. Cells hidden by statistical secrecy are skipped, and the result is null when no cell carries a census value.

```csharp
public static System.Nullable<double> Bias(this System.Collections.Generic.IReadOnlyList<DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem>? populationGridComparisonItems);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Bias(thisSystem.Collections.Generic.IReadOnlyList_DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem_).populationGridComparisonItems'></a>

`populationGridComparisonItems` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[PopulationGridComparisonItem](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem 'DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The per\-cell rows of the comparison\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The mean error in persons, or null when no cell carries a census value\.

<a name='DiGi.GIS.PostgreSQL.Query.Building(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building_,DiGi.Geometry.Spatial.Classes.Point3D,double)'></a>

## Query\.Building\(this IEnumerable\<Building\>, Point3D, double\) Method

Selects the single most relevant [Building](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building 'DiGi\.GIS\.PostgreSQL\.Classes\.Building') from a collection of candidates\.

Candidates are ranked ascending by level of detail and then by year, with nulls treated as the lowest rank, and only the candidates sharing the highest rank are considered.

When more than one candidate shares the highest rank and a point is provided, the candidate whose surface geometry is closest to that point wins; candidates without usable geometry are excluded from that comparison.

```csharp
public static DiGi.GIS.PostgreSQL.Classes.Building? Building(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.Building>? buildings, DiGi.Geometry.Spatial.Classes.Point3D? point3D, double tolerance=0.001);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Building(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building_,DiGi.Geometry.Spatial.Classes.Point3D,double).buildings'></a>

`buildings` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building 'DiGi\.GIS\.PostgreSQL\.Classes\.Building')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of [Building](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building 'DiGi\.GIS\.PostgreSQL\.Classes\.Building') candidates to choose from\.

<a name='DiGi.GIS.PostgreSQL.Query.Building(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building_,DiGi.Geometry.Spatial.Classes.Point3D,double).point3D'></a>

`point3D` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

The optional [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') used to break ties between candidates of equal rank\.

<a name='DiGi.GIS.PostgreSQL.Query.Building(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building_,DiGi.Geometry.Spatial.Classes.Point3D,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The tolerance used for the closest point calculation\.

#### Returns
[Building](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building 'DiGi\.GIS\.PostgreSQL\.Classes\.Building')  
The most relevant [Building](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building 'DiGi\.GIS\.PostgreSQL\.Classes\.Building'), or null if the collection is null, empty or no candidate could be resolved\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken)'></a>

## Query\.BuildingHeatDemandCountyResultsAsync\(this NpgsqlConnection, IEnumerable\<int\>, Nullable\<int\>, IEnumerable\<short\>, int, int, int, CancellationToken\) Method

Asynchronously summarises the stored heat demand of one method and one input variant in the given county parts, one row per county part, method version, building type and year\-built band \(DiGi\.GIS\.PostgreSQL\#146, for DiGi\-Organization/DiGi\.Analytical\#10\)\.

Results of another method or input variant never enter the summary (DiGi-Organization/DiGi.GIS.PostgreSQL#152): [method](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).method 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingHeatDemandCountyResultsAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Nullable\<int\>, System\.Collections\.Generic\.IEnumerable\<short\>, int, int, int, System\.Threading\.CancellationToken\)\.method') and [inputVariant](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).inputVariant 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingHeatDemandCountyResultsAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Nullable\<int\>, System\.Collections\.Generic\.IEnumerable\<short\>, int, int, int, System\.Threading\.CancellationToken\)\.inputVariant') are the integers of `HeatDemandMethod` and `HeatDemandInputVariant`, taken as integers because this assembly references no energy assembly; their defaults are `Monthly` (1) and `Generated` (1).

Plain SQL over the columns and the `object` JSONB of [BuildingHeatDemand](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingHeatDemand 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingHeatDemand'), so a host that serves it needs no energy engine. The building type and the year built are the ones the calculation stored (`BuildingType`, `YearBuilt`); the quality counts come from its `HeatDemandResult` (`ExcludedComponents`, `GlazingFallbackCount`, `MissingIrradiationCount`), a missing or null value counting as 0.

The bands: [yearBuiltBounds](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).yearBuiltBounds 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingHeatDemandCountyResultsAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Nullable\<int\>, System\.Collections\.Generic\.IEnumerable\<short\>, int, int, int, System\.Threading\.CancellationToken\)\.yearBuiltBounds') is sorted and de-duplicated; band 0 is below the first bound, band i from the bound i - 1 to the year before the bound i, the last band from the last bound up. Without bounds every year is band 0. A result without a year built is its own band, index null.

Separate statement texts for a scoped and an unscoped read and for a method version or none, so a scoped read prunes to its partitions (`Coding - PostgreSQL.md` §3).

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Classes.BuildingHeatDemandCountyResult>?> BuildingHeatDemandCountyResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<int>? countyIds, System.Nullable<int> methodVersion=null, System.Collections.Generic.IEnumerable<short>? yearBuiltBounds=null, int method=1, int inputVariant=1, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') of the Storage database\. This value can be null\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county parts to summarise; null for every part that holds results\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).methodVersion'></a>

`methodVersion` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The method version to summarise, within [method](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).method 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingHeatDemandCountyResultsAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Nullable\<int\>, System\.Collections\.Generic\.IEnumerable\<short\>, int, int, int, System\.Threading\.CancellationToken\)\.method'); null for every version, one row each\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).yearBuiltBounds'></a>

`yearBuiltBounds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The bounds of the year\-built bands, such as the first years of a typology's construction periods; null or empty for one band of every year\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).method'></a>

`method` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The integer of the `HeatDemandMethod` to summarise; 1 = Monthly\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).inputVariant'></a>

`inputVariant` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The integer of the `HeatDemandInputVariant` to summarise; 1 = Generated\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[BuildingHeatDemandCountyResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingHeatDemandCountyResult 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingHeatDemandCountyResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result holds the summaries ordered by county part, method version, building type and band \(the band without a year built last\); empty when the table is missing, or null when the connection is null\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken)'></a>

## Query\.BuildingHeatDemandObjectsAsync\(this NpgsqlConnection, IEnumerable\<string\>, int, bool, int, CancellationToken\) Method

Asynchronously reads every stored heat demand of each of the given references \- every method, method version and input variant \- as the JSON objects of the stored `BuildingHeatDemandResult`s, for comparing them \(DiGi\-Organization/DiGi\.GIS\.WebAPI\#104, Heat Demand Method Identity DiGi\-Organization/DiGi\.GIS\.Analytical\#19\)\.

Plain SQL over [BuildingHeatDemand](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.BuildingHeatDemand 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.BuildingHeatDemand'), returning JSON rather than results, so a host that serves it needs no energy engine - the API host, like [BuildingHeatDemandCountyResultsAsync\(this NpgsqlConnection, IEnumerable&lt;int&gt;, Nullable&lt;int&gt;, IEnumerable&lt;short&gt;, int, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandCountyResultsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Nullable_int_,System.Collections.Generic.IEnumerable_short_,int,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingHeatDemandCountyResultsAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Nullable\<int\>, System\.Collections\.Generic\.IEnumerable\<short\>, int, int, int, System\.Threading\.CancellationToken\)'). `DiGi.GIS.PostgreSQL.Energy.Classes.BuildingHeatDemandPostgreSQLConverter.GetAllItemsByReferencesAsync` is this read made into results.

Each object is labelled by its row's key: the `method`, `method_version` and `input_variant` columns are written into it as `HeatDemandResult.HeatDemandMethod`, `HeatDemandResult.MethodVersion` and `HeatDemandInputVariant` (integers), so the label is the key the row is stored under even where the stored JSON predates the method and the input variant. An object without a nested `HeatDemandResult` keeps only the input variant. The objects come ordered by reference, method, method version and input variant.

The read is scoped to [countyId](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken).countyId 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingHeatDemandObjectsAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<string\>, int, bool, int, System\.Threading\.CancellationToken\)\.countyId') first; with [fallbackByReference](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken).fallbackByReference 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingHeatDemandObjectsAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<string\>, int, bool, int, System\.Threading\.CancellationToken\)\.fallbackByReference'), a reference with no row there is looked for under every county part, in a separate statement (`Coding - GIS Administrative Data.md`, `Coding - PostgreSQL.md` §3). References are read 1000 at a time.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<System.Text.Json.Nodes.JsonObject>?> BuildingHeatDemandObjectsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<string>? references, int countyId, bool fallbackByReference=false, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') of the Storage database\. This value can be null\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The references to read\. This value can be null\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The county part to scope the read\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken).fallbackByReference'></a>

`fallbackByReference` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to look for a reference not found under [countyId](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken).countyId 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingHeatDemandObjectsAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<string\>, int, bool, int, System\.Threading\.CancellationToken\)\.countyId') under every county part\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingHeatDemandObjectsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result holds the JSON object of every stored result of the references found, or null when the connection or the references are null or the table is missing\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelContentHash(thisSystem.Text.Json.Nodes.JsonObject)'></a>

## Query\.BuildingModelContentHash\(this JsonObject\) Method

Computes the content hash of a stored building model object: the [CanonicalContentHash\(this JsonNode\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.CanonicalContentHash(thisSystem.Text.Json.Nodes.JsonNode) 'DiGi\.GIS\.PostgreSQL\.Query\.CanonicalContentHash\(this System\.Text\.Json\.Nodes\.JsonNode\)') of the object with its identifiers replaced by their positions and its parameters sorted\.

Every rebuild of a model gives it, and its parts, new random identifiers. The identifier of the model and of every item of its relation cluster is therefore replaced, wherever it is written, by the position of the item, so a rebuild that changes nothing keeps the hash. Parameter groups and parameters have no meaningful order and are sorted; geometry points and every other array keep theirs.

The input is the object as it is stored, never a Web API response, which rewrites the building reference.

```csharp
public static string? BuildingModelContentHash(this System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelContentHash(thisSystem.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The building model object as it is stored\. It is not modified\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The 64\-character lowercase hexadecimal hash, or null when the object is null\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelRowsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken)'></a>

## Query\.BuildingModelRowsByCircle2DAsync\(this Building2DPostgreSQLConverter, BuildingModelPostgreSQLConverter, Circle2D, double, int, CancellationToken\) Method

Asynchronously reads the stored `building_model` rows of every building whose footprint bounding box lies within or intersects a circle, with the county part each one is filed under\.

The buildings are found in `building_2d` (Main database) and their models read from `building_model` (Storage database), one statement per county part the circle reaches - no join across the two databases (`Coding - PostgreSQL.md` §6). A row carries the object as it is stored, which is what a content hash is computed from ([BuildingModelContentHash\(this JsonObject\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingModelContentHash(thisSystem.Text.Json.Nodes.JsonObject) 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingModelContentHash\(this System\.Text\.Json\.Nodes\.JsonObject\)')).

One row for each building: a model imported again under a new id leaves the row before it, and only the newest is the building as it is now. Both would double its faces, and change the input hash of everything it shades (DiGi.Node#23).

A building without a stored model is simply absent; a county part whose read fails throws, because a partial set of neighbours would understate the shading.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<(int CountyId,DiGi.GIS.PostgreSQL.Classes.BuildingModel BuildingModel)>?> BuildingModelRowsByCircle2DAsync(this DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter, DiGi.Geometry.Planar.Classes.Circle2D? circle2D, double tolerance=1E-06, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelRowsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter that finds the buildings in `building_2d`\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelRowsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).buildingModelPostgreSQLConverter'></a>

`buildingModelPostgreSQLConverter` [BuildingModelPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter')

The converter that reads their models from `building_model`\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelRowsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).circle2D'></a>

`circle2D` [DiGi\.Geometry\.Planar\.Classes\.Circle2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.circle2d 'DiGi\.Geometry\.Planar\.Classes\.Circle2D')

The circle, in EPSG:2180\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelRowsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance by which the circle is widened, in m\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelRowsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelRowsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[BuildingModel](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingModel 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains each row with the county part it was read from, empty when no building lies in the circle, or null when an input is missing or the buildings could not be found\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken)'></a>

## Query\.BuildingModelsByCircle2DAsync\(this Building2DPostgreSQLConverter, BuildingModelPostgreSQLConverter, Circle2D, double, int, CancellationToken\) Method

Asynchronously reads the building models of every building whose footprint bounding box lies within or intersects a circle, with the county part each one is filed under\.

The same selection as the Web API's `gis/buildingmodel/itemsbycircle`, which the solar radiation solve of the 3D viewers takes its neighbours from: the buildings are found in `building_2d` (Main database) and their models read from `building_model` (Storage database), one statement per county part the circle reaches - no join across the two databases (`Coding - PostgreSQL.md` §6). Unlike that route, the models keep the bare `building_2d` reference in `BuildingModelParameter.Reference`, the key stored solar radiation and `building_data` are held under.

One model for each building, the newest, as [BuildingModelRowsByCircle2DAsync\(this Building2DPostgreSQLConverter, BuildingModelPostgreSQLConverter, Circle2D, double, int, CancellationToken\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.BuildingModelRowsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Query\.BuildingModelRowsByCircle2DAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter, DiGi\.Geometry\.Planar\.Classes\.Circle2D, double, int, System\.Threading\.CancellationToken\)') reads them.

A building without a stored model is simply absent; a county part whose read fails throws, because a partial set of neighbours would understate the shading.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<(int CountyId,DiGi.Analytical.Building.Classes.BuildingModel BuildingModel)>?> BuildingModelsByCircle2DAsync(this DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter, DiGi.Geometry.Planar.Classes.Circle2D? circle2D, double tolerance=1E-06, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter that finds the buildings in `building_2d`\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).buildingModelPostgreSQLConverter'></a>

`buildingModelPostgreSQLConverter` [BuildingModelPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter')

The converter that reads their models from `building_model`\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).circle2D'></a>

`circle2D` [DiGi\.Geometry\.Planar\.Classes\.Circle2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.circle2d 'DiGi\.Geometry\.Planar\.Classes\.Circle2D')

The circle, in EPSG:2180\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance by which the circle is widened, in m\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingModelsByCircle2DAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.Geometry.Planar.Classes.Circle2D,double,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains each model with the county part it was read from, empty when no building lies in the circle, or null when an input is missing or the buildings could not be found\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingShapeSampleItemsAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,string,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken)'></a>

## Query\.BuildingShapeSampleItemsAsync\(this Building2DPostgreSQLConverter, string, IEnumerable\<int\>, int, int, int, CancellationToken\) Method

Asynchronously draws a stratified building shape labelling sample from the footprints of the given county parts\.

Every `building_2d` footprint of each county id (a part id, not a county code) is read and classified with a default [DiGi\.GIS\.Classes\.BuildingShapeSolver](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingshapesolver 'DiGi\.GIS\.Classes\.BuildingShapeSolver'); the solved footprints then go through [BuildingShapeSampleItems\(this IEnumerable&lt;BuildingShapeSampleItem&gt;, string, int, int\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.BuildingShapeSampleItems(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingShapeSampleItem_,string,int,int) 'DiGi\.GIS\.PostgreSQL\.Create\.BuildingShapeSampleItems\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.BuildingShapeSampleItem\>, string, int, int\)'), which stratifies by solver class and fixes the labelling order. Footprints the solver cannot classify are dropped. Each item keeps the county id its row is filed under, since a reference is unique only within its county part. Nothing is written: the caller stores the result with [InsertSampleAsync\(IEnumerable&lt;BuildingShapeSampleItem&gt;, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.BuildingShapePostgreSQLConverter.InsertSampleAsync(System.Collections.Generic.IEnumerable_DiGi.GIS.Classes.BuildingShapeSampleItem_,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingShapePostgreSQLConverter\.InsertSampleAsync\(System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.Classes\.BuildingShapeSampleItem\>, int, int, System\.Threading\.CancellationToken\)').

The solver runs once per footprint, so the time grows with the county populations (a whole county part per read; tens of thousands of footprints each).

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.GIS.Classes.BuildingShapeSampleItem>?> BuildingShapeSampleItemsAsync(this DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, string? sampleKey, System.Collections.Generic.IEnumerable<int>? countyIds, int size=500, int seed=12, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.BuildingShapeSampleItemsAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,string,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter reading `building_2d` on the Main database\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingShapeSampleItemsAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,string,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).sampleKey'></a>

`sampleKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identity given to every item of the sample\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingShapeSampleItemsAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,string,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county part ids to draw from\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingShapeSampleItemsAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,string,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).size'></a>

`size` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The requested number of items\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingShapeSampleItemsAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,string,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).seed'></a>

`seed` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The seed of the draw\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingShapeSampleItemsAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,string,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each county read\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.BuildingShapeSampleItemsAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,string,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.GIS\.Classes\.BuildingShapeSampleItem](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingshapesampleitem 'DiGi\.GIS\.Classes\.BuildingShapeSampleItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the sample items in labelling order, or null when the converter or the county ids are null, the key is blank or the size is not positive\.

<a name='DiGi.GIS.PostgreSQL.Query.CanonicalContentHash(thisSystem.Text.Json.Nodes.JsonNode)'></a>

## Query\.CanonicalContentHash\(this JsonNode\) Method

Computes the SHA\-256 of the content of a JSON node, so that a value read back from a PostgreSQL `jsonb` column hashes as the value written to it\.

The order of the keys of an object and the notation of a number do not change the hash, the order of the items of an array does. A number is taken as its [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double') value, so integers above 2^53 are not told apart.

```csharp
public static string? CanonicalContentHash(this System.Text.Json.Nodes.JsonNode? jsonNode);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.CanonicalContentHash(thisSystem.Text.Json.Nodes.JsonNode).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The node to hash\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The 64\-character lowercase hexadecimal hash, or null when the node is null\.

<a name='DiGi.GIS.PostgreSQL.Query.ChildAdministrativeArealType(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType)'></a>

## Query\.ChildAdministrativeArealType\(this AdministrativeArealType\) Method

Gets the child administrative areal type for the specified administrative areal type based on the administrative hierarchy\.

```csharp
public static System.Nullable<DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType> ChildAdministrativeArealType(this DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType administrativeArealType);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.ChildAdministrativeArealType(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).administrativeArealType'></a>

`administrativeArealType` [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')

The current administrative areal type\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The next level of administrative areal type in the hierarchy, or null if no child exists or the input is undefined\.

<a name='DiGi.GIS.PostgreSQL.Query.ContainerIds(thisSystem.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double)'></a>

## Query\.ContainerIds\(this IReadOnlyDictionary\<int,PolygonalFace2D\>, double\) Method

Finds, for every face, the other faces that contain it \- the nesting of a layer whose areas lie inside one another, as a city holds its districts and their neighbourhoods\.

A face is contained by another when the other is larger, its bounding box holds this face's box within [tolerance](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.ContainerIds(thisSystem.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double).tolerance 'DiGi\.GIS\.PostgreSQL\.Query\.ContainerIds\(this System\.Collections\.Generic\.IReadOnlyDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\>, double\)\.tolerance'), and a point known to be inside this face ([DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\.GetInternalPoint\(System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d.getinternalpoint#digi-geometry-planar-classes-polygonalface2d-getinternalpoint(system-double) 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\.GetInternalPoint\(System\.Double\)')) is inside the other by the [IsInside\(PolygonalFace2D, BoundingBox2D, Point2D, double\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter.IsInside(DiGi.Geometry.Planar.Classes.PolygonalFace2D,DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Classes.Point2D,double) 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter\.IsInside\(DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, DiGi\.Geometry\.Planar\.Classes\.Point2D, double\)') rule. One interior point rather than a polygon intersection: the areas of one layer do not cross, they nest or they touch, and a point settles which in constant time where an intersection would cost the product of the two rings.

The containers of a face are listed <b>smallest first</b>, so the first is its immediate parent and the last is the outermost. A face with no container is top level; a layer that does not nest at all - every flat county - answers an empty list for every face. That is what the municipality occupancy roll-up sums over, and what makes a nested city count once rather than once per level ([DiGi\.GIS\.PostgreSQL\#77](https://github.com/DiGi-Organization/DiGi.GIS.PostgreSQL/issues/77 'https://github\.com/DiGi\-Organization/DiGi\.GIS\.PostgreSQL/issues/77')).

Boxes, areas and interior points are derived once up front. A face whose box or interior point cannot be derived neither contains nor is contained.

```csharp
public static System.Collections.Generic.Dictionary<int,System.Collections.Generic.List<int>> ContainerIds(this System.Collections.Generic.IReadOnlyDictionary<int,DiGi.Geometry.Planar.Classes.PolygonalFace2D>? polygonalFace2Ds_ById, double tolerance=0.001);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.ContainerIds(thisSystem.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double).polygonalFace2Ds_ById'></a>

`polygonalFace2Ds_ById` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The faces of one layer, keyed by identifier\. May be [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.PostgreSQL.Query.ContainerIds(thisSystem.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance within which a box edge still counts as inside the container's box, and the tolerance of the interior point test\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
Every identifier given mapped to the identifiers of the faces containing it, smallest first; an empty list for a top\-level face\. Empty when nothing was given\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyFilingGeometriesByCountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_)'></a>

## Query\.CountyFilingGeometriesByCountyId\(this IDictionary\<int,IPolygonal2D\>\) Method

Indexes the exterior ring of every county part once for filing, keyed by the same part identifiers as the rings\.

Built beside [Polygonal2DsByCountyId\(this IEnumerable&lt;AdministrativeAreal2D&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Polygonal2DsByCountyId(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_) 'DiGi\.GIS\.PostgreSQL\.Query\.Polygonal2DsByCountyId\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D\>\)') once per run and passed to [OpenBuildingCountyId\(BoundingBox2D, IPolygonal2D, Point2D, IDictionary&lt;int,IPolygonal2D&gt;, IDictionary&lt;int,CountyFilingGeometry&gt;, IDictionary&lt;int,BoundingBox2D&gt;, IDictionary&lt;int,PolygonalFace2D&gt;, ISet&lt;int&gt;, BoundingBox2D, double, bool\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool) 'DiGi\.GIS\.PostgreSQL\.Query\.OpenBuildingCountyId\(DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D, DiGi\.Geometry\.Planar\.Classes\.Point2D, System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D\>, System\.Collections\.Generic\.IDictionary\<int,DiGi\.GIS\.PostgreSQL\.Classes\.CountyFilingGeometry\>, System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D\>, System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\>, System\.Collections\.Generic\.ISet\<int\>, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, double, bool\)'), which then files each footprint against the indexes instead of converting every candidate county outline again ([CountyFilingGeometry\(this IPolygonal2D\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.CountyFilingGeometry(thisDiGi.Geometry.Planar.Interfaces.IPolygonal2D) 'DiGi\.GIS\.PostgreSQL\.Create\.CountyFilingGeometry\(this DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D\)')). A part the factory leaves to the legacy call - a small ring, a ring NetTopologySuite refuses - is simply absent, and the filing falls back to its ring.

Run-local: the result is read concurrently by the conversion workers of DiGi.GIS.PostgreSQL#170 and never written after this returns.

```csharp
public static System.Collections.Generic.Dictionary<int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry> CountyFilingGeometriesByCountyId(this System.Collections.Generic.IDictionary<int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D>? polygonal2Ds_ByCountyId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.CountyFilingGeometriesByCountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_).polygonal2Ds_ByCountyId'></a>

`polygonal2Ds_ByCountyId` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The exterior ring of every county part, keyed by part identifier\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[CountyFilingGeometry](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry 'DiGi\.GIS\.PostgreSQL\.Classes\.CountyFilingGeometry')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
The indexed ring of each part that has one, keyed by part identifier\. Empty when nothing could be indexed\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double)'></a>

## Query\.CountyId\(this IDictionary\<int,IPolygonal2D\>, IPolygonal2D, double\) Method

Picks which of the candidate county rows a 2D building belongs to, from parts whose polygons the caller has already converted\.

The decision is the one described on the [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D') overload; only where the polygons come from differs. Deriving a part's polygon means deserializing the stored geometry, and a county polygon carries thousands of vertices, so a caller deciding many buildings against the same parts should convert once with [Polygonal2DsByCountyId\(this IEnumerable&lt;AdministrativeAreal2D&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Polygonal2DsByCountyId(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_) 'DiGi\.GIS\.PostgreSQL\.Query\.Polygonal2DsByCountyId\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D\>\)') and call this - the other overload converts every candidate again on every building.

```csharp
public static System.Nullable<int> CountyId(this System.Collections.Generic.IDictionary<int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D>? polygonal2Ds_ByCountyId, DiGi.Geometry.Planar.Interfaces.IPolygonal2D? polygonal2D, double tolerance=0.001);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double).polygonal2Ds_ByCountyId'></a>

`polygonal2Ds_ByCountyId` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The candidate parts, keyed by the identifier of their county row\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double).polygonal2D'></a>

`polygonal2D` [DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')

The external edge of the building footprint\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used for the containment and overlap tests\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The identifier of the county row the building belongs to, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when it cannot be decided\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double)'></a>

## Query\.CountyId\(this IEnumerable\<AdministrativeAreal2D\>, IPolygonal2D, double\) Method

Picks which of the candidate county rows a 2D building belongs to, by geometry\.

A county code names one row per polygon part, so a code can only narrow the field - this is what decides. Candidates are tried in three steps: the parts whose polygon the footprint lies in, else the nearest part, and where several parts contain it the one it overlaps most.

Where several parts cover the footprint <b>whole</b>, the smallest of them wins. Overlap cannot separate candidates that each hold every square metre of the building, so without this the answer would fall to the lowest identifier - a property of import order rather than of geography. The smallest is the most specific area containing it.

Every remaining comparison breaks ties on the row identifier, so two runs over the same building cannot disagree. Returns [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when nothing can be decided - the caller is expected to leave such a building unwritten rather than file it under a guess.

```csharp
public static System.Nullable<int> CountyId(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D>? administrativeAreal2Ds, DiGi.Geometry.Planar.Interfaces.IPolygonal2D? polygonal2D, double tolerance=0.001);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double).administrativeAreal2Ds'></a>

`administrativeAreal2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The candidate county rows\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double).polygonal2D'></a>

`polygonal2D` [DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')

The external edge of the building footprint\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used for the containment and overlap tests\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The identifier of the county row the building belongs to, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when it cannot be decided\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdGroups(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference_,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.HashSet_int__)'></a>

## Query\.CountyIdGroups\(this IEnumerable\<AdministrativeAreal2DReference\>, IReadOnlyDictionary\<string,HashSet\<int\>\>\) Method

Orders county polygon parts into one group per county code, each group widened to every part the caller has looked up for its code\.

A county code is not a key - it names one row per polygon part - so a run driven per identifier would sample a multi-part county once per part. Driven per group instead, each code's territory is reached exactly once, and every point it produces can then be filed under the part containing it. The widening is handed in rather than looked up here: the parts of a code live in the database, and this method is pure.

Groups are ordered by their lowest identifier and each group is sorted ascending, so a run that is stopped and started again walks the counties in the same order and its progress means the same thing. A part with no usable code groups with itself.

```csharp
public static System.Collections.Generic.List<System.Collections.Generic.List<int>> CountyIdGroups(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference>? countyReferences, System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.HashSet<int>>? countyIds_ByCode=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdGroups(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference_,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.HashSet_int__).countyReferences'></a>

`countyReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AdministrativeAreal2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county parts the caller named\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdGroups(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference_,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.HashSet_int__).countyIds_ByCode'></a>

`countyIds_ByCode` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

Every part of each code, as looked up from the database, keyed by code\. Only codes present among the references are widened; a code the dictionary does not name keeps the parts supplied with it\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
One group of identifiers per county code, ordered by lowest identifier, or an empty list when nothing was supplied\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdGroupsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken)'></a>

## Query\.CountyIdGroupsAsync\(this AdministrativeAreal2DPostgreSQLConverter, IEnumerable\<int\>, int, CancellationToken\) Method

Resolves county part identifiers into one group per county code, each group widened to every part the database holds for its code\.

A county code names one `administrative_areal_2d` row per polygon part, so a run driven per identifier would sample or repair a multi-part county once per part. The groups this returns are the scope a run walks instead: one group per code, each covering the whole county, so its territory is reached exactly once and every point it produces can be filed under the part containing it.

It lives here rather than in a host because it is the same question for every terrain caller: the sampling task, the gap-fill task and any future one have to mean the same thing by a county, and each answering it for itself is how a whole county came to be stored once per part in the first place.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<System.Collections.Generic.List<int>>?> CountyIdGroupsAsync(this DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter, System.Collections.Generic.IEnumerable<int>? countyIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdGroupsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).administrativeAreal2DPostgreSQLConverter'></a>

`administrativeAreal2DPostgreSQLConverter` [AdministrativeAreal2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter')

The converter used to read the parts and their codes\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdGroupsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county part identifiers the run is scoped to\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdGroupsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdGroupsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One sorted group of part identifiers per county code, ordered by lowest identifier, or null when the parts or their codes could not be read \- an unreadable scope must not silently narrow to the named parts and file a whole county under one of them\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken)'></a>

## Query\.CountyIdsByReferencesAsync\(this Building2DPostgreSQLConverter, IEnumerable\<string\>, IEnumerable\<int\>, int, CancellationToken\) Method

Reads which county row each reference belongs to, from the `building_2d` row that holds it\.

A county code names one `administrative_areal_2d` row per polygon part, so a code cannot say which part an item belongs to. The 2D building already answers that - it was filed by geometry when it was imported - and reading it back keeps every table keyed by the same `(county_id, reference)` pair. Filing a whole batch under one part instead is what left sibling parts reading back empty while the upload reported success.

The parts are probed in ascending order, one batched lookup each, and a reference is taken by the first part that holds it. A reference held by more than one part therefore resolves to the same one on every run.

A reference no part holds is simply absent from the result: nothing states where it belongs, and the caller decides whether to drop it or resolve it some other way.

The lookup not running at all is a different answer from running and resolving nothing. A null converter, or a part lookup that could not execute, answers `null` for the whole call: reading that as an empty map is what turned a broken connection into items silently dropped while the caller reported success.

It lives here rather than in a host because it is a question about `building_2d` and nothing else: the Web API, the desktop application and any background task all have to answer it the same way, and each answering it for itself is how a batch came to be filed under one part in the first place.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string,int>?> CountyIdsByReferencesAsync(this DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, System.Collections.Generic.IEnumerable<string?>? references, System.Collections.Generic.IEnumerable<int>? countyIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter used to look the references up\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The references to resolve\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The candidate county rows, normally every polygon part of one code\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each part lookup\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to observe\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identifier of the county row holding each resolved reference; a reference no part holds is absent from the result\. An empty map when nothing was asked or no part holds any reference; `null` when the lookup could not run \- never read `null` as nothing resolved\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesWithSiblingFallbackAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken)'></a>

## Query\.CountyIdsByReferencesWithSiblingFallbackAsync\(this Building2DPostgreSQLConverter, AdministrativeAreal2DPostgreSQLConverter, IEnumerable\<string\>, IEnumerable\<int\>, AdministrativeArealType, int, CancellationToken\) Method

Resolves each reference to the county part that holds its `building_2d` row, and \- when the caller named only a subset of a county's parts \- widens the unresolved ones to every part of the named code before giving up\.

[CountyIdsByReferencesAsync\(this Building2DPostgreSQLConverter, IEnumerable&lt;string&gt;, IEnumerable&lt;int&gt;, int, CancellationToken\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Query\.CountyIdsByReferencesAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<string\>, System\.Collections\.Generic\.IEnumerable\<int\>, int, System\.Threading\.CancellationToken\)') probes only the county rows the caller sent. That is the safe answer for a caller who named every part, but it is lossy for one who named a single part of a multi-part county: a datum whose 2D building is filed under a sibling part comes back unresolved and is left unwritten, even though the county the caller named does hold it.

This method keeps that first pass exactly, then adds one bounded widening. The references the first pass leaves unresolved are re-resolved against every part of the codes the candidate rows name, so a reference held by any part of a named county lands under that part. A reference held by no part of a named county stays unresolved - the widening never crosses into a county the caller did not name.

The [CountyIdsByReferencesAsync\(this Building2DPostgreSQLConverter, IEnumerable&lt;string&gt;, IEnumerable&lt;int&gt;, int, CancellationToken\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Query\.CountyIdsByReferencesAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<string\>, System\.Collections\.Generic\.IEnumerable\<int\>, int, System\.Threading\.CancellationToken\)') determinism contract is preserved: each pass probes its parts in ascending order and takes the first part that holds a reference, so a reference held by more than one part resolves to the same part on every run.

A lookup that could not run - the first pass, the widening, or the second pass - answers `null` for the whole call: a partial map cannot be told apart from a complete one over fewer parts. Degenerate input (no references, no candidate rows) answers an empty map, decided before the widening so that nothing being asked is never classified as a failure.

It lives next to [CountyIdsByReferencesAsync\(this Building2DPostgreSQLConverter, IEnumerable&lt;string&gt;, IEnumerable&lt;int&gt;, int, CancellationToken\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Query\.CountyIdsByReferencesAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<string\>, System\.Collections\.Generic\.IEnumerable\<int\>, int, System\.Threading\.CancellationToken\)') rather than in a host because the Web API, the desktop application and any background task all have to answer "which part of this county holds that reference" the same way; answering it per controller is how a batch came to be filed under one part in the first place. A caller who already named every part sees no difference - the first pass resolves everything, nothing is left to widen, and the second pass is not reached.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string,int>?> CountyIdsByReferencesWithSiblingFallbackAsync(this DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter, System.Collections.Generic.IEnumerable<string?>? references, System.Collections.Generic.IEnumerable<int>? countyIds, DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType administrativeArealType=DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType.County, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesWithSiblingFallbackAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter used to look the references up in `building_2d`\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesWithSiblingFallbackAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).administrativeAreal2DPostgreSQLConverter'></a>

`administrativeAreal2DPostgreSQLConverter` [AdministrativeAreal2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter')

The converter used to widen the candidate rows to every part of their codes\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesWithSiblingFallbackAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).references'></a>

`references` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The references to resolve\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesWithSiblingFallbackAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The candidate county rows the caller named, normally one or more polygon parts of one county\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesWithSiblingFallbackAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).administrativeArealType'></a>

`administrativeArealType` [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')

The level the candidate rows name; the widening reads the parts of their codes at this level only\. [County](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType.County 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType\.County') for the building\-keyed tables this serves\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesWithSiblingFallbackAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the lookups\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.CountyIdsByReferencesWithSiblingFallbackAsync(thisDiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_int_,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to observe\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identifier of the county row holding each resolved reference; a reference no part of a named county holds is absent from the result\. An empty map when nothing was asked or nothing resolved; `null` when any lookup could not run \- never read `null` as nothing resolved\.

<a name='DiGi.GIS.PostgreSQL.Query.CoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double,int,System.Threading.CancellationToken)'></a>

## Query\.CoveragesAsync\(this OrtoDatasPostgreSQLConverter, Building2DPostgreSQLConverter, int, IReadOnlyDictionary\<int,PolygonalFace2D\>, double, int, CancellationToken\) Method

Asynchronously measures, for one county, how much of the buildings inside each given polygon the orthophoto store holds\.

What the estimated partition counts cannot answer. Both tables are partitioned by `county_id`, so `reltuples` describes a whole county and there is no figure for any area inside it to be had from it - reporting the county's own factor for a subdivision is [DiGi\.GIS\.WebAPI issue \#8](https://github.com/DiGi-Organization/DiGi.GIS.WebAPI/issues/8 'https://github\.com/DiGi\-Organization/DiGi\.GIS\.WebAPI/issues/8'). This counts instead of estimating, and costs one read per side however many polygons are asked about.

<b>Membership is decided by geometry, not by the stored <c>subdivision_id</c>.</b> A building belongs to a polygon when its bounding-box centre lies strictly inside it - what [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\.Inside\(DiGi\.Geometry\.Planar\.Classes\.Point2D,System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d.inside#digi-geometry-planar-classes-polygonalface2d-inside(digi-geometry-planar-classes-point2d-system-double) 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\.Inside\(DiGi\.Geometry\.Planar\.Classes\.Point2D,System\.Double\)') answers, asked through a [DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2DPointRelationSolver](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2dpointrelationsolver 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2DPointRelationSolver') built once per polygon, because a city outline of 4 000 vertices tested against 155 000 centres through the face itself took 52 seconds on the deployed host ([DiGi\.Geometry\#5](https://github.com/DiGi-Organization/DiGi.Geometry/issues/5 'https://github\.com/DiGi\-Organization/DiGi\.Geometry/issues/5')). The column files a building under one subdivision only, so where the subdivision layer nests it cannot say which buildings a district holds - Warsaw's districts counted zero by column while holding 155 307 buildings between them ([DiGi\.GIS\.PostgreSQL\#77](https://github.com/DiGi-Organization/DiGi.GIS.PostgreSQL/issues/77 'https://github\.com/DiGi\-Organization/DiGi\.GIS\.PostgreSQL/issues/77')). By polygon, a building inside a neighbourhood counts for the neighbourhood, its district and its city alike; <b>the results of nested polygons therefore overlap and must not be summed</b> - a caller wanting a municipality asks for the municipality's own polygon.

The orthophoto side's own `subdivision_id` is deliberately not used. That column has never been written: not one of the 8 384 055 rows stored across 225 counties carries a value, measured 2026-08-26 through `gis/ortodatas/summariesbycountyids`. The orthophoto side is asked only whether it holds a reference.

The two tables live in different databases - `building_2d` in the main store, `orto_datas` in the storage one - so this cannot be a join and is not one. The building side is read as bounding-box centres ([GetBuilding2DCentroidsByCountyIdAsync\(int, IEnumerable&lt;int&gt;, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter.GetBuilding2DCentroidsByCountyIdAsync(int,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter\.GetBuilding2DCentroidsByCountyIdAsync\(int, System\.Collections\.Generic\.IEnumerable\<int\>, int, System\.Threading\.CancellationToken\)'), the JSONB column untouched), the orthophoto side as references, and the two are matched in memory. Each centre is tested against every polygon.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Classes.OrtoDatasCoverageResult>?> CoveragesAsync(this DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter? ortoDatasPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, int countyId, System.Collections.Generic.IReadOnlyDictionary<int,DiGi.Geometry.Planar.Classes.PolygonalFace2D>? polygonalFace2Ds_ById, double tolerance=0.001, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.CoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double,int,System.Threading.CancellationToken).ortoDatasPostgreSQLConverter'></a>

`ortoDatasPostgreSQLConverter` [OrtoDatasPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter')

The converter reading the orthophoto store\.

<a name='DiGi.GIS.PostgreSQL.Query.CoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter reading the building store\.

<a name='DiGi.GIS.PostgreSQL.Query.CoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county to measure\. One polygon part, not a code \- a multi\-part county is measured a part at a time\.

<a name='DiGi.GIS.PostgreSQL.Query.CoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double,int,System.Threading.CancellationToken).polygonalFace2Ds_ById'></a>

`polygonalFace2Ds_ById` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The polygons to measure, keyed by the identifier the results are reported under\.

<a name='DiGi.GIS.PostgreSQL.Query.CoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double,int,System.Threading.CancellationToken).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance of the containment test\.

<a name='DiGi.GIS.PostgreSQL.Query.CoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.CoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe while waiting for the task to complete\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoDatasCoverageResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasCoverageResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasCoverageResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains one [OrtoDatasCoverageResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasCoverageResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasCoverageResult') per polygon that holds at least one of the county's buildings, in identifier order, plus one carrying a null [AdministrativeAreal2DId](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasCoverageResult.AdministrativeAreal2DId 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasCoverageResult\.AdministrativeAreal2DId') for the buildings inside none of them when there are any; or null when either converter or the polygon map is missing, either side could not be read, or the county holds no orthophoto row at all\.

<a name='DiGi.GIS.PostgreSQL.Query.DistrictStatisticalUnits(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.StatisticalUnit)'></a>

## Query\.DistrictStatisticalUnits\(this StatisticalUnit, StatisticalUnit\) Method

Returns the district units of a municipality's county: the BDL units of type [DiGi\.GIS\.Enums\.MunicipalityType\.Warsaw\_district](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.enums.municipalitytype.warsaw_district 'DiGi\.GIS\.Enums\.MunicipalityType\.Warsaw\_district') whose code shares the municipality's first nine digits \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#148\)\.

BDL publishes Warsaw both as the city (`071412865011`, "M.st.Warszawa od 2002") and as its 18 districts (`0714128650x8`, "Bemowo - dzielnica", ...), all under the county `071412865000`. For any other municipality the list is empty.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.Classes.StatisticalUnit> DistrictStatisticalUnits(this DiGi.GIS.Classes.StatisticalUnit? rootStatisticalUnit, DiGi.GIS.Classes.StatisticalUnit? statisticalUnit_Municipality);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.DistrictStatisticalUnits(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.StatisticalUnit).rootStatisticalUnit'></a>

`rootStatisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The root statistical unit hierarchy\.

<a name='DiGi.GIS.PostgreSQL.Query.DistrictStatisticalUnits(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.StatisticalUnit).statisticalUnit_Municipality'></a>

`statisticalUnit_Municipality` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The municipality's unit\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The district units, in hierarchy order; empty when there are none or either argument is null\.

<a name='DiGi.GIS.PostgreSQL.Query.GridCellAreas(thisNetTopologySuite.Geometries.Geometry,int)'></a>

## Query\.GridCellAreas\(this Geometry, int\) Method

Splits a footprint over the cells of a regular grid with its origin at \(0, 0\): the area of the footprint inside every cell it reaches \(DiGi\.GIS\.PostgreSQL\#128\)\.

A footprint crossing a cell boundary is divided between the cells, so the areas sum to the footprint's own area and nothing is counted twice. Cell (`x`, `y`) spans `[x·size, (x+1)·size] × [y·size, (y+1)·size]`.

```csharp
public static System.Collections.Generic.List<(int CellX,int CellY,double Area)>? GridCellAreas(this NetTopologySuite.Geometries.Geometry? geometry, int cellSize);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.GridCellAreas(thisNetTopologySuite.Geometries.Geometry,int).geometry'></a>

`geometry` [NetTopologySuite\.Geometries\.Geometry](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.geometry 'NetTopologySuite\.Geometries\.Geometry')

The footprint in a metric projected system \(EPSG:2180\)\.

<a name='DiGi.GIS.PostgreSQL.Query.GridCellAreas(thisNetTopologySuite.Geometries.Geometry,int).cellSize'></a>

`cellSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The cell size in metres; must be positive\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The cells the footprint has a positive area in, or null when the geometry is null or empty or the cell size is not positive\.

<a name='DiGi.GIS.PostgreSQL.Query.HasImages(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatas)'></a>

## Query\.HasImages\(this OrtoDatas\) Method

Decides whether a stored orthophoto series holds at least one image\.

Read from the serialized `Values` array of [Object](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.TableSerializableObject_TSerializableObject_.Object 'DiGi\.GIS\.PostgreSQL\.Classes\.TableSerializableObject\<TSerializableObject\>\.Object') - the same key the SQL reads as `object->'Values'` - so the series is not deserialized. A series with no images is a fetch in which every request failed, not data (DiGi.GIS.WebAPI#81); [UpdateAsync\(IEnumerable&lt;OrtoDatas&gt;, IEnumerable&lt;int&gt;, AdministrativeAreal2DPostgreSQLConverter, double, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter.UpdateAsync(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OrtoDatas_,System.Collections.Generic.IEnumerable_int_,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,double,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.UpdateAsync\(System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatas\>, System\.Collections\.Generic\.IEnumerable\<int\>, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter, double, int, System\.Threading\.CancellationToken\)') refuses to store one.

```csharp
public static bool HasImages(this DiGi.GIS.PostgreSQL.Classes.OrtoDatas? ortoDatas);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.HasImages(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatas).ortoDatas'></a>

`ortoDatas` [OrtoDatas](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatas 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatas')

The stored series\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the series holds at least one image; false when it is null, carries no object, or its `Values` array is missing or empty\.

<a name='DiGi.GIS.PostgreSQL.Query.IdColumnName(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType)'></a>

## Query\.IdColumnName\(this AdministrativeArealType\) Method

Gets the name of the database column that stores the identifier of an administrative area of the given type\.

This is the column to filter on when the ancestor being matched is known outright, which is not always the level directly above the rows being read - see [ParentIdColumnName\(this AdministrativeArealType\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.ParentIdColumnName(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType) 'DiGi\.GIS\.PostgreSQL\.Query\.ParentIdColumnName\(this DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType\)') for the relative form.

```csharp
public static string? IdColumnName(this DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType administrativeArealType);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.IdColumnName(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).administrativeArealType'></a>

`administrativeArealType` [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')

The type of the administrative area whose identifier is stored\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The name of the column holding an identifier of that type, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when no column stores one \- nothing references a Subdivision\.

<a name='DiGi.GIS.PostgreSQL.Query.IdsByPoint2Ds(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,double)'></a>

## Query\.IdsByPoint2Ds\(this IDictionary\<int,PolygonalFace2D\>, IReadOnlyList\<Point2D\>, double\) Method

Decides, for each point, which face contains it, without touching the database\.

The result has one entry per point, at the same position, holding null wherever a point lies in no face. That is an ordinary answer rather than a failure - a caller sampling a rectangle over an irregular area meets it at every corner.

Faces are bucketed into a uniform cell grid first, so a point is tested against the few faces near it rather than against all of them. Without that a run over a whole area costs the number of points times the number of faces, each test walking a ring of thousands of vertices.

Where faces overlap, the lowest identifier wins, so the same point decided twice gives the same answer.

```csharp
public static System.Nullable<int>[]? IdsByPoint2Ds(this System.Collections.Generic.IDictionary<int,DiGi.Geometry.Planar.Classes.PolygonalFace2D>? polygonalFace2Ds_ById, System.Collections.Generic.IReadOnlyList<DiGi.Geometry.Planar.Classes.Point2D>? point2Ds, double tolerance=0.001);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.IdsByPoint2Ds(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,double).polygonalFace2Ds_ById'></a>

`polygonalFace2Ds_ById` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The faces to decide against, keyed by identifier\.

<a name='DiGi.GIS.PostgreSQL.Query.IdsByPoint2Ds(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,double).point2Ds'></a>

`point2Ds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The points to decide\.

<a name='DiGi.GIS.PostgreSQL.Query.IdsByPoint2Ds(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance a point may lie outside a face and still be counted as within it\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The identifier of the face containing each point, null at the position of every point that lies in none, or null when either argument is null\.

<a name='DiGi.GIS.PostgreSQL.Query.InRange(thisDiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry,NetTopologySuite.Geometries.LinearRing,double)'></a>

## Query\.InRange\(this CountyFilingGeometry, LinearRing, double\) Method

Decides whether a footprint ring intersects an indexed county ring or lies closer to it than the tolerance \- the answer [DiGi\.Geometry\.Planar\.Classes\.Polygon2D\.InRange\(DiGi\.Geometry\.Planar\.Interfaces\.ISegmentable2D,System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygon2d.inrange#digi-geometry-planar-classes-polygon2d-inrange(digi-geometry-planar-interfaces-isegmentable2d-system-double) 'DiGi\.Geometry\.Planar\.Classes\.Polygon2D\.InRange\(DiGi\.Geometry\.Planar\.Interfaces\.ISegmentable2D,System\.Double\)') gives on its NetTopologySuite branch, without converting the county outline again\.

The legacy branch is [DiGi\.Geometry\.Planar\.Query\.InRange\(NetTopologySuite\.Geometries\.Geometry,NetTopologySuite\.Geometries\.Geometry,System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.query.inrange#digi-geometry-planar-query-inrange(nettopologysuite-geometries-geometry-nettopologysuite-geometries-geometry-system-double) 'DiGi\.Geometry\.Planar\.Query\.InRange\(NetTopologySuite\.Geometries\.Geometry,NetTopologySuite\.Geometries\.Geometry,System\.Double\)') on the county polygon and the footprint ring: intersection first, then the distance between the county polygon and the footprint ring taken as a filled polygon. Both steps are answered from the indexes:

- Intersection: the prepared polygon answers the same predicate as the plain one, in logarithmic rather than linear time per footprint vertex.

- Distance, once they do not intersect: the shapes are either apart, where the distance between the areas is the distance between the outlines - which the facet index computes from the same segment pairs, in the same argument order, as the plain distance - or the county lies inside the footprint's area, where the area distance is zero but the outline distance is not. That second case is possible only when the footprint's envelope covers the county's, and there the legacy step runs unchanged.

```csharp
public static bool InRange(this DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry? countyFilingGeometry, NetTopologySuite.Geometries.LinearRing? linearRing, double tolerance);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.InRange(thisDiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry,NetTopologySuite.Geometries.LinearRing,double).countyFilingGeometry'></a>

`countyFilingGeometry` [CountyFilingGeometry](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry 'DiGi\.GIS\.PostgreSQL\.Classes\.CountyFilingGeometry')

The indexed county ring\.

<a name='DiGi.GIS.PostgreSQL.Query.InRange(thisDiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry,NetTopologySuite.Geometries.LinearRing,double).linearRing'></a>

`linearRing` [NetTopologySuite\.Geometries\.LinearRing](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.linearring 'NetTopologySuite\.Geometries\.LinearRing')

The footprint ring, converted once per footprint\.

<a name='DiGi.GIS.PostgreSQL.Query.InRange(thisDiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry,NetTopologySuite.Geometries.LinearRing,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The gap below which the shapes are in range\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the footprint intersects the county ring or lies closer to it than the tolerance; otherwise false, also when either argument is null\.

<a name='DiGi.GIS.PostgreSQL.Query.InScopeSubdivisionIds(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference_,System.Collections.Generic.IReadOnlyDictionary_int,System.Collections.Generic.HashSet_int__)'></a>

## Query\.InScopeSubdivisionIds\(IEnumerable\<AdministrativeAreal2DReference\>, IReadOnlyDictionary\<int,HashSet\<int\>\>\) Method

Computes, for every county polygon part, the set of subdivision identifiers the subdivision loop reaches under it\.

The building data update walks subdivisions and reaches a building only when the building's county part sits in the sibling group of the subdivision's parent county. This is the exact set the final per-county pass must leave untouched: a building whose part does not sit in its subdivision's parent group is invisible to the loop, so only the fallback can write it.

A county code is not a key - it names one row per polygon part - so the in-scope set is keyed by part identifier, and a subdivision filed under one part is in scope for every part of that part's code group. A subdivision without a parent county is out of scope everywhere.

```csharp
public static System.Collections.Generic.Dictionary<int,System.Collections.Generic.HashSet<int>> InScopeSubdivisionIds(System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference>? subdivisions, System.Collections.Generic.IReadOnlyDictionary<int,System.Collections.Generic.HashSet<int>>? siblingCountyGroups);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.InScopeSubdivisionIds(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference_,System.Collections.Generic.IReadOnlyDictionary_int,System.Collections.Generic.HashSet_int__).subdivisions'></a>

`subdivisions` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AdministrativeAreal2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The subdivision references, each carrying an identifier and its parent county identifier\. May be [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.PostgreSQL.Query.InScopeSubdivisionIds(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference_,System.Collections.Generic.IReadOnlyDictionary_int,System.Collections.Generic.HashSet_int__).siblingCountyGroups'></a>

`siblingCountyGroups` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

Each county part mapped to every part that shares its code\. May be [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'), in which case each subdivision is in scope for its parent part only\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A map from each in\-scope county part to the subdivision identifiers the subdivision loop reaches under it\. Parts with no in\-scope subdivisions are absent from the map\.

<a name='DiGi.GIS.PostgreSQL.Query.IsDataCorrupted(thisSystem.Exception)'></a>

## Query\.IsDataCorrupted\(this Exception\) Method

Determines whether an exception is the server reporting stored data it cannot read \- SQLSTATE `XX001` \([Npgsql\.PostgresErrorCodes\.DataCorrupted](https://learn.microsoft.com/en-us/dotnet/api/npgsql.postgreserrorcodes.datacorrupted 'Npgsql\.PostgresErrorCodes\.DataCorrupted'): `compressed pglz data is corrupt`, `unexpected chunk number`, `missing chunk number`, `invalid page in block`\) or `XX002` \([Npgsql\.PostgresErrorCodes\.IndexCorrupted](https://learn.microsoft.com/en-us/dotnet/api/npgsql.postgreserrorcodes.indexcorrupted 'Npgsql\.PostgresErrorCodes\.IndexCorrupted')\), DiGi\.GIS\.PostgreSQL\#178\.

Such an error is scoped to the rows it was raised on: the connection stays usable and a retry or a read of other rows can succeed, unlike a lost connection, a timeout or a cancellation, which this answers false for. The exception and its inner exceptions are searched, so a wrapped server error is found too.

```csharp
public static bool IsDataCorrupted(this System.Exception? exception);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.IsDataCorrupted(thisSystem.Exception).exception'></a>

`exception` [System\.Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception 'System\.Exception')

The exception to test\. This value can be null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the exception, or one of its inner exceptions, is a [Npgsql\.PostgresException](https://learn.microsoft.com/en-us/dotnet/api/npgsql.postgresexception 'Npgsql\.PostgresException') with SQLSTATE `XX001` or `XX002`; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Query.IsInScope(int,string,System.Collections.Generic.ICollection_int_,System.Collections.Generic.ICollection_string_)'></a>

## Query\.IsInScope\(int, string, ICollection\<int\>, ICollection\<string\>\) Method

Decides whether a county row is in scope for a task that runs over a subset of the country\.

A county code is not a key - it names one row per polygon part - so scope is expressed two ways at once: by county row identifier, and by the two-digit voivodeship code a county code starts with. Both filters must admit the row, so a task can be pointed at one voivodeship, at a handful of parts, or at the parts of one voivodeship named by identifier.

A null filter admits everything, which is what makes a national pass the default. A row without a code cannot be placed in a voivodeship, so it is out of scope whenever [voivodeshipCodes](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.IsInScope(int,string,System.Collections.Generic.ICollection_int_,System.Collections.Generic.ICollection_string_).voivodeshipCodes 'DiGi\.GIS\.PostgreSQL\.Query\.IsInScope\(int, string, System\.Collections\.Generic\.ICollection\<int\>, System\.Collections\.Generic\.ICollection\<string\>\)\.voivodeshipCodes') is given.

```csharp
public static bool IsInScope(int countyId, string? code, System.Collections.Generic.ICollection<int>? countyIds, System.Collections.Generic.ICollection<string>? voivodeshipCodes);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.IsInScope(int,string,System.Collections.Generic.ICollection_int_,System.Collections.Generic.ICollection_string_).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county row\. A negative value is never in scope\.

<a name='DiGi.GIS.PostgreSQL.Query.IsInScope(int,string,System.Collections.Generic.ICollection_int_,System.Collections.Generic.ICollection_string_).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The county code, whose leading digits name the voivodeship\.

<a name='DiGi.GIS.PostgreSQL.Query.IsInScope(int,string,System.Collections.Generic.ICollection_int_,System.Collections.Generic.ICollection_string_).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.ICollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icollection-1 'System\.Collections\.Generic\.ICollection\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icollection-1 'System\.Collections\.Generic\.ICollection\`1')

The county row identifiers in scope, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') for every row\.

<a name='DiGi.GIS.PostgreSQL.Query.IsInScope(int,string,System.Collections.Generic.ICollection_int_,System.Collections.Generic.ICollection_string_).voivodeshipCodes'></a>

`voivodeshipCodes` [System\.Collections\.Generic\.ICollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icollection-1 'System\.Collections\.Generic\.ICollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icollection-1 'System\.Collections\.Generic\.ICollection\`1')

The voivodeship codes in scope, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') for every voivodeship\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') when the county row is in scope, otherwise [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.GIS.PostgreSQL.Query.IsOpenBuildingTableName(string)'></a>

## Query\.IsOpenBuildingTableName\(string\) Method

Reports whether a name is one of the six tables of the open building datasets import \(DiGi\.GIS\.PostgreSQL\#125\)\.

The list is the guard: a table name is an identifier and cannot be a parameter, so every statement that interpolates one resolves it here first and rejects anything that does not survive (Coding - PostgreSQL.md section 5). The register (`building_dataset`) is deliberately not on the list - it is read and written only through statements that name it directly.

```csharp
public static bool IsOpenBuildingTableName(string? tableName);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.IsOpenBuildingTableName(string).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name to check\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the name is one of the five footprint tables or the GHS\-OBAT centroid table; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.Query.IsSignificantAreaDifference(double,double,double,double,double)'></a>

## Query\.IsSignificantAreaDifference\(double, double, double, double, double\) Method

Decides whether the built\-up area of an open dataset differs significantly from BDOT10k's over one unit \(the rule of figure R3; paper 01 §4\.6, DiGi\.GIS\.PostgreSQL\#128\)\.

The difference must exceed both a fraction of BDOT10k's area and a fraction of the unit area, so nearly empty units do not light up. Where BDOT10k has no building in the unit, only the second condition applies. Both comparisons are strict: a difference equal to a threshold is not significant.

```csharp
public static bool IsSignificantAreaDifference(double area_BDOT, double area_Dataset, double unitArea, double relativeThreshold=0.1, double shareThreshold=0.005);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.IsSignificantAreaDifference(double,double,double,double,double).area_BDOT'></a>

`area_BDOT` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The built\-up area of BDOT10k in the unit, in square metres\.

<a name='DiGi.GIS.PostgreSQL.Query.IsSignificantAreaDifference(double,double,double,double,double).area_Dataset'></a>

`area_Dataset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The built\-up area of the dataset in the unit, in square metres\.

<a name='DiGi.GIS.PostgreSQL.Query.IsSignificantAreaDifference(double,double,double,double,double).unitArea'></a>

`unitArea` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The area of the unit in square metres\.

<a name='DiGi.GIS.PostgreSQL.Query.IsSignificantAreaDifference(double,double,double,double,double).relativeThreshold'></a>

`relativeThreshold` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fraction of BDOT10k's area the difference must exceed; 0\.1 is 10 %\.

<a name='DiGi.GIS.PostgreSQL.Query.IsSignificantAreaDifference(double,double,double,double,double).shareThreshold'></a>

`shareThreshold` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fraction of the unit area the difference must exceed; 0\.005 is 0\.5 percentage point\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the difference is significant; false when it is not or the unit area is not positive\.

<a name='DiGi.GIS.PostgreSQL.Query.Mae(thisSystem.Collections.Generic.IReadOnlyList_DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem_)'></a>

## Query\.Mae\(this IReadOnlyList\<PopulationGridComparisonItem\>\) Method

Gets the mean absolute error of a census grid comparison: the average of `|modelled − census|` over the cells whose census value is present \(DiGi\.GIS\.PostgreSQL\#106\)\.

Cells hidden by statistical secrecy carry no census value and are skipped - they are counted by [MaskedCellCount](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonResult.MaskedCellCount 'DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonResult\.MaskedCellCount'), not measured against a zero. The result is null when no cell carries a census value, which is the absence of a comparison rather than a perfect one.

```csharp
public static System.Nullable<double> Mae(this System.Collections.Generic.IReadOnlyList<DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem>? populationGridComparisonItems);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Mae(thisSystem.Collections.Generic.IReadOnlyList_DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem_).populationGridComparisonItems'></a>

`populationGridComparisonItems` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[PopulationGridComparisonItem](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem 'DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The per\-cell rows of the comparison\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The mean absolute error in persons, or null when no cell carries a census value\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.AdministrativeAreal2D)'></a>

## Query\.Match\(this StatisticalUnit, AdministrativeAreal2D\) Method

Finds the [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') matching the specified GIS Core [DiGi\.GIS\.Classes\.AdministrativeAreal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.administrativeareal2d 'DiGi\.GIS\.Classes\.AdministrativeAreal2D') within the provided root statistical unit hierarchy\.

```csharp
public static DiGi.GIS.Classes.StatisticalUnit? Match(this DiGi.GIS.Classes.StatisticalUnit? rootStatisticalUnit, DiGi.GIS.Classes.AdministrativeAreal2D? administrativeAreal2D);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.AdministrativeAreal2D).rootStatisticalUnit'></a>

`rootStatisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The root statistical unit hierarchy\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.AdministrativeAreal2D).administrativeAreal2D'></a>

`administrativeAreal2D` [DiGi\.GIS\.Classes\.AdministrativeAreal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.administrativeareal2d 'DiGi\.GIS\.Classes\.AdministrativeAreal2D')

The GIS administrative area to match\.

#### Returns
[DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')  
The matching [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') if found; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D)'></a>

## Query\.Match\(this StatisticalUnit, AdministrativeAreal2D\) Method

Finds the [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') matching the specified PostgreSQL [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D') within the provided root statistical unit hierarchy\.

```csharp
public static DiGi.GIS.Classes.StatisticalUnit? Match(this DiGi.GIS.Classes.StatisticalUnit? rootStatisticalUnit, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D? administrativeAreal2D);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D).rootStatisticalUnit'></a>

`rootStatisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The root statistical unit hierarchy\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D).administrativeAreal2D'></a>

`administrativeAreal2D` [AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')

The administrative area to match\.

#### Returns
[DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')  
The matching [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') if found; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference)'></a>

## Query\.Match\(this StatisticalUnit, AdministrativeAreal2DReference\) Method

Finds the [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') matching the specified [AdministrativeAreal2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference') within the provided root statistical unit hierarchy\.

```csharp
public static DiGi.GIS.Classes.StatisticalUnit? Match(this DiGi.GIS.Classes.StatisticalUnit? rootStatisticalUnit, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference? administrativeAreal2DReference);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference).rootStatisticalUnit'></a>

`rootStatisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The root statistical unit hierarchy\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference).administrativeAreal2DReference'></a>

`administrativeAreal2DReference` [AdministrativeAreal2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference')

The administrative area reference to match\.

#### Returns
[DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')  
The matching [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') if found; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath)'></a>

## Query\.Match\(this StatisticalUnit, AdministrativeAreal2DReference, AdministrativeAreal2DReferencePath\) Method

Finds the [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') of a reference within the hierarchy, using the reference's territorial ancestor chain; for a subdivision, without containers\.

See [Match\(this StatisticalUnit, AdministrativeAreal2DReference, AdministrativeAreal2DReferencePath, IEnumerable&lt;string&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath,System.Collections.Generic.IEnumerable_string_) 'DiGi\.GIS\.PostgreSQL\.Query\.Match\(this DiGi\.GIS\.Classes\.StatisticalUnit, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReferencePath, System\.Collections\.Generic\.IEnumerable\<string\>\)'): a Warsaw subdivision then reaches its district only when it is a district itself.

```csharp
public static DiGi.GIS.Classes.StatisticalUnit? Match(this DiGi.GIS.Classes.StatisticalUnit? rootStatisticalUnit, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference? administrativeAreal2DReference, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath? administrativeAreal2DReferencePath);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath).rootStatisticalUnit'></a>

`rootStatisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The root statistical unit hierarchy\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath).administrativeAreal2DReference'></a>

`administrativeAreal2DReference` [AdministrativeAreal2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference')

The reference to match\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath).administrativeAreal2DReferencePath'></a>

`administrativeAreal2DReferencePath` [AdministrativeAreal2DReferencePath](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReferencePath')

The reference's territorial ancestor chain, giving its municipality\.

#### Returns
[DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')  
The matching [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') if found; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.Match\(this StatisticalUnit, AdministrativeAreal2DReference, AdministrativeAreal2DReferencePath, IEnumerable\<string\>\) Method

Finds the [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') of a reference within the hierarchy, using the reference's territorial ancestor chain \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#148\)\.

<b>A subdivision</b> takes its municipality's unit - the path's municipality matched by [Match\(this StatisticalUnit, AdministrativeAreal2DReference\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference) 'DiGi\.GIS\.PostgreSQL\.Query\.Match\(this DiGi\.GIS\.Classes\.StatisticalUnit, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference\)') - except where that municipality has district units ([DistrictStatisticalUnits\(this StatisticalUnit, StatisticalUnit\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.DistrictStatisticalUnits(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.StatisticalUnit) 'DiGi\.GIS\.PostgreSQL\.Query\.DistrictStatisticalUnits\(this DiGi\.GIS\.Classes\.StatisticalUnit, DiGi\.GIS\.Classes\.StatisticalUnit\)'), Warsaw): there it takes the district whose name is the subdivision's own or, failing that, one of [names\_Container](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath,System.Collections.Generic.IEnumerable_string_).names_Container 'DiGi\.GIS\.PostgreSQL\.Query\.Match\(this DiGi\.GIS\.Classes\.StatisticalUnit, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReferencePath, System\.Collections\.Generic\.IEnumerable\<string\>\)\.names\_Container') (the subdivisions containing it, smallest first, as [ContainerIds\(this IReadOnlyDictionary&lt;int,PolygonalFace2D&gt;, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.ContainerIds(thisSystem.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double) 'DiGi\.GIS\.PostgreSQL\.Query\.ContainerIds\(this System\.Collections\.Generic\.IReadOnlyDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\>, double\)') orders them), and the municipality when none is. A district's name is compared without its " - dzielnica" suffix, a subdivision's without a leading "Dzielnica", both upper-case. A subdivision is never matched by its name alone: the names of villages, estates and neighbourhoods repeat across the country, and before #148 a Warsaw neighbourhood took the unit of a same-named village elsewhere. Without a path, or a path without a municipality, a subdivision matches nothing.

<b>Any other reference</b> is matched by its own name and code, falling back to the path's municipality when it does not match.

```csharp
public static DiGi.GIS.Classes.StatisticalUnit? Match(this DiGi.GIS.Classes.StatisticalUnit? rootStatisticalUnit, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference? administrativeAreal2DReference, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath? administrativeAreal2DReferencePath, System.Collections.Generic.IEnumerable<string?>? names_Container);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath,System.Collections.Generic.IEnumerable_string_).rootStatisticalUnit'></a>

`rootStatisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The root statistical unit hierarchy\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath,System.Collections.Generic.IEnumerable_string_).administrativeAreal2DReference'></a>

`administrativeAreal2DReference` [AdministrativeAreal2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference')

The reference to match\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath,System.Collections.Generic.IEnumerable_string_).administrativeAreal2DReferencePath'></a>

`administrativeAreal2DReferencePath` [AdministrativeAreal2DReferencePath](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReferencePath')

The reference's territorial ancestor chain, giving its municipality\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath,System.Collections.Generic.IEnumerable_string_).names_Container'></a>

`names_Container` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The names of the subdivisions containing a subdivision, smallest first, or null when not known; read only where the municipality has district units\.

#### Returns
[DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')  
The matching [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') if found; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath)'></a>

## Query\.Match\(this StatisticalUnit, AdministrativeAreal2DReferencePath\) Method

Finds the [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') matching the leaf reference in the specified [AdministrativeAreal2DReferencePath](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReferencePath') within the hierarchy\.

```csharp
public static DiGi.GIS.Classes.StatisticalUnit? Match(this DiGi.GIS.Classes.StatisticalUnit? rootStatisticalUnit, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath? administrativeAreal2DReferencePath);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath).rootStatisticalUnit'></a>

`rootStatisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The root statistical unit hierarchy\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath).administrativeAreal2DReferencePath'></a>

`administrativeAreal2DReferencePath` [AdministrativeAreal2DReferencePath](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReferencePath')

The reference path containing the territorial ancestor chain\.

#### Returns
[DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')  
The matching [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') if found; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,string,string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType)'></a>

## Query\.Match\(this StatisticalUnit, string, string, AdministrativeArealType\) Method

Finds the [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') matching the specified territorial name, code, and administrative type\.

A voivodeship, county or municipality is matched by its TERYT code (2, 4 or 7 digits) over every unit of that level first, and by its name only when no unit carries the code. A BDL unit identifier is another code space than TERYT - the voivodeship is its digits 3-4, the county its digits 8-9, the municipality its digits 10-12 - so a TERYT code is never compared with the start or the end of an identifier; the whole identifier is accepted as a code too.

A name is compared whole, never by its ending: "DOLNOŚLĄSKIE" ends with "ŚLĄSKIE" and county names repeat across the country, so ending and unit-by-unit name matching took 3 voivodeships and 14 counties to a unit elsewhere. A county or municipality name is looked for only in the voivodeship its code names, when it has one.

The code before the name also matters for a gmina that changed its type or county since the census: it is named by two units, the historical one holding no data from then on (DiGi-Organization/DiGi.GIS.PostgreSQL#149).

A [Subdivision](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType.Subdivision 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType\.Subdivision') matches nothing here: its name alone does not say where it is (DiGi-Organization/DiGi.GIS.PostgreSQL#148). Match a subdivision with its path, [Match\(this StatisticalUnit, AdministrativeAreal2DReference, AdministrativeAreal2DReferencePath, IEnumerable&lt;string&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReferencePath,System.Collections.Generic.IEnumerable_string_) 'DiGi\.GIS\.PostgreSQL\.Query\.Match\(this DiGi\.GIS\.Classes\.StatisticalUnit, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReferencePath, System\.Collections\.Generic\.IEnumerable\<string\>\)').

```csharp
public static DiGi.GIS.Classes.StatisticalUnit? Match(this DiGi.GIS.Classes.StatisticalUnit? rootStatisticalUnit, string? name, string? code, DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType administrativeArealType);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,string,string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).rootStatisticalUnit'></a>

`rootStatisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The root statistical unit hierarchy\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,string,string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The territorial entity name\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,string,string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The territorial entity TERYT code\.

<a name='DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,string,string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).administrativeArealType'></a>

`administrativeArealType` [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')

The administrative area type\.

#### Returns
[DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')  
The matching [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit') if found; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.Query.NamesakeStatisticalUnits(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.StatisticalUnit)'></a>

## Query\.NamesakeStatisticalUnits\(this StatisticalUnit, StatisticalUnit\) Method

Returns the other municipality units of the same name in the same voivodeship as the given one, in code order \- the units a gmina that changed its type or county is also listed under \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#149\)\.

A gmina that changed its type (rural to urban-rural) or its county since a census keeps its name on two BDL units, and which of them holds the data depends on whether BDL has moved the history yet: Czerwińsk nad Wisłą holds its 2021 census on the current unit 071422520043, Nowe Miasto still on the historical 071422520082 while its current 071422520083 holds nothing. [Match\(this StatisticalUnit, string, string, AdministrativeArealType\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Match(thisDiGi.GIS.Classes.StatisticalUnit,string,string,DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType) 'DiGi\.GIS\.PostgreSQL\.Query\.Match\(this DiGi\.GIS\.Classes\.StatisticalUnit, string, string, DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType\)') takes the unit the code names; a reader whose unit holds no data falls back to these.

Only municipality-level units are compared ([DiGi\.GIS\.Enums\.StatisticalUnitType\.municipalities](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.enums.statisticalunittype.municipalities 'DiGi\.GIS\.Enums\.StatisticalUnitType\.municipalities')), so the town and rural parts of an urban-rural gmina (" - miasto", " - obszar wiejski") are not namesakes; names are compared trimmed and case-insensitively, the voivodeship by the first four digits of the code.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.Classes.StatisticalUnit> NamesakeStatisticalUnits(this DiGi.GIS.Classes.StatisticalUnit? rootStatisticalUnit, DiGi.GIS.Classes.StatisticalUnit? statisticalUnit);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.NamesakeStatisticalUnits(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.StatisticalUnit).rootStatisticalUnit'></a>

`rootStatisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The root statistical unit hierarchy\. This value can be null\.

<a name='DiGi.GIS.PostgreSQL.Query.NamesakeStatisticalUnits(thisDiGi.GIS.Classes.StatisticalUnit,DiGi.GIS.Classes.StatisticalUnit).statisticalUnit'></a>

`statisticalUnit` [DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')

The municipality unit\. This value can be null\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.GIS\.Classes\.StatisticalUnit](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalunit 'DiGi\.GIS\.Classes\.StatisticalUnit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The namesakes, the given unit excluded; empty when either argument is null or the unit has no name or a code shorter than 4 digits\.

<a name='DiGi.GIS.PostgreSQL.Query.NearestDistances(thisSystem.Collections.Generic.IReadOnlyList_NetTopologySuite.Geometries.Geometry_,double)'></a>

## Query\.NearestDistances\(this IReadOnlyList\<Geometry\>, double\) Method

Computes, for every geometry of a set, the distance to the nearest other geometry of the same set, edge to edge \(DiGi\.GIS\.PostgreSQL\#128\)\.

Touching and overlapping footprints are 0 apart. A geometry with no other within [maxSearchDistance](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.NearestDistances(thisSystem.Collections.Generic.IReadOnlyList_NetTopologySuite.Geometries.Geometry_,double).maxSearchDistance 'DiGi\.GIS\.PostgreSQL\.Query\.NearestDistances\(this System\.Collections\.Generic\.IReadOnlyList\<NetTopologySuite\.Geometries\.Geometry\>, double\)\.maxSearchDistance') gets [System\.Double\.PositiveInfinity](https://learn.microsoft.com/en-us/dotnet/api/system.double.positiveinfinity 'System\.Double\.PositiveInfinity'): the value is censored, not missing. A null or empty entry gets [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') and is nobody's neighbour.

```csharp
public static System.Collections.Generic.List<double>? NearestDistances(this System.Collections.Generic.IReadOnlyList<NetTopologySuite.Geometries.Geometry?>? geometries, double maxSearchDistance);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.NearestDistances(thisSystem.Collections.Generic.IReadOnlyList_NetTopologySuite.Geometries.Geometry_,double).geometries'></a>

`geometries` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NetTopologySuite\.Geometries\.Geometry](https://learn.microsoft.com/en-us/dotnet/api/nettopologysuite.geometries.geometry 'NetTopologySuite\.Geometries\.Geometry')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The footprints in a metric projected system \(EPSG:2180\)\.

<a name='DiGi.GIS.PostgreSQL.Query.NearestDistances(thisSystem.Collections.Generic.IReadOnlyList_NetTopologySuite.Geometries.Geometry_,double).maxSearchDistance'></a>

`maxSearchDistance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The cap of the search in metres; must be positive\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
One distance per entry, in the same order, or null when [geometries](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.NearestDistances(thisSystem.Collections.Generic.IReadOnlyList_NetTopologySuite.Geometries.Geometry_,double).geometries 'DiGi\.GIS\.PostgreSQL\.Query\.NearestDistances\(this System\.Collections\.Generic\.IReadOnlyList\<NetTopologySuite\.Geometries\.Geometry\>, double\)\.geometries') is null or the cap is not positive\.

<a name='DiGi.GIS.PostgreSQL.Query.OccupancySubdivisionId(int,System.Collections.Generic.IReadOnlyDictionary_int,System.Collections.Generic.List_int__,System.Collections.Generic.IReadOnlyDictionary_int,System.Nullable_uint__)'></a>

## Query\.OccupancySubdivisionId\(int, IReadOnlyDictionary\<int,List\<int\>\>, IReadOnlyDictionary\<int,Nullable\<uint\>\>\) Method

Names the subdivision whose occupancy figure a building filed under the given subdivision takes its share from: the subdivision itself when it carries a figure, otherwise the smallest of its containers that does\.

The subdivision layer nests and the source figures are patchy at the deeper levels - in Warsaw 13 neighbourhoods carry none while their districts do - so a building in Jelonki, which has no figure, takes Bemowo's density rather than nothing ([DiGi\.GIS\.PostgreSQL\#80](https://github.com/DiGi-Organization/DiGi.GIS.PostgreSQL/issues/80 'https://github\.com/DiGi\-Organization/DiGi\.GIS\.PostgreSQL/issues/80')). An explicit zero is a figure. A subdivision with no figure anywhere up its chain of containers answers [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'), and its buildings stay unwritten.

```csharp
public static System.Nullable<int> OccupancySubdivisionId(int subdivisionId, System.Collections.Generic.IReadOnlyDictionary<int,System.Collections.Generic.List<int>>? containerIds_ById, System.Collections.Generic.IReadOnlyDictionary<int,System.Nullable<uint>>? occupancies_BySubdivisionId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.OccupancySubdivisionId(int,System.Collections.Generic.IReadOnlyDictionary_int,System.Collections.Generic.List_int__,System.Collections.Generic.IReadOnlyDictionary_int,System.Nullable_uint__).subdivisionId'></a>

`subdivisionId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the subdivision the building is filed under\.

<a name='DiGi.GIS.PostgreSQL.Query.OccupancySubdivisionId(int,System.Collections.Generic.IReadOnlyDictionary_int,System.Collections.Generic.List_int__,System.Collections.Generic.IReadOnlyDictionary_int,System.Nullable_uint__).containerIds_ById'></a>

`containerIds_ById` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The containers of each subdivision, smallest first, as [ContainerIds\(this IReadOnlyDictionary&lt;int,PolygonalFace2D&gt;, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.ContainerIds(thisSystem.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double) 'DiGi\.GIS\.PostgreSQL\.Query\.ContainerIds\(this System\.Collections\.Generic\.IReadOnlyDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\>, double\)') gives them\.

<a name='DiGi.GIS.PostgreSQL.Query.OccupancySubdivisionId(int,System.Collections.Generic.IReadOnlyDictionary_int,System.Collections.Generic.List_int__,System.Collections.Generic.IReadOnlyDictionary_int,System.Nullable_uint__).occupancies_BySubdivisionId'></a>

`occupancies_BySubdivisionId` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The stored figure of each subdivision, [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') where the source carries none\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The identifier of the subdivision whose figure applies, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when neither the subdivision nor any of its containers carries one\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingAttributes(string)'></a>

## Query\.OpenBuildingAttributes\(string\) Method

Maps a dataset key of the open building datasets import to the attribute keys its footprints are counted by \(DiGi\.GIS\.PostgreSQL\#160\)\.

The table is seeded from the release register's `attribute_names` (GET gis/openbuilding/datasets), so it holds one entry per key the releases of that dataset actually carry. A role states which paper quantity a key stands for; a null role counts the key without interpreting it.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Classes.OpenBuildingAttribute>? OpenBuildingAttributes(string? datasetKey);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingAttributes(string).datasetKey'></a>

`datasetKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The dataset key to resolve\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OpenBuildingAttribute](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingAttribute 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingAttribute')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The attribute keys the dataset is counted by, or null when the key names no dataset\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool)'></a>

## Query\.OpenBuildingCountyId\(BoundingBox2D, IPolygonal2D, Point2D, IDictionary\<int,IPolygonal2D\>, IDictionary\<int,CountyFilingGeometry\>, IDictionary\<int,BoundingBox2D\>, IDictionary\<int,PolygonalFace2D\>, ISet\<int\>, BoundingBox2D, double, bool\) Method

Decides which county part one reprojected open building footprint is filed under, and whether a footprint that files nowhere is out of scope or a rejection \(DiGi\.GIS\.PostgreSQL\#125\)\.

The decision runs entirely in memory against the county rows loaded once per run - a query per footprint would put a database round trip on every row of a multi-million-row import (Coding - PostgreSQL.md section 3). The bounding-box pass reproduces the candidate prefilter of `GetAdministrativeAreal2DsByBoundingBox2DAsync` - the same stored envelope columns grown by the same tolerance - and the containment and overlap decision then reuses [CountyId\(this IDictionary&lt;int,IPolygonal2D&gt;, IPolygonal2D, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double) 'DiGi\.GIS\.PostgreSQL\.Query\.CountyId\(this System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D\>, DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D, double\)').

The three outcomes are told apart by the second return channel, because null alone cannot separate them:

- <b>Filed</b>: the result is a county part identifier, already inside the scope.

- <b>Filtered</b> (`rejected` false): the footprint falls outside the scope bounding box, or resolves to a county part outside the scope list. Ordinary for a run scoped to pilot areas over a nationwide file; not counted as a rejection, because nothing was lost - the row was never in scope.

- <b>Rejected</b> (`rejected` true): no county envelope reaches the footprint, or no county polygon intersects it within tolerance - a footprint outside the digitised territory, such as one carried by the Geofabrik border buffer. Counted as a rejection and never written.

A polygonal footprint files through containment and, where several parts contain it, through [CountyId\(this IDictionary&lt;int,IPolygonal2D&gt;, IPolygonal2D, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double) 'DiGi\.GIS\.PostgreSQL\.Query\.CountyId\(this System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D\>, DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D, double\)') (maximal overlap, then the smallest covering part, then the lowest identifier). A centroid files through the lowest-numbered face containing it, holes included, as [IdsByPoint2Ds\(this IDictionary&lt;int,PolygonalFace2D&gt;, IReadOnlyList&lt;Point2D&gt;, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.IdsByPoint2Ds(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.IReadOnlyList_DiGi.Geometry.Planar.Classes.Point2D_,double) 'DiGi\.GIS\.PostgreSQL\.Query\.IdsByPoint2Ds\(this System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\>, System\.Collections\.Generic\.IReadOnlyList\<DiGi\.Geometry\.Planar\.Classes\.Point2D\>, double\)') does; a centroid that no face contains within tolerance files nowhere rather than being widened to a nearest part, because a centroid carries no extent to compare distances with.

The containment test of a polygonal footprint is the cost of the whole import (DiGi.GIS.PostgreSQL#170): the ring's own InRange converts the county outline - thousands of vertices - to NetTopologySuite on every call. With `countyFilingGeometries_ByCountyId` the outline is converted and indexed once per run and the footprint once per call; the decision is the same, the multi-part tie-break included, because the tie-break still receives the rings.

```csharp
public static System.Nullable<int> OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D, DiGi.Geometry.Planar.Interfaces.IPolygonal2D? polygonal2D, DiGi.Geometry.Planar.Classes.Point2D? point2D, System.Collections.Generic.IDictionary<int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D>? polygonal2Ds_ByCountyId, System.Collections.Generic.IDictionary<int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry>? countyFilingGeometries_ByCountyId, System.Collections.Generic.IDictionary<int,DiGi.Geometry.Planar.Classes.BoundingBox2D>? boundingBox2Ds_ByCountyId, System.Collections.Generic.IDictionary<int,DiGi.Geometry.Planar.Classes.PolygonalFace2D>? polygonalFace2Ds_ByCountyId, System.Collections.Generic.ISet<int>? countyIds_Scope, DiGi.Geometry.Planar.Classes.BoundingBox2D? boundingBox2D_Scope, double tolerance, out bool rejected);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).boundingBox2D'></a>

`boundingBox2D` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The envelope of the reprojected footprint, in EPSG:2180 \(easting in X\)\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).polygonal2D'></a>

`polygonal2D` [DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')

The exterior ring a polygonal footprint files by, in EPSG:2180; null for a centroid\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).point2D'></a>

`point2D` [DiGi\.Geometry\.Planar\.Classes\.Point2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.point2d 'DiGi\.Geometry\.Planar\.Classes\.Point2D')

The centroid a point footprint files by, in EPSG:2180; null for a polygon\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).polygonal2Ds_ByCountyId'></a>

`polygonal2Ds_ByCountyId` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The exterior ring of every county part loaded for the run, keyed by part identifier\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).countyFilingGeometries_ByCountyId'></a>

`countyFilingGeometries_ByCountyId` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[CountyFilingGeometry](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry 'DiGi\.GIS\.PostgreSQL\.Classes\.CountyFilingGeometry')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The same rings indexed once per run \([CountyFilingGeometriesByCountyId\(this IDictionary&lt;int,IPolygonal2D&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.CountyFilingGeometriesByCountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_) 'DiGi\.GIS\.PostgreSQL\.Query\.CountyFilingGeometriesByCountyId\(this System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D\>\)')\); a footprint is tested against the index of a candidate where there is one and against its ring otherwise, with the same answer either way\. Null tests every candidate against its ring \- the legacy path, which converts the county outline on every call\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).boundingBox2Ds_ByCountyId'></a>

`boundingBox2Ds_ByCountyId` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The stored envelope of every county part loaded for the run, keyed by part identifier \- the same identifiers as the rings\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).polygonalFace2Ds_ByCountyId'></a>

`polygonalFace2Ds_ByCountyId` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The face of every county part loaded for the run, holes included; required for centroid filing and ignored for polygon filing\. Null for a footprint dataset\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).countyIds_Scope'></a>

`countyIds_Scope` [System\.Collections\.Generic\.ISet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iset-1 'System\.Collections\.Generic\.ISet\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iset-1 'System\.Collections\.Generic\.ISet\`1')

The identifiers of the county parts this run may write to; null when every loaded county part is in scope\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).boundingBox2D_Scope'></a>

`boundingBox2D_Scope` [DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')

The scope bounding box, in EPSG:2180; null for a run scoped by county list\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance a footprint may lie outside a part and still count as intersecting it, and the gap the envelope prefilter grows by\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingCountyId(DiGi.Geometry.Planar.Classes.BoundingBox2D,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,DiGi.Geometry.Planar.Classes.Point2D,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,System.Collections.Generic.IDictionary_int,DiGi.GIS.PostgreSQL.Classes.CountyFilingGeometry_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.BoundingBox2D_,System.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,System.Collections.Generic.ISet_int_,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,bool).rejected'></a>

`rejected` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Set true when the footprint files nowhere and the reason is a rejection rather than a scope filter\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The identifier of the county part to file under, or null when the footprint is filtered or rejected\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatches(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Collections.Generic.ISet_int_)'></a>

## Query\.OpenBuildingMatches\(IEnumerable\<OpenBuildingMatchItem\>, IEnumerable\<OpenBuildingMatchItem\>, OpenBuildingMatchParameters, ISet\<int\>\) Method

Matches the footprints of one open building dataset to the BDOT10k footprints in memory and returns the link rows of the components a county group owns \(DiGi\.GIS\.PostgreSQL\#127\)\. No I/O: the caller reads both sides \- the dataset from Storage, BDOT10k from Main \- and hands them over\.

<b>Edges.</b> Candidate pairs come from an STR tree over the BDOT10k envelopes. A pair is joined when its overlap is positive and covers at least [MinOverlapShare](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters.MinOverlapShare 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchParameters\.MinOverlapShare') of the smaller footprint, or - only when [MaxCentroidDistance](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters.MaxCentroidDistance 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchParameters\.MaxCentroidDistance') is positive - when it does not overlap and the centroids are that close. The overlap is measured with NetTopologySuite's robust overlay on geometries converted once per footprint.

<b>Classes.</b> The connected components of the edges: one and one is [OneToOne](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.OpenBuildingMatchClass.OneToOne 'DiGi\.GIS\.PostgreSQL\.Enums\.OpenBuildingMatchClass\.OneToOne') at an intersection over union of at least [IoUThreshold](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters.IoUThreshold 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchParameters\.IoUThreshold') and [OneToOneWeak](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.OpenBuildingMatchClass.OneToOneWeak 'DiGi\.GIS\.PostgreSQL\.Enums\.OpenBuildingMatchClass\.OneToOneWeak') below it; then one-to-many, many-to-one, many-to-many; a lone BDOT10k footprint is an [Omission](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.OpenBuildingMatchClass.Omission 'DiGi\.GIS\.PostgreSQL\.Enums\.OpenBuildingMatchClass\.Omission') and a lone dataset footprint a [Commission](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.OpenBuildingMatchClass.Commission 'DiGi\.GIS\.PostgreSQL\.Enums\.OpenBuildingMatchClass\.Commission'). A footprint below [MinArea](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters.MinArea 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchParameters\.MinArea') takes no part and is returned as [Excluded](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.OpenBuildingMatchClass.Excluded 'DiGi\.GIS\.PostgreSQL\.Enums\.OpenBuildingMatchClass\.Excluded'); one without a usable geometry ([Geometry](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem.Geometry 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchItem\.Geometry') null) is not returned at all - the caller counts it as rejected.

<b>Ownership.</b> A component belongs to the county part of its smallest BDOT10k key (county id, then reference, ordinal), or of its smallest dataset key when it has no BDOT10k member, and only the components owned by [countyIds\_Owned](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.OpenBuildingMatches(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Collections.Generic.ISet_int_).countyIds_Owned 'DiGi\.GIS\.PostgreSQL\.Query\.OpenBuildingMatches\(System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchItem\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchItem\>, DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchParameters, System\.Collections\.Generic\.ISet\<int\>\)\.countyIds\_Owned') are returned. A group that reads a margin across its edge therefore never returns a component the neighbouring group returns too, and nothing is counted twice. The owning footprint's centroid is the component's representative point.

<b>Areas.</b> Every row carries the area of each of its footprints and the part of it the other side covers - every overlapping footprint counts, linked or not, unioned when there are several - so the area-based completeness and correctness of the ISPRS benchmark (Rottensteiner et al., 2014) are read from the rows alone, as are size classes.

<b>Determinism.</b> Both sides are de-duplicated on (county id, key) and ordered ordinally before anything else, components are numbered in that order from one, and a component's rows are ordered by their BDOT10k then dataset member - the output is the same for the same input, under any culture.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch>? OpenBuildingMatches(System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem>? openBuildingMatchItems_Dataset, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem>? openBuildingMatchItems_BDOT, DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters? openBuildingMatchParameters, System.Collections.Generic.ISet<int>? countyIds_Owned);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatches(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Collections.Generic.ISet_int_).openBuildingMatchItems_Dataset'></a>

`openBuildingMatchItems_Dataset` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OpenBuildingMatchItem](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The dataset footprints of the group and its margin\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatches(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Collections.Generic.ISet_int_).openBuildingMatchItems_BDOT'></a>

`openBuildingMatchItems_BDOT` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OpenBuildingMatchItem](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The BDOT10k footprints of the group and its margin\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatches(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Collections.Generic.ISet_int_).openBuildingMatchParameters'></a>

`openBuildingMatchParameters` [OpenBuildingMatchParameters](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchParameters')

The rule parameters\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatches(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchItem_,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Collections.Generic.ISet_int_).countyIds_Owned'></a>

`countyIds_Owned` [System\.Collections\.Generic\.ISet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iset-1 'System\.Collections\.Generic\.ISet\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iset-1 'System\.Collections\.Generic\.ISet\`1')

The county parts whose components are returned: the group, without the margin's counties\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OpenBuildingMatch](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatch')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The link rows of the owned components, or null when any argument is null\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatchSummaries(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch_,string,int,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Nullable_System.DateTimeOffset_)'></a>

## Query\.OpenBuildingMatchSummaries\(IEnumerable\<OpenBuildingMatch\>, string, int, OpenBuildingMatchParameters, Nullable\<DateTimeOffset\>\) Method

Aggregates link rows into the completeness and geometry measures of one dataset \(DiGi\.GIS\.PostgreSQL\#127\): one total row, then one row per normalised primary source in ordinal order\.

The in-memory twin of [GetMatchSummariesAsync\(NpgsqlConnection, string, BoundingBox2D, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter.GetMatchSummariesAsync(Npgsql.NpgsqlConnection,string,DiGi.Geometry.Planar.Classes.BoundingBox2D,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingPostgreSQLConverter\.GetMatchSummariesAsync\(Npgsql\.NpgsqlConnection, string, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, int, System\.Threading\.CancellationToken\)'): the same counts, the same linear-interpolated percentiles (`percentile_cont`), the same completeness, correctness and quality of the ISPRS benchmark at object and area level, the same root mean square offsets and the same size classes, so a run that does not store its links (a sensitivity run) still reports its measures, and a fact can check the SQL against it. The definitions are those of [OpenBuildingMatchSummaryResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchSummaryResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchSummaryResult'): footprints are counted distinctly by (county id, key), classes by component, geometry measures over the one-to-one rows only, and a per-source row carries no BDOT10k figure.

Areas are read per footprint, once, from the rows it appears in; excluded footprints take no part. When any footprint lacks a stored area - a link row written before the areas were stored - the area-based measures and the size classes are null rather than computed over part of the scope.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchSummaryResult>? OpenBuildingMatchSummaries(System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch>? openBuildingMatches, string? datasetKey, int datasetId, DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters? openBuildingMatchParameters, System.Nullable<System.DateTimeOffset> computedAt);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatchSummaries(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch_,string,int,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Nullable_System.DateTimeOffset_).openBuildingMatches'></a>

`openBuildingMatches` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OpenBuildingMatch](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatch')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The link rows of the dataset over the scope\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatchSummaries(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch_,string,int,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Nullable_System.DateTimeOffset_).datasetKey'></a>

`datasetKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The dataset key the rows belong to\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatchSummaries(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch_,string,int,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Nullable_System.DateTimeOffset_).datasetId'></a>

`datasetId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The `building_dataset` register row the rows belong to\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatchSummaries(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch_,string,int,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Nullable_System.DateTimeOffset_).openBuildingMatchParameters'></a>

`openBuildingMatchParameters` [OpenBuildingMatchParameters](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchParameters')

The rule parameters the rows were computed with\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingMatchSummaries(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatch_,string,int,DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchParameters,System.Nullable_System.DateTimeOffset_).computedAt'></a>

`computedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the rows were computed, or null when not known\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OpenBuildingMatchSummaryResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingMatchSummaryResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingMatchSummaryResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The total row followed by one row per primary source, or null when the rows are null\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingPlanningDifferenceResults(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningMeasureResult_,double,double,bool)'></a>

## Query\.OpenBuildingPlanningDifferenceResults\(this IEnumerable\<OpenBuildingPlanningMeasureResult\>, double, double, bool\) Method

Compares every open dataset with BDOT10k unit by unit \(DiGi\.GIS\.PostgreSQL\#128; figure R3 reads the 1 km grid\)\.

A dataset is compared over the county parts it has rows for, at the same minimum area: there, a unit only one side fills counts as zero on the other. A county part the dataset or BDOT10k was not computed for is left out rather than reported as a difference. Units reaching outside the scope (coverage below 1) are left out unless asked for.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningDifferenceResult>? OpenBuildingPlanningDifferenceResults(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningMeasureResult>? openBuildingPlanningMeasureResults, double relativeThreshold=0.1, double shareThreshold=0.005, bool includePartial=false);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingPlanningDifferenceResults(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningMeasureResult_,double,double,bool).openBuildingPlanningMeasureResults'></a>

`openBuildingPlanningMeasureResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[OpenBuildingPlanningMeasureResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningMeasureResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingPlanningMeasureResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The measure rows of BDOT10k and of the datasets\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingPlanningDifferenceResults(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningMeasureResult_,double,double,bool).relativeThreshold'></a>

`relativeThreshold` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fraction of BDOT10k's built\-up area a significant difference must exceed\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingPlanningDifferenceResults(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningMeasureResult_,double,double,bool).shareThreshold'></a>

`shareThreshold` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fraction of the unit area a significant difference must exceed\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingPlanningDifferenceResults(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningMeasureResult_,double,double,bool).includePartial'></a>

`includePartial` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether units reaching outside the scope are compared too\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OpenBuildingPlanningDifferenceResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningDifferenceResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingPlanningDifferenceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The comparisons, ordered by dataset key and unit, or null when [openBuildingPlanningMeasureResults](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.OpenBuildingPlanningDifferenceResults(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.OpenBuildingPlanningMeasureResult_,double,double,bool).openBuildingPlanningMeasureResults 'DiGi\.GIS\.PostgreSQL\.Query\.OpenBuildingPlanningDifferenceResults\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingPlanningMeasureResult\>, double, double, bool\)\.openBuildingPlanningMeasureResults') is null\.

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingTableName(string)'></a>

## Query\.OpenBuildingTableName\(string\) Method

Maps a dataset key of the open building datasets import to the table its footprints are stored in \(DiGi\.GIS\.PostgreSQL\#125\)\.

The vocabulary is the one the issue and the readers share: `eubucco`, `overture`, `osm`, `dbsm`, `microsoft` for the five partitioned footprint tables, and `ghs_obat` for the centroid table. The comparison ignores case and surrounding whitespace, so an option written once by a human and once by a tool cannot fetch two different tables.

```csharp
public static string? OpenBuildingTableName(string? datasetKey);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.OpenBuildingTableName(string).datasetKey'></a>

`datasetKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The dataset key to resolve\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The table name the dataset's rows live in, or null when the key names no known dataset\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaByKeyCommandText()'></a>

## Query\.OrtoAreaByKeyCommandText\(\) Method

Builds the statement of [GetOrtoAreaAsync\(NpgsqlConnection, string, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter.GetOrtoAreaAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaPostgreSQLConverter\.GetOrtoAreaAsync\(Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)'): one test area by its invariant location key\.

The key is the primary key of [OrtoArea](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoArea 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoArea'), so the statement is a unique-index lookup; `LIMIT 1` states that at most one row can answer. The `object` column is read whole, cells included; a key that is not stored answers no row at all.

Parameters: `@area_key`, text.

```csharp
public static string OrtoAreaByKeyCommandText();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The statement\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaImageByAreaKeyAndEpochYearCommandText()'></a>

## Query\.OrtoAreaImageByAreaKeyAndEpochYearCommandText\(\) Method

Builds the statement of [GetOrtoAreaImageAsync\(NpgsqlConnection, string, short, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaImagePostgreSQLConverter.GetOrtoAreaImageAsync(Npgsql.NpgsqlConnection,string,short,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaImagePostgreSQLConverter\.GetOrtoAreaImageAsync\(Npgsql\.NpgsqlConnection, string, short, int, System\.Threading\.CancellationToken\)'): the materialised tile of one test area for one epoch\.

The pair `(area_key, epoch_year)` is the unique key of [OrtoAreaImage](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.OrtoAreaImage 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.OrtoAreaImage'), so the statement is a unique-index lookup answering at most one row, and `LIMIT 1` states that. The row is read from its columns - the image table has no `object` column - and a pair that was never fetched answers no row at all: a missing row and a negative row (status 1 or 2) are different answers, and only the second is cached.

Parameters: `@area_key`, text; `@epoch_year`, smallint.

```csharp
public static string OrtoAreaImageByAreaKeyAndEpochYearCommandText();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The statement\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaLabelsByAreaKeyCommandText()'></a>

## Query\.OrtoAreaLabelsByAreaKeyCommandText\(\) Method

Builds the statement of [GetOrtoAreaLabelsAsync\(NpgsqlConnection, string, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter.GetOrtoAreaLabelsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaLabelPostgreSQLConverter\.GetOrtoAreaLabelsAsync\(Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)'): the label rows filed for one test area\.

The rows are read from their columns - the label table has no `object` column - in the order the upsert writes them, ordered by epoch and then interpreter so a re-read of an unchanged area answers in the same order every time. Every identity column is selected, so the caller can tell a footprint label (`county_id` with `reference`) from a drawn-object label (`object_id`) and one interpreter's row from another's. An area that holds no labels answers no rows.

Parameters: `@area_key`, text.

```csharp
public static string OrtoAreaLabelsByAreaKeyCommandText();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The statement\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaObjectsByAreaKeyCommandText()'></a>

## Query\.OrtoAreaObjectsByAreaKeyCommandText\(\) Method

Builds the statement of [GetOrtoAreaObjectsAsync\(NpgsqlConnection, string, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter.GetOrtoAreaObjectsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaObjectPostgreSQLConverter\.GetOrtoAreaObjectsAsync\(Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)'): the polygons drawn in one test area\.

Filtered by `area_key`, the leading column of `idx_orto_area_object_area_key`, and ordered by `object_id` so a read of an unchanged area answers in the same order every time. The `object` column is read whole, polygon and metadata included; an area that holds no polygons answers no rows.

Parameters: `@area_key`, text.

```csharp
public static string OrtoAreaObjectsByAreaKeyCommandText();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The statement\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreasCommandText()'></a>

## Query\.OrtoAreasCommandText\(\) Method

Builds the statement of [GetOrtoAreasAsync\(NpgsqlConnection, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter.GetOrtoAreasAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaPostgreSQLConverter\.GetOrtoAreasAsync\(Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)'): every stored test area, ordered by its invariant location key\.

The registry holds a handful of hand-chosen test areas, so the statement reads the table whole; the `object` column is read with its cells, exactly as [OrtoAreaByKeyCommandText\(\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.OrtoAreaByKeyCommandText() 'DiGi\.GIS\.PostgreSQL\.Query\.OrtoAreaByKeyCommandText\(\)') reads one area. The order makes repeated reads, and an export assembled from them, deterministic.

Parameters: none.

```csharp
public static string OrtoAreasCommandText();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The statement\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken)'></a>

## Query\.OrtoAreaValidationAsync\(OrtoAreaPostgreSQLConverter, OrtoAreaLabelPostgreSQLConverter, OrtoAreaObjectPostgreSQLConverter, Building2DPostgreSQLConverter, OpenBuildingPostgreSQLConverter, string, Nullable\<short\>, IEnumerable\<string\>, int, CancellationToken\) Method

Asynchronously compares the interpreted reference sample of one test area with BDOT10k and, optionally, with open building datasets \(paper 01, sections 4\.4 and 5\.2; DiGi\.GIS\.WebAPI\.UI\#83\)\.

Labels of one epoch are resolved per object (footprint identity `(county_id, reference)` or drawn-object identity): the state every non-indeterminate interpreter agrees on stands, and disagreement resolves to indeterminate. A reference object is one resolved as present. A dataset footprint and a labelled object match when either contains the other's internal point; their envelopes are compared first. Footprints are counted for the area when the centre of their envelope lies inside the area's bounding box.

Every table read lives on the Main database (`orto_area`, `orto_area_label`, `orto_area_object`, `building_2d` and the open building tables), so no join across databases is needed; the matching runs in memory and is sized for 1 km test areas, not for counties.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.OrtoAreaValidationResult?> OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter? ortoAreaPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter? ortoAreaLabelPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter? ortoAreaObjectPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter? openBuildingPostgreSQLConverter, string? areaKey, System.Nullable<short> epochYear, System.Collections.Generic.IEnumerable<string>? datasetKeys, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).ortoAreaPostgreSQLConverter'></a>

`ortoAreaPostgreSQLConverter` [OrtoAreaPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaPostgreSQLConverter')

The converter reading the test area\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).ortoAreaLabelPostgreSQLConverter'></a>

`ortoAreaLabelPostgreSQLConverter` [OrtoAreaLabelPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaLabelPostgreSQLConverter')

The converter reading the area's labels\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).ortoAreaObjectPostgreSQLConverter'></a>

`ortoAreaObjectPostgreSQLConverter` [OrtoAreaObjectPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaObjectPostgreSQLConverter')

The converter reading the area's drawn objects\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter reading the BDOT10k footprints in the area\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).openBuildingPostgreSQLConverter'></a>

`openBuildingPostgreSQLConverter` [OpenBuildingPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OpenBuildingPostgreSQLConverter')

The converter reading the open dataset footprints; may be null when no dataset is requested\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).areaKey'></a>

`areaKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The invariant location key of the test area\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).epochYear'></a>

`epochYear` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The imagery epoch to evaluate, or null for the latest epoch labelled in the area\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).datasetKeys'></a>

`datasetKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The open building datasets to compare, or null to compare BDOT10k only\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoAreaValidationAsync(DiGi.GIS.PostgreSQL.Classes.OrtoAreaPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaLabelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OrtoAreaObjectPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.OpenBuildingPostgreSQLConverter,string,System.Nullable_short_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoAreaValidationResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoAreaValidationResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoAreaValidationResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result is the comparison, or null when a required converter or the area key is null, the area does not exist, or a requested dataset key is unknown or its table does not exist\.

<a name='DiGi.GIS.PostgreSQL.Query.OrtoSheetBoundingBoxCommandText()'></a>

## Query\.OrtoSheetBoundingBoxCommandText\(\) Method

Builds the statement of [GetOrtoSheetsByBoundingBoxAsync\(NpgsqlConnection, BoundingBox2D, double, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoSheetPostgreSQLConverter.GetOrtoSheetsByBoundingBoxAsync(Npgsql.NpgsqlConnection,DiGi.Geometry.Planar.Classes.BoundingBox2D,double,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoSheetPostgreSQLConverter\.GetOrtoSheetsByBoundingBoxAsync\(Npgsql\.NpgsqlConnection, DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D, double, int, System\.Threading\.CancellationToken\)'): the sheets whose footprint box intersects a box, boundaries included\.

An intersection test alone (`min_x <= @max_x AND max_x >= @min_x`) gives a btree nothing to prune: `min_x <= @max_x` holds for everything west of the box. A sheet's footprint is never wider or taller than `@extent`, so its minimum corner lies within `@extent` of the box, and both axes become a bounded range (`min_x BETWEEN @min_x - @extent AND @max_x`) served by the single-column indexes on `min_x` and `min_y`, which the planner can combine. The largest footprint of the national index of 2026-11-03 is 4.9 km (DiGi.GIS#17).

Parameters: `@min_x`, `@min_y`, `@max_x`, `@max_y` and `@extent`, all double precision.

```csharp
public static string OrtoSheetBoundingBoxCommandText();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The statement\.

<a name='DiGi.GIS.PostgreSQL.Query.ParentAdministrativeArealType(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType)'></a>

## Query\.ParentAdministrativeArealType\(this AdministrativeArealType\) Method

Gets the parent administrative areal type for the specified administrative areal type based on the administrative hierarchy\.

```csharp
public static System.Nullable<DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType> ParentAdministrativeArealType(this DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType administrativeArealType);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.ParentAdministrativeArealType(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).administrativeArealType'></a>

`administrativeArealType` [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')

The current administrative areal type\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The parent administrative areal type, or `null` if no parent exists \(e\.g\., for Country or Undefined\)\.

<a name='DiGi.GIS.PostgreSQL.Query.ParentIdColumnName(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType)'></a>

## Query\.ParentIdColumnName\(this AdministrativeArealType\) Method

Gets the name of the database column that stores the identifier of the parent administrative area for a given administrative areal type\.

This is the column of the level <b>directly above</b>. A search that has to step over an empty level - m. Poznan holds no `gmina` feature, so its subdivisions hang off the county - knows which ancestor it matched and should use [IdColumnName\(this AdministrativeArealType\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.IdColumnName(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType) 'DiGi\.GIS\.PostgreSQL\.Query\.IdColumnName\(this DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType\)') with that type instead.

```csharp
public static string? ParentIdColumnName(this DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType administrativeArealType);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.ParentIdColumnName(thisDiGi.GIS.PostgreSQL.Enums.AdministrativeArealType).administrativeArealType'></a>

`administrativeArealType` [AdministrativeArealType](DiGi.GIS.PostgreSQL.Enums.md#DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType 'DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType')

The type of the administrative area\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The name of the parent ID column as a string, or null if no parent column exists for the specified type\.

<a name='DiGi.GIS.PostgreSQL.Query.PartitionCommandText(string,int)'></a>

## Query\.PartitionCommandText\(string, int\) Method

Builds the statement that creates one county partition of a list\-partitioned table and leaves it with statistics\.

A partition PostgreSQL has never analysed reports `reltuples = -1`, and an empty one stays that way for good - autovacuum analyses on modifications, and nothing ever modifies it. Every estimated count then reads it as "not measured" rather than as zero, and one such partition voids the aggregate of the whole voivodeship it sits in. The statement therefore analyses the partition right after creating it, and only then: the check on `reltuples` keeps the analyse off the path of every later write, which creates nothing and would otherwise pay for a statistics pass over the whole partition on each batch.

```csharp
public static string PartitionCommandText(string tableName, int countyId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.PartitionCommandText(string,int).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the partitioned table\.

<a name='DiGi.GIS.PostgreSQL.Query.PartitionCommandText(string,int).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county the partition holds; it names the partition and is its single list value\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The SQL text creating the partition if it is absent and analysing it if it has never been analysed\.

<a name='DiGi.GIS.PostgreSQL.Query.Percentile(thisSystem.Collections.Generic.IReadOnlyList_double_,double)'></a>

## Query\.Percentile\(this IReadOnlyList\<double\>, double\) Method

Computes a percentile of values sorted ascending, interpolating linearly between the two neighbouring ranks, as PostgreSQL's `percentile_cont` does\.

```csharp
public static System.Nullable<double> Percentile(this System.Collections.Generic.IReadOnlyList<double>? values, double fraction);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Percentile(thisSystem.Collections.Generic.IReadOnlyList_double_,double).values'></a>

`values` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The values, sorted ascending\.

<a name='DiGi.GIS.PostgreSQL.Query.Percentile(thisSystem.Collections.Generic.IReadOnlyList_double_,double).fraction'></a>

`fraction` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fraction, from 0 to 1; 0\.5 is the median\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The percentile, or null when there is no value or the fraction is outside 0 to 1\.

<a name='DiGi.GIS.PostgreSQL.Query.Polygonal2DsByCountyId(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_)'></a>

## Query\.Polygonal2DsByCountyId\(this IEnumerable\<AdministrativeAreal2D\>\) Method

Derives the polygon of each county row once, keyed by the identifier of the row it came from\.

A row stores its geometry as JSON, so reading its polygon deserializes the whole object - and a county polygon carries thousands of vertices. Deciding many buildings against the same parts should derive them once through this and pass the result to [CountyId\(this IDictionary&lt;int,IPolygonal2D&gt;, IPolygonal2D, double\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.CountyId(thisSystem.Collections.Generic.IDictionary_int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D_,DiGi.Geometry.Planar.Interfaces.IPolygonal2D,double) 'DiGi\.GIS\.PostgreSQL\.Query\.CountyId\(this System\.Collections\.Generic\.IDictionary\<int,DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D\>, DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D, double\)'), rather than handing the rows themselves to the other overload, which repeats the conversion for every building.

A row whose geometry cannot be read is left out, so the result holds only parts that can actually be tested against.

```csharp
public static System.Collections.Generic.Dictionary<int,DiGi.Geometry.Planar.Interfaces.IPolygonal2D> Polygonal2DsByCountyId(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D>? administrativeAreal2Ds);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Polygonal2DsByCountyId(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_).administrativeAreal2Ds'></a>

`administrativeAreal2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county rows to derive polygons from\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.ipolygonal2d 'DiGi\.Geometry\.Planar\.Interfaces\.IPolygonal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
The external edge of each row that has one, keyed by row identifier\. Empty when nothing could be derived\.

<a name='DiGi.GIS.PostgreSQL.Query.PolygonalFace2DsById(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_)'></a>

## Query\.PolygonalFace2DsById\(this IEnumerable\<AdministrativeAreal2D\>\) Method

Derives the face of each row once, keyed by the identifier of the row it came from\.

Reading a row's geometry deserializes the whole stored object, and the property that exposes the face hands back a clone on every access - so a caller deciding many points against the same rows should derive the faces once through this and test against the result, rather than reaching through the rows again for each point.

The whole face is kept, holes included, unlike [Polygonal2DsByCountyId\(this IEnumerable&lt;AdministrativeAreal2D&gt;\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Polygonal2DsByCountyId(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_) 'DiGi\.GIS\.PostgreSQL\.Query\.Polygonal2DsByCountyId\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D\>\)'), which keeps only the outer ring. An area that excludes a town inside it is a face with a hole, and a point in that town belongs to the town rather than to the area around it - testing against the outer ring alone would claim it.

A row whose geometry cannot be read is left out, so the result holds only rows that can actually be tested against.

```csharp
public static System.Collections.Generic.Dictionary<int,DiGi.Geometry.Planar.Classes.PolygonalFace2D> PolygonalFace2DsById(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D>? administrativeAreal2Ds);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.PolygonalFace2DsById(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D_).administrativeAreal2Ds'></a>

`administrativeAreal2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AdministrativeAreal2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2D 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The rows to derive faces from\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.polygonalface2d 'DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
The face of each row that has one, keyed by row identifier\. Empty when nothing could be derived\.

<a name='DiGi.GIS.PostgreSQL.Query.Population(thisDiGi.GIS.Classes.StatisticalDataCollection)'></a>

## Query\.Population\(this StatisticalDataCollection\) Method

Retrieves the demographic population yearly data series from the statistical data collection, scaling BDL values to individual counts if applicable\.

```csharp
public static DiGi.GIS.Classes.StatisticalYearlyDoubleData? Population(this DiGi.GIS.Classes.StatisticalDataCollection? statisticalDataCollection);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Population(thisDiGi.GIS.Classes.StatisticalDataCollection).statisticalDataCollection'></a>

`statisticalDataCollection` [DiGi\.GIS\.Classes\.StatisticalDataCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticaldatacollection 'DiGi\.GIS\.Classes\.StatisticalDataCollection')

The statistical data collection containing demographic information\.

#### Returns
[DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalyearlydoubledata 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData')  
A [DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.statisticalyearlydoubledata 'DiGi\.GIS\.Classes\.StatisticalYearlyDoubleData') containing normalized yearly population counts, or null if no population series is found\.

<a name='DiGi.GIS.PostgreSQL.Query.PrimarySource(System.Text.Json.Nodes.JsonObject)'></a>

## Query\.PrimarySource\(JsonObject\) Method

Normalises a footprint's per\-object provenance into the closed `primary_source` vocabulary the footprint tables store \(DiGi\.GIS\.PostgreSQL\#125\)\.

Each dataset states its origin differently, so the evidence is read in a fixed order and the first match wins, making the result independent of key order: the reader's own dataset key (the OSM reader writes `dataset = "osm"`), then the Microsoft reader's `quadkey`, then the entries of an Overture `sources` array in their published order, then the source-valued columns - EUBUCCO's `*_source` columns and DBSM's `source` column, where a `gov-*` value is a register, a value containing `osm` is OpenStreetMap, a value containing `microsoft` is Microsoft and a value containing `esri` is Esri. A DBSM value of `ESA` classifies to none of them and becomes `other`, and so does a GHS-OBAT row, whose only evidence is the `overture_id` link. A row with no provenance at all becomes `other`, so the column is populated for every stored row.

Real releases use short codes as well (DiGi.GIS.PostgreSQL#133): Overture names OpenStreetMap in full (`OpenStreetMap` classifies as `osm`), EUBUCCO v0.2 names Microsoft `msft`, and DBSM R2025 uses `eub` (the authoritative part of EUBUCCO v0.1, a register), `msb` (Microsoft Buildings) and `osm`; the short codes are matched exactly. An EUBUCCO `geometry_source` that classifies decides alone, because it names the origin of the footprint itself.

Among several other source-valued columns the strongest evidence wins (`register` before `osm` before `microsoft` before `esri`), so an EUBUCCO row whose geometry comes from a register and whose height comes from OpenStreetMap is filed as the register that produced its geometry.

```csharp
public static string PrimarySource(System.Text.Json.Nodes.JsonObject? provenance);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.PrimarySource(System.Text.Json.Nodes.JsonObject).provenance'></a>

`provenance` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The per\-object provenance, or null when the dataset defines none for the row\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
One of the [PrimarySource](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.PrimarySource 'DiGi\.GIS\.PostgreSQL\.Constants\.PrimarySource') values; never null\.

<a name='DiGi.GIS.PostgreSQL.Query.R2(thisSystem.Collections.Generic.IReadOnlyList_DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem_)'></a>

## Query\.R2\(this IReadOnlyList\<PopulationGridComparisonItem\>\) Method

Gets the predictive coefficient of determination of a census grid comparison: `1 − Σe² / Σ(census − mean)²` over the cells whose census value is present \(DiGi\.GIS\.PostgreSQL\#106\)\.

The definition is the predictive one - the residual sum of squares against the census values' own variance - so the figure may be negative: a model that is worse than the mean of the census values scores below zero, and it is reported that way rather than clamped. It is a different number from a squared Pearson correlation, and the paper has to say which one it cites.

The result is null when fewer than two cells carry a census value (the variance of one value is zero by definition) or when the census values carry no variance at all - a county of identical cells has nothing for a model to explain.

```csharp
public static System.Nullable<double> R2(this System.Collections.Generic.IReadOnlyList<DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem>? populationGridComparisonItems);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.R2(thisSystem.Collections.Generic.IReadOnlyList_DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem_).populationGridComparisonItems'></a>

`populationGridComparisonItems` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[PopulationGridComparisonItem](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.PopulationGridComparisonItem 'DiGi\.GIS\.PostgreSQL\.Classes\.PopulationGridComparisonItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The per\-cell rows of the comparison\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The coefficient of determination, which may be negative, or null when it cannot be derived\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken)'></a>

## Query\.RandomBuilding2DReferenceWithoutUserYearBuiltAsync\(this OrtoDatasPostgreSQLConverter, AdministrativeAreal2DPostgreSQLConverter, YearBuiltDataPostgreSQLConverter, IEnumerable\<int\>, int, int, int, CancellationToken\) Method

Asynchronously draws one building that has orthophoto coverage and no user\-provided year built yet, optionally confined to specific `building_2d` parts\.

The orthophoto rows live in the storage database and the building, year-built and administrative rows in the main one, so this cannot be a join and is not one (the same split [SubdivisionLinksAsync\(this OrtoDatasPostgreSQLConverter, Building2DPostgreSQLConverter, int, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.SubdivisionLinksAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Query\.SubdivisionLinksAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, int, int, int, System\.Threading\.CancellationToken\)') works across). Stage 1 draws a county code from the parts that hold orthophotos, weighted by the estimated rows of the parts ([GetEstimatedCountsAsync\(IEnumerable&lt;int&gt;, bool, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter.GetEstimatedCountsAsync(System.Collections.Generic.IEnumerable_int_,bool,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.GetEstimatedCountsAsync\(System\.Collections\.Generic\.IEnumerable\<int\>, bool, int, int, System\.Threading\.CancellationToken\)'), storage side) over the county references ([GetAdministrativeAreal2DReferencesByAdministrativeArealTypeAsync\(AdministrativeArealType, Nullable&lt;int&gt;, bool, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter.GetAdministrativeAreal2DReferencesByAdministrativeArealTypeAsync(DiGi.GIS.PostgreSQL.Enums.AdministrativeArealType,System.Nullable_int_,bool,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter\.GetAdministrativeAreal2DReferencesByAdministrativeArealTypeAsync\(DiGi\.GIS\.PostgreSQL\.Enums\.AdministrativeArealType, System\.Nullable\<int\>, bool, int, System\.Threading\.CancellationToken\)'), main side). Stage 2 draws a batch of references from the code's parts without reading the imagery ([GetRandomReferencesByCountyIdsAsync\(IEnumerable&lt;int&gt;, int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter.GetRandomReferencesByCountyIdsAsync(System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.GetRandomReferencesByCountyIdsAsync\(System\.Collections\.Generic\.IEnumerable\<int\>, int, int, System\.Threading\.CancellationToken\)')), keeps the ones that are buildings without a user entry ([GetBuilding2DReferencesWithoutUserYearBuiltAsync\(IEnumerable&lt;int&gt;, IEnumerable&lt;string&gt;, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter.GetBuilding2DReferencesWithoutUserYearBuiltAsync(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.YearBuiltDataPostgreSQLConverter\.GetBuilding2DReferencesWithoutUserYearBuiltAsync\(System\.Collections\.Generic\.IEnumerable\<int\>, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Threading\.CancellationToken\)')), and answers the first survivor that holds at least one photo year ([GetYearsByReferenceAsync\(string, Nullable&lt;int&gt;, bool, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter.GetYearsByReferenceAsync(string,System.Nullable_int_,bool,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.GetYearsByReferenceAsync\(string, System\.Nullable\<int\>, bool, int, System\.Threading\.CancellationToken\)')), so the drawn building always carries a card.

A code whose parts yield nothing within [maxBatchCount](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).maxBatchCount 'DiGi\.GIS\.PostgreSQL\.Query\.RandomBuilding2DReferenceWithoutUserYearBuiltAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.YearBuiltDataPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<int\>, int, int, int, System\.Threading\.CancellationToken\)\.maxBatchCount') batches is removed and redrawn, so the loop is bounded by codes times batches; `null` is the answer when nothing is left. [countyIds](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).countyIds 'DiGi\.GIS\.PostgreSQL\.Query\.RandomBuilding2DReferenceWithoutUserYearBuiltAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.YearBuiltDataPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<int\>, int, int, int, System\.Threading\.CancellationToken\)\.countyIds') are `building_2d` part ids, never county codes; `null` or empty draws from every covered part, and an id that names no covered part simply falls out of the pool. A building holding only `PredictedYearBuilt` entries is eligible; a `UserYearBuilt` of any relation is not, because a bound is still a verification.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.Building2DReference?> RandomBuilding2DReferenceWithoutUserYearBuiltAsync(this DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter? ortoDatasPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter? yearBuiltDataPostgreSQLConverter, System.Collections.Generic.IEnumerable<int>? countyIds=null, int batchSize=64, int maxBatchCount=4, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).ortoDatasPostgreSQLConverter'></a>

`ortoDatasPostgreSQLConverter` [OrtoDatasPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter')

The converter reading the orthophoto store\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).administrativeAreal2DPostgreSQLConverter'></a>

`administrativeAreal2DPostgreSQLConverter` [AdministrativeAreal2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter')

The converter reading the administrative areas, in the main store\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).yearBuiltDataPostgreSQLConverter'></a>

`yearBuiltDataPostgreSQLConverter` [YearBuiltDataPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.YearBuiltDataPostgreSQLConverter')

The converter reading the buildings and their year\-built rows, in the main store\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The `building_2d` part ids to confine the draw to, or null/empty to draw from every covered part\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many references one storage\-side draw takes before the main side filters them\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).maxBatchCount'></a>

`maxBatchCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many batches a drawn code is given before it is removed from the pool\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomBuilding2DReferenceWithoutUserYearBuiltAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.YearBuiltDataPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe while waiting for the task to complete\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Building2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains the drawn [Building2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DReference'), or null when a converter is missing, either side could not be read, or no covered \(and requested\) county part yields a candidate\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomSeed(int,int)'></a>

## Query\.RandomSeed\(int, int\) Method

Combines a run seed with a county row identifier into a seed for that county alone\.

A single generator advanced across counties makes each county's draw depend on how many items every preceding county held, so changing the scope of a run - or the population of one county - changes what every county after it draws. Seeding per county removes that: a county draws the same sample whether it is verified on its own, with its voivodeship, or nationally.

<b>Do not replace this with <see cref="M:System.HashCode.Combine``2(``0,``1)"/>.</b> That mixes in a seed randomized per process, so it returns a different value on every run - the opposite of what this exists to provide.

```csharp
public static int RandomSeed(int randomSeed, int countyId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.RandomSeed(int,int).randomSeed'></a>

`randomSeed` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The seed identifying the run\.

<a name='DiGi.GIS.PostgreSQL.Query.RandomSeed(int,int).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county row\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The seed to draw that county's sample with\.

<a name='DiGi.GIS.PostgreSQL.Query.RetirePoisonReferencesCommandText(string)'></a>

## Query\.RetirePoisonReferencesCommandText\(string\) Method

Builds the poison\-row retirement statement of an update queue: deletes every entry that reached the attempt ceiling and returns what was discarded, so the caller can log each retired entry at Error\.

The predicate is a plain `attempts >= @maxAttempts` rather than `COALESCE(attempts, 0) >= @maxAttempts`. The column is `INT NOT NULL DEFAULT 0` and `ADD COLUMN IF NOT EXISTS attempts INT NOT NULL DEFAULT 0` backfills the rows that predate it, so it can never be null - and wrapping it in `COALESCE` is what made the predicate unsargable: the statement walked every row of the queue at the start of every claim, until the walk outlasted the command timeout and the claim returned nothing at all (DiGi.GIS.PostgreSQL#145). The table carries a plain btree on `attempts` for it, because a partial index cannot follow a parameterized ceiling (see [TableAsync\_Building2DReference\(this NpgsqlConnection, string, int, CancellationToken\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Create.TableAsync_Building2DReference(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Create\.TableAsync\_Building2DReference\(this Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)')).

Parameters: `@maxAttempts`, integer.

```csharp
public static string RetirePoisonReferencesCommandText(string tableName);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.RetirePoisonReferencesCommandText(string).tableName'></a>

`tableName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The queue table to retire from\. An identifier, interpolated at the call site from the whitelisted constants \- a parameter cannot name a table\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The statement\.

<a name='DiGi.GIS.PostgreSQL.Query.RoofArea(thisDiGi.CityGML.Classes.Building)'></a>

## Query\.RoofArea\(this Building\) Method

Sums the areas of a CityGML building's roof surfaces, measured in the plane of each surface, so a pitched roof counts its slopes and not their projection\.

```csharp
public static System.Nullable<double> RoofArea(this DiGi.CityGML.Classes.Building? building);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.RoofArea(thisDiGi.CityGML.Classes.Building).building'></a>

`building` [DiGi\.CityGML\.Classes\.Building](https://learn.microsoft.com/en-us/dotnet/api/digi.citygml.classes.building 'DiGi\.CityGML\.Classes\.Building')

The CityGML building\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The roof area in square metres, or null when the building is null or has no roof surface with a geometry\.

<a name='DiGi.GIS.PostgreSQL.Query.RowsByCountyIdAndReference(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Core.IO.Table.Classes.Column,DiGi.Core.IO.Table.Classes.Column)'></a>

## Query\.RowsByCountyIdAndReference\(this Table, Column, Column\) Method

Indexes the rows of a table by their county identifier and reference so that a caller matching a collection of items against them does not rescan the table for each one\.

Rows are read from the back, so where several rows carry the same county and reference the one at the highest index wins - which is what a backwards scan stopping at its first hit did.

```csharp
public static System.Collections.Generic.Dictionary<(int,string),DiGi.Core.IO.Table.Classes.Row> RowsByCountyIdAndReference(this DiGi.Core.IO.Table.Classes.Table? table, DiGi.Core.IO.Table.Classes.Column? column_CountyId, DiGi.Core.IO.Table.Classes.Column? column_Reference);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.RowsByCountyIdAndReference(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Core.IO.Table.Classes.Column,DiGi.Core.IO.Table.Classes.Column).table'></a>

`table` [DiGi\.Core\.IO\.Table\.Classes\.Table](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.table 'DiGi\.Core\.IO\.Table\.Classes\.Table')

The table whose rows are indexed\.

<a name='DiGi.GIS.PostgreSQL.Query.RowsByCountyIdAndReference(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Core.IO.Table.Classes.Column,DiGi.Core.IO.Table.Classes.Column).column_CountyId'></a>

`column_CountyId` [DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')

The county identifier column\.

<a name='DiGi.GIS.PostgreSQL.Query.RowsByCountyIdAndReference(thisDiGi.Core.IO.Table.Classes.Table,DiGi.Core.IO.Table.Classes.Column,DiGi.Core.IO.Table.Classes.Column).column_Reference'></a>

`column_Reference` [DiGi\.Core\.IO\.Table\.Classes\.Column](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.column 'DiGi\.Core\.IO\.Table\.Classes\.Column')

The reference column\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Core\.IO\.Table\.Classes\.Row](https://learn.microsoft.com/en-us/dotnet/api/digi.core.io.table.classes.row 'DiGi\.Core\.IO\.Table\.Classes\.Row')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A dictionary of rows keyed by county identifier and reference\. Rows missing either value are not included\. Never null\.

<a name='DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random)'></a>

## Query\.Sample\<T\>\(this IEnumerable\<T\>, int, Random\) Method

Draws a reproducible sample of the given size from a collection\.

A partial Fisher-Yates shuffle over a copy: every item is equally likely to be drawn and none is drawn twice, without shuffling a list that can hold tens of thousands of entries in full.

The draw consumes exactly one value from [random](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random).random 'DiGi\.GIS\.PostgreSQL\.Query\.Sample\<T\>\(this System\.Collections\.Generic\.IEnumerable\<T\>, int, System\.Random\)\.random') per item returned, so a generator shared across several calls hands each call a different stream depending on how large the preceding populations were. Seed a fresh generator per call with [RandomSeed\(int, int\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.RandomSeed(int,int) 'DiGi\.GIS\.PostgreSQL\.Query\.RandomSeed\(int, int\)') when the draws are meant to be independent of one another.

```csharp
public static System.Collections.Generic.List<T>? Sample<T>(this System.Collections.Generic.IEnumerable<T>? values, int sampleSize, System.Random? random);
```
#### Type parameters

<a name='DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random).T'></a>

`T`

The item type\.
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random).values'></a>

`values` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[T](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random).T 'DiGi\.GIS\.PostgreSQL\.Query\.Sample\<T\>\(this System\.Collections\.Generic\.IEnumerable\<T\>, int, System\.Random\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The items to draw from\.

<a name='DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random).sampleSize'></a>

`sampleSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of items to draw\. A value of zero or less takes them all\.

<a name='DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random).random'></a>

`random` [System\.Random](https://learn.microsoft.com/en-us/dotnet/api/system.random 'System\.Random')

The random source, seeded by the caller so the draw can be repeated\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[T](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random).T 'DiGi\.GIS\.PostgreSQL\.Query\.Sample\<T\>\(this System\.Collections\.Generic\.IEnumerable\<T\>, int, System\.Random\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The drawn items, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when [values](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random).values 'DiGi\.GIS\.PostgreSQL\.Query\.Sample\<T\>\(this System\.Collections\.Generic\.IEnumerable\<T\>, int, System\.Random\)\.values') or [random](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.Sample_T_(thisSystem.Collections.Generic.IEnumerable_T_,int,System.Random).random 'DiGi\.GIS\.PostgreSQL\.Query\.Sample\<T\>\(this System\.Collections\.Generic\.IEnumerable\<T\>, int, System\.Random\)\.random') is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.PostgreSQL.Query.SearchText(string)'></a>

## Query\.SearchText\(string\) Method

Normalises free text for the address search: the one form both the stored `search_text` column of [AddressPoint](DiGi.GIS.PostgreSQL.Constants.md#DiGi.GIS.PostgreSQL.Constants.TableName.AddressPoint 'DiGi\.GIS\.PostgreSQL\.Constants\.TableName\.AddressPoint') and every search query are reduced to, so the two can never diverge\.

Steps: lower-cased with the invariant culture; `ł` mapped to `l` (it has no canonical decomposition, so [System\.Text\.NormalizationForm\.FormD](https://learn.microsoft.com/en-us/dotnet/api/system.text.normalizationform.formd 'System\.Text\.NormalizationForm\.FormD') leaves it alone); diacritics removed by decomposing and dropping the non-spacing marks; every character that is neither a letter nor a digit turned into a space; the street-type tokens `ul`, `al`, `pl`, `os` and `rondo` dropped; whitespace collapsed. Only whole tokens are dropped, so `ulica` or `plac` stay.

This replaces `unaccent()` on the database side, which is not `IMMUTABLE` and so cannot back an index. The result does not depend on [System\.Globalization\.CultureInfo\.CurrentCulture](https://learn.microsoft.com/en-us/dotnet/api/system.globalization.cultureinfo.currentculture 'System\.Globalization\.CultureInfo\.CurrentCulture').

```csharp
public static string? SearchText(string? text);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.SearchText(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text to normalise\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The normalised text, or null when [text](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.SearchText(string).text 'DiGi\.GIS\.PostgreSQL\.Query\.SearchText\(string\)\.text') is null or holds no letter or digit\. When the text holds nothing but street\-type tokens they are kept, so a street named `Rondo` is still searchable\.

<a name='DiGi.GIS.PostgreSQL.Query.SearchText(thisDiGi.GIS.Classes.AddressPoint)'></a>

## Query\.SearchText\(this AddressPoint\) Method

Builds the normalised `search_text` of an address point: `"<street> <locality>"`, or the locality alone for a locality without streets, reduced by [SearchText\(string\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.SearchText(string) 'DiGi\.GIS\.PostgreSQL\.Query\.SearchText\(string\)')\.

```csharp
public static string? SearchText(this DiGi.GIS.Classes.AddressPoint? addressPoint);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.SearchText(thisDiGi.GIS.Classes.AddressPoint).addressPoint'></a>

`addressPoint` [DiGi\.GIS\.Classes\.AddressPoint](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.addresspoint 'DiGi\.GIS\.Classes\.AddressPoint')

The address point\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The normalised search text, or null when the address point is null or has neither a street nor a locality name\.

<a name='DiGi.GIS.PostgreSQL.Query.SiblingCountyGroups(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference_)'></a>

## Query\.SiblingCountyGroups\(this IEnumerable\<AdministrativeAreal2DReference\>\) Method

Groups county polygon parts by code: every part is mapped to the full set of parts that share its code\.

A county code is not a key - it names one row per polygon part - so the result is keyed by part `Id`, and a part with no usable code groups with itself. This is the single definition the building data update uses to reach a building under every part of its subdivision's parent county.

```csharp
public static System.Collections.Generic.Dictionary<int,System.Collections.Generic.HashSet<int>> SiblingCountyGroups(this System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference>? countyReferences);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.SiblingCountyGroups(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference_).countyReferences'></a>

`countyReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[AdministrativeAreal2DReference](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DReference 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

County references to group\. May be [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'), in which case the result is empty\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
A map from each county part `Id` to the set of part `Id`s sharing its code; a code\-less part maps to itself\.

<a name='DiGi.GIS.PostgreSQL.Query.SiblingCountyIdsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken)'></a>

## Query\.SiblingCountyIdsAsync\(this AdministrativeAreal2DPostgreSQLConverter, IEnumerable\<int\>, int, CancellationToken\) Method

Widens county rows to every polygon part of the codes they name\.

A county whose territory is disconnected is stored as one row per part, and a building's data is filed under the part holding its `building_2d` row - so a caller naming one part, such as a visitor whose building view carries a single county id, may be looking at data stored under a sibling. The answer never crosses into a county the caller did not name.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.HashSet<int>?> SiblingCountyIdsAsync(this DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter, System.Collections.Generic.IEnumerable<int>? countyIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.SiblingCountyIdsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).administrativeAreal2DPostgreSQLConverter'></a>

`administrativeAreal2DPostgreSQLConverter` [AdministrativeAreal2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter')

The converter used to read the codes of the rows and the parts of the codes\.

<a name='DiGi.GIS.PostgreSQL.Query.SiblingCountyIdsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county rows to widen\.

<a name='DiGi.GIS.PostgreSQL.Query.SiblingCountyIdsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the lookups\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.SiblingCountyIdsAsync(thisDiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to observe\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The given rows together with every part of their codes; an empty set when no row is given; `null` when a lookup could not run\.

<a name='DiGi.GIS.PostgreSQL.Query.SourcePathsOutOfScopeAsync(System.Collections.Generic.IEnumerable_string_,DiGi.GIS.IO.Enums.BuildingDataset,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.BoundingBox2D_,double,System.Threading.CancellationToken)'></a>

## Query\.SourcePathsOutOfScopeAsync\(IEnumerable\<string\>, BuildingDataset, IEnumerable\<BoundingBox2D\>, double, CancellationToken\) Method

Selects the source files of an open building release that cannot reach an import's scope, so the import can leave them unread \(DiGi\.GIS\.PostgreSQL\#170\): a nationwide release read for a few counties otherwise spends most of its time on files that keep nothing\.

Each file's own extent comes from [DiGi\.GIS\.IO\.Query\.SourceExtentAsync\(System\.String,DiGi\.GIS\.IO\.Enums\.BuildingDataset,System\.Threading\.CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.io.query.sourceextentasync#digi-gis-io-query-sourceextentasync(system-string-digi-gis-io-enums-buildingdataset-system-threading-cancellationtoken) 'DiGi\.GIS\.IO\.Query\.SourceExtentAsync\(System\.String,DiGi\.GIS\.IO\.Enums\.BuildingDataset,System\.Threading\.CancellationToken\)') in the file's reference system. It is carried into EPSG:2180 through the same transformations the import uses - sampled along its four edges, because a box does not stay a box under a change of projection - and the envelope of the samples is compared with every scope box grown by [margin](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.SourcePathsOutOfScopeAsync(System.Collections.Generic.IEnumerable_string_,DiGi.GIS.IO.Enums.BuildingDataset,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.BoundingBox2D_,double,System.Threading.CancellationToken).margin 'DiGi\.GIS\.PostgreSQL\.Query\.SourcePathsOutOfScopeAsync\(System\.Collections\.Generic\.IEnumerable\<string\>, DiGi\.GIS\.IO\.Enums\.BuildingDataset, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D\>, double, System\.Threading\.CancellationToken\)\.margin'). A file is selected only when that envelope reaches none of them.

Every doubt reads the file: no extent (CSV, PBF, a GeoPackage without a registered R-tree, a GeoParquet without a declared bbox), an unsupported reference system, a transformation that cannot be built or a sample that does not land on a finite point. Leaving a file out is therefore only ever a saving - the rows a run stores are the same either way - while the footprints of the files left out are counted nowhere, neither as out of scope nor as rejected.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<string>> SourcePathsOutOfScopeAsync(System.Collections.Generic.IEnumerable<string>? paths, DiGi.GIS.IO.Enums.BuildingDataset buildingDataset, System.Collections.Generic.IEnumerable<DiGi.Geometry.Planar.Classes.BoundingBox2D?>? boundingBox2Ds_Scope, double margin, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.SourcePathsOutOfScopeAsync(System.Collections.Generic.IEnumerable_string_,DiGi.GIS.IO.Enums.BuildingDataset,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.BoundingBox2D_,double,System.Threading.CancellationToken).paths'></a>

`paths` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The source files of the release\.

<a name='DiGi.GIS.PostgreSQL.Query.SourcePathsOutOfScopeAsync(System.Collections.Generic.IEnumerable_string_,DiGi.GIS.IO.Enums.BuildingDataset,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.BoundingBox2D_,double,System.Threading.CancellationToken).buildingDataset'></a>

`buildingDataset` [DiGi\.GIS\.IO\.Enums\.BuildingDataset](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.io.enums.buildingdataset 'DiGi\.GIS\.IO\.Enums\.BuildingDataset')

The dataset the files belong to; it selects the format\.

<a name='DiGi.GIS.PostgreSQL.Query.SourcePathsOutOfScopeAsync(System.Collections.Generic.IEnumerable_string_,DiGi.GIS.IO.Enums.BuildingDataset,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.BoundingBox2D_,double,System.Threading.CancellationToken).boundingBox2Ds_Scope'></a>

`boundingBox2Ds_Scope` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.classes.boundingbox2d 'DiGi\.Geometry\.Planar\.Classes\.BoundingBox2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The scope in EPSG:2180: the envelope of every county part in scope, or the scope bounding box\. A null envelope among them, a null or an empty scope selects nothing\.

<a name='DiGi.GIS.PostgreSQL.Query.SourcePathsOutOfScopeAsync(System.Collections.Generic.IEnumerable_string_,DiGi.GIS.IO.Enums.BuildingDataset,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.BoundingBox2D_,double,System.Threading.CancellationToken).margin'></a>

`margin` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance in metres a footprint filed under a file's extent may reach beyond it, plus the import's filing tolerance; a file whose extent comes this close to the scope is read\.

<a name='DiGi.GIS.PostgreSQL.Query.SourcePathsOutOfScopeAsync(System.Collections.Generic.IEnumerable_string_,DiGi.GIS.IO.Enums.BuildingDataset,System.Collections.Generic.IEnumerable_DiGi.Geometry.Planar.Classes.BoundingBox2D_,double,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result is the files that cannot reach the scope, in the order given; empty when every file must be read\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionCoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,double,int,System.Threading.CancellationToken)'></a>

## Query\.SubdivisionCoveragesAsync\(this OrtoDatasPostgreSQLConverter, Building2DPostgreSQLConverter, AdministrativeAreal2DPostgreSQLConverter, int, double, int, CancellationToken\) Method

Asynchronously measures, for one county, how much of each of its subdivisions' buildings the orthophoto store holds\.

The subdivisions measured are those filed under the county part and under every sibling part sharing its code (the parent lookup widens by code on its own): a subdivision's `county_id` names one part, and the buildings it holds may be filed under another. Each is measured by its polygon through [CoveragesAsync\(this OrtoDatasPostgreSQLConverter, Building2DPostgreSQLConverter, int, IReadOnlyDictionary&lt;int,PolygonalFace2D&gt;, double, int, CancellationToken\)](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.CoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,System.Collections.Generic.IReadOnlyDictionary_int,DiGi.Geometry.Planar.Classes.PolygonalFace2D_,double,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Query\.CoveragesAsync\(this DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter, DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter, int, System\.Collections\.Generic\.IReadOnlyDictionary\<int,DiGi\.Geometry\.Planar\.Classes\.PolygonalFace2D\>, double, int, System\.Threading\.CancellationToken\)'), which is where the counting and its caveats live - in particular that where the layer nests, a building is counted for every subdivision containing it, so the results of a city and its districts overlap and must not be summed.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.GIS.PostgreSQL.Classes.OrtoDatasCoverageResult>?> SubdivisionCoveragesAsync(this DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter? ortoDatasPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter, int countyId, double tolerance=0.001, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionCoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,double,int,System.Threading.CancellationToken).ortoDatasPostgreSQLConverter'></a>

`ortoDatasPostgreSQLConverter` [OrtoDatasPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter')

The converter reading the orthophoto store\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionCoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,double,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter reading the building store\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionCoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,double,int,System.Threading.CancellationToken).administrativeAreal2DPostgreSQLConverter'></a>

`administrativeAreal2DPostgreSQLConverter` [AdministrativeAreal2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.AdministrativeAreal2DPostgreSQLConverter')

The converter reading the subdivisions and the county parts\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionCoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,double,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county to measure\. One polygon part, not a code \- a multi\-part county is measured a part at a time\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionCoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,double,int,System.Threading.CancellationToken).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance of the containment test\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionCoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,double,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionCoveragesAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.AdministrativeAreal2DPostgreSQLConverter,int,double,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe while waiting for the task to complete\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[OrtoDatasCoverageResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasCoverageResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasCoverageResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result contains one [OrtoDatasCoverageResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasCoverageResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasCoverageResult') per subdivision holding at least one of the county's buildings, plus one carrying a null [AdministrativeAreal2DId](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasCoverageResult.AdministrativeAreal2DId 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasCoverageResult\.AdministrativeAreal2DId') for the buildings inside no subdivision polygon when there are any; or null when a converter is missing, the subdivisions or either side could not be read, or the county holds no orthophoto row at all\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionLinksAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken)'></a>

## Query\.SubdivisionLinksAsync\(this OrtoDatasPostgreSQLConverter, Building2DPostgreSQLConverter, int, int, int, CancellationToken\) Method

Asynchronously compares, for one county, the subdivision each building is filed under against the one its orthophoto row carries\.

The two tables are in different databases - `building_2d` in the main store, `orto_datas` in the storage one - so this cannot be a join and is not one. Each side is read once, cheaply, and matched in memory: the orthophoto side through [GetSubdivisionIdsByCountyIdAsync\(int, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter.GetSubdivisionIdsByCountyIdAsync(int,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.GetSubdivisionIdsByCountyIdAsync\(int, int, System\.Threading\.CancellationToken\)'), which projects two columns and never the imagery, and the building side through [GetBuilding2DReferencesByCountyIdAsync\(int, Nullable&lt;int&gt;, IEnumerable&lt;string&gt;, int, CancellationToken\)](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter.GetBuilding2DReferencesByCountyIdAsync(int,System.Nullable_int_,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter\.GetBuilding2DReferencesByCountyIdAsync\(int, System\.Nullable\<int\>, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Threading\.CancellationToken\)'), which already returns nothing heavier.

That separation is the whole reason the value has to be pushed across by a refresh in the first place, and the reason nothing keeps the two in step on its own.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.Classes.OrtoDatasSubdivisionResult?> SubdivisionLinksAsync(this DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter? ortoDatasPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, int countyId, int sampleCount=20, int commandTimeout=600, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionLinksAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).ortoDatasPostgreSQLConverter'></a>

`ortoDatasPostgreSQLConverter` [OrtoDatasPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter')

The converter reading the orthophoto store\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionLinksAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [Building2DPostgreSQLConverter](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The converter reading the building store\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionLinksAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the county to compare\. One polygon part, not a code\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionLinksAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).sampleCount'></a>

`sampleCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many references to name per disagreeing category, so a result stays a fixed size on a county with a hundred thousand buildings\. Zero names none\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionLinksAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of each command\. A value of 0 disables the timeout\.

<a name='DiGi.GIS.PostgreSQL.Query.SubdivisionLinksAsync(thisDiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,int,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe while waiting for the task to complete\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[OrtoDatasSubdivisionResult](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.OrtoDatasSubdivisionResult 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasSubdivisionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result carries the comparison, or null when either converter is missing or either side could not be read\.

<a name='DiGi.GIS.PostgreSQL.Query.SubjectCount(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,int)'></a>

## Query\.SubjectCount\(IEnumerable\<Building2D\>, IEnumerable\<Building2D\>, int\) Method

Counts how many of the given buildings a spatial read of their own surroundings brought back\.

The surroundings of a set of buildings are read over the area those buildings cover, so every one of them is inside it and a correct read returns all of them. What comes back short says which of two different things went wrong, and they are not answered by the same fix: none of them back means the read is not reaching the partition they are filed under - a county whose territory is disconnected is one row per polygon part, and pruning to the wrong part answers an empty set rather than an error. Some of them back is per building instead: `min_x` to `max_y` are nullable and the overlap test is made on them, so a building whose stored box is missing drops out of its own neighbourhood.

Matched on county and reference together, because a reference is unique only within a county.

See https://github.com/DiGi-Organization/DiGi.GIS.PostgreSQL/issues/64.

```csharp
public static int SubjectCount(System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.Building2D>? building2Ds, System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.Building2D>? building2Ds_Neighbour, int countyId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.SubjectCount(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,int).building2Ds'></a>

`building2Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2D 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The buildings the surroundings were read for\. May be [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.PostgreSQL.Query.SubjectCount(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,int).building2Ds_Neighbour'></a>

`building2Ds_Neighbour` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[Building2D](DiGi.GIS.PostgreSQL.Classes.md#DiGi.GIS.PostgreSQL.Classes.Building2D 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The surroundings that came back\. May be [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.PostgreSQL.Query.SubjectCount(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,int).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The county part the buildings are filed under\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The number of [building2Ds](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.SubjectCount(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,int).building2Ds 'DiGi\.GIS\.PostgreSQL\.Query\.SubjectCount\(System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.Building2D\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.Building2D\>, int\)\.building2Ds') present in [building2Ds\_Neighbour](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.SubjectCount(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.Building2D_,int).building2Ds_Neighbour 'DiGi\.GIS\.PostgreSQL\.Query\.SubjectCount\(System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.Building2D\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.Building2D\>, int\)\.building2Ds\_Neighbour')\.

<a name='DiGi.GIS.PostgreSQL.Query.TryMicrosoftQuadkeys(System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.Dictionary_string,string_,string)'></a>

## Query\.TryMicrosoftQuadkeys\(IEnumerable\<string\>, string, Dictionary\<string,string\>, string\) Method

Resolves the quadkey of every Microsoft source file of one run, so a county scope covered by several published chunks imports in a single run \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#132\)\.

Each path's own `quadkey=<digits>` directory segment comes first ([DiGi\.GIS\.IO\.Query\.Quadkey\(System\.String\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.io.query.quadkey#digi-gis-io-query-quadkey(system-string) 'DiGi\.GIS\.IO\.Query\.Quadkey\(System\.String\)')), and [quadkey](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.TryMicrosoftQuadkeys(System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.Dictionary_string,string_,string).quadkey 'DiGi\.GIS\.PostgreSQL\.Query\.TryMicrosoftQuadkeys\(System\.Collections\.Generic\.IEnumerable\<string\>, string, System\.Collections\.Generic\.Dictionary\<string,string\>, string\)\.quadkey') stands in only for a path that has none. The reader synthesizes source identifiers as `quadkey:index` with the index restarting in every file, so the resolution is refused - before the run truncates anything - when a path resolves to no quadkey, when a path's segment disagrees with an explicit [quadkey](DiGi.GIS.PostgreSQL.md#DiGi.GIS.PostgreSQL.Query.TryMicrosoftQuadkeys(System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.Dictionary_string,string_,string).quadkey 'DiGi\.GIS\.PostgreSQL\.Query\.TryMicrosoftQuadkeys\(System\.Collections\.Generic\.IEnumerable\<string\>, string, System\.Collections\.Generic\.Dictionary\<string,string\>, string\)\.quadkey'), or when two files resolve to the same quadkey and their identifiers would collide.

Both the core task and the tray's options check ask this one rule, so the dialog refuses what the run would refuse.

```csharp
public static bool TryMicrosoftQuadkeys(System.Collections.Generic.IEnumerable<string>? paths, string? quadkey, out System.Collections.Generic.Dictionary<string,string>? quadkeys, out string? message);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.TryMicrosoftQuadkeys(System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.Dictionary_string,string_,string).paths'></a>

`paths` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The run's source paths, or null\.

<a name='DiGi.GIS.PostgreSQL.Query.TryMicrosoftQuadkeys(System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.Dictionary_string,string_,string).quadkey'></a>

`quadkey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The quadkey typed for the run, used only for a path without a segment, or null\.

<a name='DiGi.GIS.PostgreSQL.Query.TryMicrosoftQuadkeys(System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.Dictionary_string,string_,string).quadkeys'></a>

`quadkeys` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

The quadkey of every path, keyed by the path, or null when the resolution was refused\.

<a name='DiGi.GIS.PostgreSQL.Query.TryMicrosoftQuadkeys(System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.Dictionary_string,string_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the resolution was refused, or null when it succeeded\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when every path resolved to its own quadkey\.

<a name='DiGi.GIS.PostgreSQL.Query.TryParse(thisstring,string,System.Nullable_int_,DiGi.Core.Classes.GuidReference)'></a>

## Query\.TryParse\(this string, string, Nullable\<int\>, GuidReference\) Method

Attempts to parse a reference string into its constituent building model reference, optional county identifier, and optional building element GUID reference\.

The method delegates to [DiGi\.Core\.Query\.TryParse\(System\.String,DiGi\.Core\.Interfaces\.IReference@\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.query.tryparse#digi-core-query-tryparse(system-string-digi-core-interfaces-ireference@) 'DiGi\.Core\.Query\.TryParse\(System\.String,DiGi\.Core\.Interfaces\.IReference@\)') to deserialize the string. A plain non-parsable string is treated as a bare building model reference. For [DiGi\.Core\.Classes\.ComplexReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.complexreference 'DiGi\.Core\.Classes\.ComplexReference') values, the individual segments are extracted by matching [DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference') discriminators for [DiGi\.Analytical\.Building\.Classes\.BuildingModel](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.classes.buildingmodel 'DiGi\.Analytical\.Building\.Classes\.BuildingModel'), [DiGi\.GIS\.Classes\.AdministrativeDivision](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.administrativedivision 'DiGi\.GIS\.Classes\.AdministrativeDivision'), and [DiGi\.Analytical\.Building\.Interfaces\.IBuildingGuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.analytical.building.interfaces.ibuildingguidobject 'DiGi\.Analytical\.Building\.Interfaces\.IBuildingGuidObject')-assignable types.

```csharp
public static bool TryParse(this string? reference, out string buildingModelReference, out System.Nullable<int> countyId, out DiGi.Core.Classes.GuidReference? buildingObjectGuidReference);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.Query.TryParse(thisstring,string,System.Nullable_int_,DiGi.Core.Classes.GuidReference).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference string to parse\.

<a name='DiGi.GIS.PostgreSQL.Query.TryParse(thisstring,string,System.Nullable_int_,DiGi.Core.Classes.GuidReference).buildingModelReference'></a>

`buildingModelReference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

When this method returns, contains the extracted building model reference string\. Set to [System\.String\.Empty](https://learn.microsoft.com/en-us/dotnet/api/system.string.empty 'System\.String\.Empty') if parsing fails\.

<a name='DiGi.GIS.PostgreSQL.Query.TryParse(thisstring,string,System.Nullable_int_,DiGi.Core.Classes.GuidReference).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When this method returns, contains the county identifier if one was found in the reference chain; otherwise, [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

<a name='DiGi.GIS.PostgreSQL.Query.TryParse(thisstring,string,System.Nullable_int_,DiGi.Core.Classes.GuidReference).buildingObjectGuidReference'></a>

`buildingObjectGuidReference` [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')

When this method returns, contains the [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') for a building element if one was found in the reference chain; otherwise, [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the reference was successfully parsed or treated as a bare building model reference; [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the input is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'), empty, or the parsed structure cannot be resolved\.