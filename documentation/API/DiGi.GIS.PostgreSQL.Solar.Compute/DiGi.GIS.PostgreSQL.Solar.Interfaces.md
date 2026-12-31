#### [DiGi\.GIS\.PostgreSQL\.Solar\.Compute](DiGi.GIS.PostgreSQL.Solar.Compute.Overview.md 'DiGi\.GIS\.PostgreSQL\.Solar\.Compute\.Overview')

## DiGi\.GIS\.PostgreSQL\.Solar\.Interfaces Namespace
### Interfaces

<a name='DiGi.GIS.PostgreSQL.Solar.Interfaces.IGISPostgreSQLSolarSerializableObject'></a>

## IGISPostgreSQLSolarSerializableObject Interface

Marks the serializable objects of the solar radiation solve: what `IGISPostgreSQLSerializableObject` marks in the database library, which this project does not reference \(DiGi\.GIS\.PostgreSQL\#192\)\.

```csharp
public interface IGISPostgreSQLSolarSerializableObject : DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject
```

Derived  
↳ [BuildingSolarRadiationTile](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTile 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTile')  
↳ [BuildingSolarRadiationTileBuilding](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileBuilding 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileBuilding')  
↳ [BuildingSolarRadiationTileResult](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult')  
↳ [BuildingSolarRadiationWeather](DiGi.GIS.PostgreSQL.Solar.Classes.md#DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationWeather 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationWeather')

Implements [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')