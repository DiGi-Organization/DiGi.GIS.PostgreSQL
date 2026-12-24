# Scripts of DiGi.GIS.PostgreSQL — Index

Scripts that concern only the GIS database. The scripts that serve every repository, and the conventions for both, are in
`DiGi.Maintenance/Scripts` (paths are relative to the workspace root; `Maintenance - Scripts.md` in
`DiGi.Maintenance/documentation/AI Guidelines`). Run them from this folder unless a section says otherwise.

| Script | Run when |
|--------|----------|
| [ExplainAddressPointSearch.ps1](ExplainAddressPointSearch.ps1) | The address search is slow, or its statement, index or similarity threshold changed: measures it **on the database server** (written for DiGi.GIS.PostgreSQL#104 and #112). |
| [ExplainOrtoDatasRetire.ps1](ExplainOrtoDatasRetire.ps1) | The OrtoDatas queue keeps exhausted entries, or its retirement statement times out: diagnoses it **on the database server** (written for DiGi.GIS.PostgreSQL#145). |
| [CheckHashColumns.ps1](CheckHashColumns.ps1) | After a rollout: do `content_hash` and `input_hash` exist, **on the database server**? `-Add` adds a missing one (written for DiGi.GIS.PostgreSQL#188). |

Keys and machine settings stay in `DiGi.Maintenance/user files`: never put one here or in this file, both are public.

The two `Explain` scripts write nothing that stays: what they run is read-only or rolled back. `CheckHashColumns.ps1` writes only with `-Add`. A plan of a development database says nothing about
production (`Coding - PostgreSQL.md` §6).

## Explain the address search
Runs `EXPLAIN (ANALYZE, BUFFERS)` on the address search statement of `address_point` against the Main database the GIS Web API reads
(`GIS_PostgreSQL_Main.conf`), once per variant of the similarity threshold and `work_mem`. PASS means that the plan uses
`idx_address_point_search_text` and no sequential scan. Output: `AddressPoint_Search_Explain.txt` in the output directory. The password is
passed to psql through the process environment only.
```powershell
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\ExplainAddressPointSearch.ps1" -Root "<software directory>" -OutputDirectory "<folder>"
```

## Explain the OrtoDatas retire statement
Diagnoses the poison-row retirement of the OrtoDatas download queue against the production queue table
(DiGi.GIS.PostgreSQL#145). Runs on the database server, against the Storage database the GIS Web API reads
(`GIS_PostgreSQL_Storage.conf`): lists the queue entries of a county part with their `attempts`, checks that
the column is NOT NULL and which indexes the table carries, prints the plan of the retirement as it shipped
before the fix (unsargable `COALESCE`) and of the fixed statement (`attempts >= 5`), and measures the fixed
statement inside transactions that are rolled back. Everything is read-only or rolled back - `EXPLAIN` without
`ANALYZE` never executes the DELETE - and the password is passed to psql through the process environment only.
Output: `OrtoDatas_Retire_Explain.txt` in the output directory, describing that server's database only, never a
development one (`Coding - PostgreSQL.md` section 6). Exits 0 when the run completed, 1 when psql failed, 2 on
an invalid invocation.
```powershell
# Find GIS_PostgreSQL_Storage.conf under a software directory
PowerShell -ExecutionPolicy Bypass -File ".\ExplainOrtoDatasRetire.ps1" -Root "<software directory>" -OutputDirectory "<folder>"

# Explicit conf and county part (default 17371 - the part of DiGi.GIS.PostgreSQL#145)
PowerShell -ExecutionPolicy Bypass -File ".\ExplainOrtoDatasRetire.ps1" -ConfPath "<path>\GIS_PostgreSQL_Storage.conf" -CountyId 17371
```

## Check the hash columns
Checks that `building_model_component` has `content_hash` and `building_solar_radiation` has `input_hash`
(DiGi.GIS.PostgreSQL#186) in the Storage database the GIS Web API reads, and counts the stored results with and without a hash.
Read-only without `-Add`. The programs add a missing column with their first write, whenever that comes, and `ALTER TABLE` makes
everybody else wait for the table; `-Add` does it at a time you choose and gives up after `-LockTimeout` seconds (default 5).
Update every program that writes the tables first. Exits 0 when both columns exist, 1 when one is missing or psql failed, 2 on an
invalid invocation.
```powershell
# Check only
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\CheckHashColumns.ps1" -ConfPath "<path>\GIS_PostgreSQL_Storage.conf"

# Add what is missing, at a quiet time
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\CheckHashColumns.ps1" -ConfPath "<path>\GIS_PostgreSQL_Storage.conf" -Add
```
