# Work with the scripts

[By](README.md) · [Lessons](Tutorial.md) · [Reference](Language.md) · [DAX and MDX](Translation.md)

For the lessons you need only a text editor. To check a script with
the MetaAnalytics command line, import it into a workspace and export
it again. This checks definitions. It leaves the CSV unread and produces
no report rows.

## Choose a file

The supplied files live in `MetaAnalytics/Internal/Lessons`.
`First.mas` is the working copy you create in the introduction.

| File | How to use it |
|---|---|
| [Cinema.mas](Lessons/Cinema.mas) | Model definition for both cinema analyses. Start a new working copy with this text. |
| [Festival.mas](Lessons/Festival.mas) | Completed analysis for lessons 1–3. The seven `show` statements are in lesson order. |
| [Programme.mas](Lessons/Programme.mas) | Alternative analysis for the same model. Contains the five worked examples. |
| [Trailers.mas](Lessons/Trailers.mas) | Complete [feature and trailer example](Tables.md#the-data). Its two tables and nine reports belong in a file of their own. |
| [Cycling.mas](Lessons/Cycling.mas) | Complete practice solution. Includes its own model. |

**Screening** for `Cinema.mas`

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

## Assemble a script

For a fresh copy of the lessons, paste the analysis from
[lesson 1](Tutorial.md#choose-the-inputs) below the model in a copy
of `Cinema.mas`. Append the new blocks as you go. The analysis starts
with `analysis Festival` exactly once.

For the finished version, combine `Cinema.mas` with **one** of
`Festival.mas` or `Programme.mas`. The file names can differ. The
names in the headers, `module Festival` and `analysis Festival`, must
match. Both analyses already declare their inputs and roles.

## Save and reopen an analysis

Run this example in PowerShell from the repository root. You need the
.NET 8 SDK and access to the Meta foundation packages referenced by the
[CLI project](../Cli/MetaAnalytics.Cli.csproj). The commands create fresh paths
under `artifacts` and use the finished seven-report analysis.

```powershell
$ErrorActionPreference = 'Stop'
dotnet build MetaAnalytics/Cli -c Debug
if ($LASTEXITCODE) { throw 'Build failed' }

$cli = "MetaAnalytics/Cli/bin/Debug/net8.0/meta-analytics.dll"
$lessons = "MetaAnalytics/Internal/Lessons"
New-Item -ItemType Directory -Force artifacts | Out-Null
$work = "artifacts/festival-" + [guid]::NewGuid().ToString("N")

$model = Get-Content "$lessons/Cinema.mas" -Raw -Encoding utf8
$analysis = Get-Content "$lessons/Festival.mas" -Raw -Encoding utf8
Set-Content "$work.mas" -Value ($model + "`n" + $analysis) -Encoding utf8

dotnet $cli from script-file --path "$work.mas" --output-xml $work
if ($LASTEXITCODE) { throw 'Import failed' }
dotnet $cli to script-path --workspace $work --out "$work-export.mas"
if ($LASTEXITCODE) { throw 'Export failed' }
Get-Content "$work-export.mas"
```

The output should include `analysis Festival` and seven `show`
statements ending with `show sold, sameRooms by night`. Formatting may
change during export. To check your own copy, supply its complete
contents in `$work.mas` in place of the two-file assembly step.

For the [two-table lesson](Tables.md), replace the three lines that
read `$model` and `$analysis` and write `$work.mas` with this one line.
Use a fresh `$work` path for each run.

```powershell
Copy-Item -LiteralPath "$lessons/Trailers.mas" -Destination "$work.mas"
```

The export starts with `model Festival` and contains nine `show`
statements. The last one groups ticket sales by trailer.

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
| The analysis name fails to match | Compare both header names, including case. The file name has no effect. |
| A declaration is duplicated | Check whether a complete example was appended to an analysis that already contained its inputs or roles. |
| A name is ambiguous | Look for a measure, table, calendar, population or order with the same spelling. The analysis looks these up together. |
| A report needs a declared input order | Check whether the expression asks for a position or an exact cutoff. For a shared rank, see [`place`](Language.md#order-and-time). |
| `SelectedKeys` requires one axis | Use one row role for a single list of keys. To select keys separately for rows and columns, see [`RoleSelections`](Language.md#reports). For a range on a column axis, see [`where`](Totals.md#put-nights-in-columns). |
| An export path already exists | Choose a fresh file. The exporter creates a new file each time. |
| The output contains code when you expected a table | Import and export store and retrieve definitions. To evaluate the reports, use a corresponding model and data on the target engine. |

[By, DAX and MDX](Translation.md) follows the first report into both query
languages. [Deployment tests](../DeploymentTests/README.md) document
the separate environment used for engine verification.
