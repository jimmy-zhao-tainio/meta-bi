# Assemble an offline reader from one or more verified DeploymentTests runs.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string[]]$Runs,
    [Parameter(Mandatory)][string]$OutDirectory,
    [ValidateSet('before','unrefreshed','after','recheck-after')][string]$Phase = 'after'
)
$ErrorActionPreference = 'Stop'
function ConvertTo-ByText([string]$value) { [Net.WebUtility]::HtmlEncode($value) }

# The verification tables supply the original questions in reading order.
# Concentration and later cases are listed separately below.
$contents = [ordered]@{}
function Add-ByEntry([string]$name, [string]$question, [string]$section) {
    $contents.Add($name, @{ Question = $question; Section = $section })
}
foreach ($line in [IO.File]::ReadAllLines((Join-Path $PSScriptRoot 'Verification/Examples.md'))) {
    if ($line -match '^## (.+)$') { $section = $Matches[1] }
    if ($line -match '^\| \d\d \[(\w+)\]\([^)]+\) \| (.+?) \| \[') {
        Add-ByEntry $Matches[1] $Matches[2] $section
    }
}
Add-ByEntry Concentration 'How does the typical market change when leaders, ties and markets all change?' 'Put it together'
$section = 'Further compositions'
Add-ByEntry Adjusted 'Which part of an adjusted amount follows the address when a relationship changes?' $section
Add-ByEntry Incidents 'Did both problems happen on one order, or did one buyer experience both?' $section
Add-ByEntry Standing 'What is the average gap to the rider ahead among the neighbours of this rider?' $section
Add-ByEntry Outlook 'What changes when the centre and spread of a probability model come from the observations?' $section
Add-ByEntry Balances 'What is the closing balance when no account reported this month?' $section
Add-ByEntry Terms 'How much is a stream of fixed payments worth today?' $section
$section = 'Reading and matching values'
Add-ByEntry Codes 'Did the conversion fail, or did it receive no value?' $section
Add-ByEntry Numbers 'Which flags survive a shift, and how can we display them?' $section
Add-ByEntry Quantiles 'Which outcome corresponds to a given draw?' $section
Add-ByEntry Routing 'What happens when a name matches no desk, one desk or several?' $section
Add-ByEntry Crosswalk 'How does the same unit move between two hierarchies?' $section
$section = 'Reading a report and its definitions'
Add-ByEntry Trace 'Which reading precedes this one on screen?' $section
Add-ByEntry Scorecard 'Which totals follow a change to their inputs?' $section
Add-ByEntry CatalogueFacts 'What changed when the rows and number of readers stayed the same?' $section
Add-ByEntry Transit 'Can the forecast change while all four journeys stay the same?' 'Calling an external model'

$pages = @{}
foreach ($run in $Runs) {
    $root = Get-Item -LiteralPath $run
    $single = Test-Path -LiteralPath (Join-Path $root.FullName 'Concentration.mas')
    $file = if ($single) { "$Phase-report.tsv" } else { "$Phase.tsv" }
    $results = Get-Item -LiteralPath (Join-Path $root.FullName $file)
    $folders = if ($single) { $root } else { Get-ChildItem -LiteralPath $root.FullName -Directory }
    foreach ($folder in $folders) {
        $name = if ($single) { 'Concentration' } else { $folder.Name }
        if (!$contents.Contains($name)) { throw "No guide entry for $name." }
        $pages.Add($name, @{ Path = $folder.FullName; Results = $results.FullName })
    }
}
if (!$pages.Count) { throw 'No analysis directories.' }
$destination = New-Item -ItemType Directory -Path $OutDirectory
$state = switch ($Phase) {
    'before' { 'Original data' }
    'unrefreshed' { 'New data, before model refresh' }
    'after' { 'After model refresh' }
    'recheck-after' { 'Refreshed models, checked again' }
}
$index = [Collections.Generic.List[string]]::new()
$index.Add(@"
<!doctype html>
<html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>By / Analyses</title>
<style>
:root{color-scheme:light dark;font:16px/1.53 system-ui;--rule:color-mix(in srgb,currentColor 18%,transparent)}
body{max-width:60rem;margin:2.5rem auto;padding:0 4vw}
h1{font-size:2.2rem;letter-spacing:-.03em}h2{font-size:1.28rem;margin-top:2rem}
a{display:grid;grid-template-columns:9rem 1fr;gap:1rem;padding:.68rem 0;border-top:1px solid var(--rule);color:inherit;text-decoration:none}
a:hover,a:focus{background:color-mix(in srgb,currentColor 5%,transparent)}
strong{color:light-dark(#1654a3,#92c6ff)}
@media(max-width:630px){a{display:block}strong{display:block}}
</style>
<body><main><h1>By</h1>
<p>$($pages.Count) analyses. Each page contains the By source, model bindings, DAX, MDX and native results.</p>
<p>$state</p>
"@)
$last = ''
foreach ($name in $contents.Keys) {
    if (!$pages.ContainsKey($name)) { continue }
    $entry = $contents[$name]
    if ($last -ne $entry.Section) {
        $last = $entry.Section
        $index.Add("<h2>$(ConvertTo-ByText $last)</h2>")
    }
    $page = $pages[$name]
    $out = Join-Path $destination.FullName "$name.html"
    & (Join-Path $PSScriptRoot 'Compare.ps1') @page -Example $name -Question $entry.Question -OutFile $out -LinkIndex | Out-Null
    $index.Add("<a href='$name.html'><strong>$name</strong><span>$(ConvertTo-ByText $entry.Question)</span></a>")
}
$index.Add('</main></body></html>')
$file = Join-Path $destination.FullName 'index.html'
[IO.File]::WriteAllLines($file, $index, [Text.UTF8Encoding]::new($false))
$file
