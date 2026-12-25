#### [DiGi\.GIS\.PostgreSQL\.Solar](DiGi.GIS.PostgreSQL.Solar.Overview.md 'DiGi\.GIS\.PostgreSQL\.Solar\.Overview')

## DiGi\.GIS\.PostgreSQL\.Solar\.Constants Namespace
### Classes

<a name='DiGi.GIS.PostgreSQL.Solar.Constants.Count'></a>

## Count Class

Holds the counts the solar radiation solve is bounded by\.

```csharp
public static class Count
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Count
### Fields

<a name='DiGi.GIS.PostgreSQL.Solar.Constants.Count.FailureSampleCountMax'></a>

## Count\.FailureSampleCountMax Field

The largest number of failure descriptions kept by a solve; the counts are never capped\.

```csharp
public const int FailureSampleCountMax = 50;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.Solar.Constants.Distance'></a>

## Distance Class

Holds the distances the solar radiation solve is bounded by\.

```csharp
public static class Distance
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Distance
### Fields

<a name='DiGi.GIS.PostgreSQL.Solar.Constants.Distance.NeighbourReadMargin'></a>

## Distance\.NeighbourReadMargin Field

How much wider than the receivers need the candidate neighbours of a batch or a tile are read, in m\.

The database finds candidates by the footprint of a building, the choice among them looks at its model, and a model may reach beyond its footprint. Without the margin such a neighbour would be a candidate in one batch and not in another, and the input hash of an unchanged building would differ with the batch it was in.

```csharp
public const double NeighbourReadMargin = 25;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.PostgreSQL.Solar.Constants.Distance.StateTileSize'></a>

## Distance\.StateTileSize Field

The size of the squares stored results are compared by, in m\. Larger than the tile of a run, as fewer neighbours are then read twice\.

```csharp
public const double StateTileSize = 500;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')