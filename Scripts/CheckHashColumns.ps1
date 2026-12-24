<#
.SYNOPSIS
    Do the hash columns of DiGi.GIS.PostgreSQL#186 exist? Checks building_model_component.content_hash and
    building_solar_radiation.input_hash, and adds a missing one with -Add (DiGi.GIS.PostgreSQL#188).

.DESCRIPTION
    Run on the DATABASE SERVER, against the Storage database the GIS Web API uses. Without -Add it is read-only.

    The programs add a missing column with their first write, whenever that comes. ALTER TABLE then waits for every
    reader and writer of the table, and whoever comes after it waits too. With -Add this happens at a time you choose:
    the statement gives up after -LockTimeout seconds, changes nothing then, and can be repeated. The column is
    nullable and has no default, so no row is rewritten. No hash is computed: existing rows keep NULL = unknown.

    For building_solar_radiation it also counts the results with and without a hash and shows the newest write of each.
    A result without one is not an error: the viewer and the tray's solve through the Web API store none.

    The connection comes from GIS_PostgreSQL_Storage.conf (HOST, PORT, USERNAME, PASSWORD, DATABASE). The password is
    passed to psql through the process environment only and is never printed.

    Exit codes: 0 both columns exist, 1 a column or a table is missing or psql failed, 2 invalid invocation.

.PARAMETER Root
    Software directory searched for GIS_PostgreSQL_Storage.conf (ignored when -ConfPath is given).

.PARAMETER ConfPath
    Explicit path to the GIS_PostgreSQL_Storage.conf the Web API reads, when -Root finds more than one.

.PARAMETER Add
    Adds the missing columns. Use it at a quiet time, with every program that writes the tables already updated.

.PARAMETER LockTimeout
    Seconds -Add waits for the lock of one table (default 5). Readers and writers wait as long.

.PARAMETER PsqlPath
    Path to psql.exe when it is neither on PATH nor under C:\Program Files\PostgreSQL\<version>\bin.

.EXAMPLE
    .\CheckHashColumns.ps1 -Root "<software directory>"

.EXAMPLE
    .\CheckHashColumns.ps1 -ConfPath "<path>\GIS_PostgreSQL_Storage.conf" -Add
#>
param(
    [string]$Root,
    [string]$ConfPath,
    [switch]$Add,
    [ValidateRange(1, 60)][int]$LockTimeout = 5,
    [string]$PsqlPath
)

$ErrorActionPreference = 'Stop'

$columns = @(
    @{ Table = 'building_model_component'; Column = 'content_hash' },
    @{ Table = 'building_solar_radiation'; Column = 'input_hash' }
)

if (-not $ConfPath) {
    if (-not $Root) { Write-Host 'Give -Root or -ConfPath.' -ForegroundColor Red; exit 2 }
    $confs = @(Get-ChildItem -LiteralPath $Root -Recurse -File -Filter 'GIS_PostgreSQL_Storage.conf' -ErrorAction SilentlyContinue)
    if ($confs.Count -eq 0) { Write-Host "No GIS_PostgreSQL_Storage.conf found under $Root" -ForegroundColor Red; exit 2 }
    if ($confs.Count -gt 1) {
        $confs | ForEach-Object { Write-Host "  $($_.FullName)" }
        Write-Host 'More than one GIS_PostgreSQL_Storage.conf found; pass the one the Web API reads with -ConfPath.' -ForegroundColor Red
        exit 2
    }
    $ConfPath = $confs[0].FullName
}
if (-not (Test-Path -LiteralPath $ConfPath)) { Write-Host "$ConfPath does not exist" -ForegroundColor Red; exit 2 }

$settings = @{}
foreach ($line in Get-Content -LiteralPath $ConfPath -Encoding UTF8) {
    $trimmed = $line.Trim()
    if (-not $trimmed -or $trimmed.StartsWith('#')) { continue }
    $separator = $trimmed.IndexOf('=')
    if ($separator -lt 1) { continue }
    $settings[$trimmed.Substring(0, $separator).Trim().ToUpperInvariant()] = $trimmed.Substring($separator + 1).Trim().Trim('"')
}
foreach ($key in 'HOST', 'PORT', 'USERNAME', 'PASSWORD', 'DATABASE') {
    if (-not $settings.ContainsKey($key)) { Write-Host "$ConfPath has no $key" -ForegroundColor Red; exit 2 }
}

if (-not $PsqlPath) {
    $command = Get-Command psql -ErrorAction SilentlyContinue
    if ($command) { $PsqlPath = $command.Source }
    else {
        $PsqlPath = Get-ChildItem 'C:\Program Files\PostgreSQL\*\bin\psql.exe' -ErrorAction SilentlyContinue | Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
    }
}
if (-not $PsqlPath -or -not (Test-Path -LiteralPath $PsqlPath)) { Write-Host 'psql.exe not found; pass -PsqlPath.' -ForegroundColor Red; exit 2 }

# Runs one statement and returns its lines, unaligned and without headers. psql prints its own error.
function Invoke-Psql([string]$Sql) {
    $output = & $PsqlPath -h $settings['HOST'] -p $settings['PORT'] -U $settings['USERNAME'] -d $settings['DATABASE'] -v ON_ERROR_STOP=1 -X -q -w -A -t -F '|' -c $Sql
    $script:psqlExitCode = $LASTEXITCODE
    return $output
}

# 'no table', 'missing' or 'exists'.
function Get-ColumnState($Item) {
    $state = Invoke-Psql ("SELECT CASE WHEN to_regclass('{0}') IS NULL THEN 'no table' WHEN EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid = to_regclass('{0}') AND attname = '{1}' AND NOT attisdropped) THEN 'exists' ELSE 'missing' END;" -f $Item.Table, $Item.Column)
    if ($script:psqlExitCode -ne 0) { return 'failed' }
    return "$state".Trim()
}

Write-Host "Conf:     $ConfPath"
Write-Host "Database: $($settings['DATABASE'])"

$complete = $true
$env:PGPASSWORD = $settings['PASSWORD']
$env:PGCLIENTENCODING = 'UTF8'
$env:PGCONNECT_TIMEOUT = '15'
try {
    foreach ($item in $columns) {
        $name = "$($item.Table).$($item.Column)"
        $state = Get-ColumnState $item
        if ($state -eq 'failed') { Write-Host 'psql failed; nothing was changed.' -ForegroundColor Red; exit 1 }

        if ($state -eq 'missing' -and $Add) {
            $null = Invoke-Psql ("SET lock_timeout = '{0}s'; ALTER TABLE {1} ADD COLUMN IF NOT EXISTS {2} TEXT;" -f $LockTimeout, $item.Table, $item.Column)
            if ($script:psqlExitCode -ne 0) { Write-Host "$name was not added; if the lock was not free, repeat at a quieter time." -ForegroundColor Yellow }
            $state = Get-ColumnState $item
            if ($state -eq 'exists') { Write-Host "ADDED $name" -ForegroundColor Green; continue }
        }

        if ($state -eq 'exists') { Write-Host "PASS $name exists" -ForegroundColor Green }
        else { $complete = $false; Write-Host "FAIL $name - $state" -ForegroundColor Red }
    }

    if ((Get-ColumnState $columns[1]) -eq 'exists') {
        $lines = Invoke-Psql "SELECT CASE WHEN input_hash IS NULL THEN 'without a hash' ELSE 'with a hash' END, count(*), to_char(max(created_at) AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') FROM building_solar_radiation GROUP BY 1 ORDER BY 1;"
        foreach ($line in $lines) {
            $values = "$line".Split('|')
            Write-Host "INFO results $($values[0]): $($values[1]), newest $($values[2]) UTC" -ForegroundColor Cyan
        }
    }
}
finally {
    Remove-Item Env:PGPASSWORD, Env:PGCLIENTENCODING, Env:PGCONNECT_TIMEOUT -ErrorAction SilentlyContinue
}

if ($complete) { exit 0 }
if (-not $Add) { Write-Host 'Add the missing columns with -Add, at a quiet time.' }
exit 1
