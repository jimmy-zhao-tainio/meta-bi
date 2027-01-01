# Work with the scripts

[By](README.md) · [Lessons](Tutorial.md) · [Reference](Language.md) · [DAX and MDX](Translation.md)

Each lesson comes with a complete `.mas` file. You can read it in a
text editor or check it with the MetaAnalytics command line. The
commands below save and reopen the model. Running a report against
data is a separate step.

## Choose a file

Each file in `MetaAnalytics/Internal/Lessons` begins with `model` and
includes the table definitions, calculations and reports it needs.
Start with just one file.

| Script | What it contains | Input tables |
|---|---|---|
| [Tickets.mas](Lessons/Tickets.mas) | Two reports of ticket sales | [Movie, Night and Screening](README.md#the-data) |
| [Trailers.mas](Lessons/Trailers.mas) | Nine reports that distinguish the feature from the trailer | [Movie and Screening](Tables.md#the-data) |
| [Festival.mas](Lessons/Festival.mas) | The seven reports from lessons 1–3, in order | [Movie, Night and Screening](README.md#the-data) |
| [Programme.mas](Lessons/Programme.mas) | The five worked examples | [Movie, Night and Screening](Examples.md) |
| [Cycling.mas](Lessons/Cycling.mas) | The bicycle exercise and its solution | [Day and Logbook](Practice.md) |

## Assemble a script

To follow the numbered lessons, start with a copy of `Tickets.mas`.
[Lesson 1](Tutorial.md#choose-the-inputs) changes the second report.
Lessons 2 and 3 build on those changes. The finished file should
match `Festival.mas`. Both are complete scripts, so keep them in
separate files.

## Save and reopen an analysis

Run this example in PowerShell from the repository root. You need the
.NET 8 SDK and access to the Meta foundation packages referenced by the
[CLI project](../Cli/MetaAnalytics.Cli.csproj). The commands use fresh
paths under `artifacts`.

```powershell
$ErrorActionPreference = 'Stop'
dotnet build MetaAnalytics/Cli -c Debug
if ($LASTEXITCODE) { throw 'Build failed' }

$cli = "MetaAnalytics/Cli/bin/Debug/net8.0/meta-analytics.dll"
$source = "MetaAnalytics/Internal/Lessons/Festival.mas"
New-Item -ItemType Directory -Force artifacts | Out-Null
$work = "artifacts/festival-" + [guid]::NewGuid().ToString("N")

dotnet $cli from script-file --path $source --output-xml $work
if ($LASTEXITCODE) { throw 'Import failed' }
dotnet $cli to script-path --workspace $work --out "$work-export.mas"
if ($LASTEXITCODE) { throw 'Export failed' }
Get-Content "$work-export.mas"
```

The export begins with `model Festival` and has seven `show` statements.
The last is `show sold, sameRooms by Screening.NightID`. The order of
the table declarations and their formatting can change. To check a
different script, change `$source` and use a fresh `$work` path.

## Check the exported script

The first import checked the script you supplied. To check whether the
export itself can be read, use a fresh workspace for a second import.
Continue in the same PowerShell session.

```powershell
dotnet $cli from script-file --path "$work-export.mas" --output-xml "$work-again"
if ($LASTEXITCODE) { throw 'Re-import failed' }
dotnet $cli to script-path --workspace "$work-again" --out "$work-again.mas"
if ($LASTEXITCODE) { throw 'Second export failed' }
$first = Get-Content "$work-export.mas" -Raw -Encoding utf8
$second = Get-Content "$work-again.mas" -Raw -Encoding utf8
if ($first -cne $second) { throw 'The two exports differ' }
```

This checks whether the exported text is stable. Also compare the
first export with the original report. Check the names, the number
of fields after `show` and which expression each pair of brackets
encloses. A change during the first export could survive the second
unchanged.

## Diagnose an unexpected result

| Symptom | Check |
|---|---|
| Package restore fails | Check access to the package versions in [Directory.Build.props](../../Directory.Build.props) before investigating the script. |
| A declaration is duplicated | Check whether you pasted a second copy of the table or measure into an existing model. |
| A name is ambiguous | Look for a measure, table, calendar, population or order with the same spelling. The analysis looks these up together. |
| A report needs a declared input order | Check whether the expression asks for a position or an exact cutoff. For a shared rank, see [`place`](Language.md#order-and-time). |
| `SelectedKeys` requires one axis | Use one row role for a single list of keys. To select keys separately for rows and columns, see [`RoleSelections`](Language.md#reports). For a range on a column axis, see [`where`](Totals.md#put-nights-in-columns). |
| An export path already exists | Choose a fresh file. The exporter creates a new file each time. |
| The output contains code when you expected a table | Import and export store and retrieve definitions. To evaluate the reports, use a corresponding model and data on the target engine. |

[By, DAX and MDX](Translation.md) follows the first report into both query
languages. [Deployment tests](../DeploymentTests/README.md) document
the separate environment used for engine verification.
