# Open the examples locally

[By](README.md) · [Tutorial](Tutorial.md) · [Reference](Language.md) · **Files**

For the first lesson, open [Festival.mas](Lessons/Festival.mas) in a text
editor. Each `show` starts a new report. The file keeps the earlier
reports so you can compare them as you read.

## Choose a file

| File | Contents |
|---|---|
| `Screening.csv` | The four input rows shown below. |
| [Cinema.mas](Lessons/Cinema.mas) | The model shared by the two festival scripts. |
| [Festival.mas](Lessons/Festival.mas) | Seven reports from the tutorial. |
| [Programme.mas](Lessons/Programme.mas) | Five reports from the worked examples. |
| [Cycling.mas](Lessons/Cycling.mas) | The cycling model and solution together. |

## Read the model

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

```mas
module Festival

domain Movie(key MovieID: Int32)
domain Night(key NightID: Int32)
role movie: Movie
role night: Night

source Screening(
    key id: Int32,
    MovieID: Movie, Movie: String,
    NightID: Night, Night: String,
    Tickets: Int64, Capacity: Int64
) by movie = MovieID, night = NightID

sold = sum(Screening.Tickets)
seats = sum(Screening.Capacity)
```

The `by` line in `Cinema.mas` links the roles to the columns that identify
the movie and the night. The last two lines define the measures. The
analysis declares which of those roles and measures it uses.

## Save and reopen an analysis

Use PowerShell at the repository root with the .NET 8 SDK. The following
commands combine the model with the tutorial, save a workspace and print
the script exported from that workspace. Each run uses a fresh path.

```powershell
$ErrorActionPreference = 'Stop'
dotnet build MetaAnalytics/Cli
if ($LASTEXITCODE) { throw 'Build failed' }

$cli = "MetaAnalytics/Cli/bin/Debug/net8.0/meta-analytics.dll"
$lessons = "MetaAnalytics/Internal/Lessons"
New-Item -ItemType Directory -Force artifacts | Out-Null
$work = "artifacts/festival-" + [guid]::NewGuid().ToString("N")

$module = Get-Content "$lessons/Cinema.mas" -Raw
$analysis = Get-Content "$lessons/Festival.mas" -Raw
Set-Content "$work.mas" -Value ($module + "`n" + $analysis) -Encoding utf8

dotnet $cli from script-file --path "$work.mas" --output-xml $work
if ($LASTEXITCODE) { throw 'Import failed' }
dotnet $cli to script-path --workspace $work --out "$work-export.mas"
if ($LASTEXITCODE) { throw 'Export failed' }
Get-Content "$work-export.mas"
```

Look for `analysis Festival` in the output. The exported script may lay
out the lines differently. You should still find the seven `show`
statements, ending with `show sold, sameRooms by night`.

To try the worked examples, replace `Festival.mas` with `Programme.mas`
in the line that reads `$analysis`. Both files describe the same festival.
Use one at a time.

## Where the numbers come from

The CLI commands above read and write **definitions**. They do not load
the CSV or run a report. You can check the tutorial's arithmetic directly
against the four rows. For example, in the same PowerShell session, add
the tickets for each night.

```powershell
Import-Csv "$lessons/Screening.csv" |
    Group-Object NightID |
    ForEach-Object {
        $tickets = ($_.Group | Measure-Object Tickets -Sum).Sum
        "$($_.Group[0].Night) sold $tickets tickets"
    }
```

```text
Monday sold 84 tickets
Tuesday sold 48 tickets
```

Evaluating a generated query requires a model on the corresponding engine.
[By, DAX and MDX](Translation.md) shows what the first query looks like
for each target.
