#### [DiGi\.GIS\.PostgreSQL\.Solar](DiGi.GIS.PostgreSQL.Solar.Overview.md 'DiGi\.GIS\.PostgreSQL\.Solar\.Overview')

## DiGi\.GIS\.PostgreSQL\.Solar\.Enums Namespace
### Enums

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection'></a>

## BuildingSelection Enum

Represents which buildings of a county part a solar radiation run takes, per radius \(D128\)\.

```csharp
public enum BuildingSelection
```
### Fields

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection.Undefined'></a>

`Undefined` 0

No choice; a run is refused\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection.Missing'></a>

`Missing` 1

Only what has no stored result\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection.MissingOrChanged'></a>

`MissingOrChanged` 2

What has no stored result, and what was stored from another input: the building or its surroundings changed\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection.All'></a>

`All` 3

Everything, stored or not\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType'></a>

## BuildingSolarRadiationSolveOutcomeType Enum

Represents how a single building and radius solve of the batch solar radiation solve ended\.

```csharp
public enum BuildingSolarRadiationSolveOutcomeType
```
### Fields

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType.Undefined'></a>

`Undefined` 0

The solve did not run: the run was cancelled before it started\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType.Solved'></a>

`Solved` 1

The solve produced a result that can be stored\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType.NotSolvable'></a>

`NotSolvable` 2

The building could not be solved at this radius, for a reason given with the outcome\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType.OverCeiling'></a>

`OverCeiling` 3

The shading model holds more caster triangles than the ceiling allows\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationSolveOutcomeType.Failed'></a>

`Failed` 4

The solve threw, or produced nothing that can be stored\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState'></a>

## BuildingSolarRadiationState Enum

Represents how the stored solar radiation result of one building and radius compares with what it would be solved from today \(D128\)\.

The values rise with the need to solve again, so the state of a building over several radii is the largest of them.

```csharp
public enum BuildingSolarRadiationState
```
### Fields

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState.Undefined'></a>

`Undefined` 0

Not compared\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState.UpToDate'></a>

`UpToDate` 1

A stored result was solved from the same input\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState.UnknownAge'></a>

`UnknownAge` 2

A result is stored, but whether its input is still the same cannot be told: it carries no input hash, or the input of today is not fully known\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState.Changed'></a>

`Changed` 3

Every stored result that carries an input hash was solved from another input\.

<a name='DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState.Missing'></a>

`Missing` 4

No result is stored\.