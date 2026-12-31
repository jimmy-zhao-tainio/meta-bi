# Read a prepared analysis directory. No build, deployment or server connection.
[CmdletBinding()]
param(
    [Parameter(Mandatory, Position=0)][string]$Path,
    [string]$OutFile,
    [string]$Results,
    [string]$Example,
    [string]$Question,
    [switch]$LinkIndex
)
$ErrorActionPreference = 'Stop'
$folder = Get-Item -LiteralPath $Path
if (!$folder.PSIsContainer) { throw "Expected a prepared analysis directory." }
$source = @(Get-ChildItem -LiteralPath $folder.FullName -File -Filter '*.mas' |
    Where-Object { $_.BaseName -notin 'Bindings','Reports','RoundTrip' })
if ($source.Count -ne 1) { throw "Choose one analysis directory containing its .mas file and both target queries." }
function Read-ByText([string]$name) {
    $text = [IO.File]::ReadAllText((Join-Path $folder.FullName $name))
    [Net.WebUtility]::HtmlEncode($text.TrimEnd())
}
function ConvertTo-ByHtml([string]$value) { [Net.WebUtility]::HtmlEncode($value) }
if (!$Example) { $Example = $source[0].BaseName }
$title = ConvertTo-ByHtml $Example
$intro = if ($Question) { "<p>$(ConvertTo-ByHtml $Question)</p>" }
$navigation = if ($LinkIndex) { "<nav><a href='index.html'>All analyses</a></nav>" }
$reports = if (Test-Path -LiteralPath (Join-Path $folder.FullName 'Reports.mas')) {
    "<h3>Additional definitions and reports</h3><pre>$(Read-ByText 'Reports.mas')</pre>"
}
$files = @(Get-ChildItem -LiteralPath $folder.FullName -File -Filter '*.dax' | Sort-Object Name)
if ('Measures' -notin $files.BaseName -or 'request' -notin $files.BaseName) {
    throw "Run prepare first. Both Measures and request are required."
}
$readings = @{}
$caption = 'Generated expressions and queries. Execution results are checked separately.'
if ($Results) {
    $caption = 'Each reading pairs the expected value with the two native results. An empty cell has no value.'
    $rows = @(Import-Csv -LiteralPath $Results -Delimiter ([char]9) -Encoding UTF8 | Where-Object {
        $_.example -ceq $Example -or $_.example.StartsWith("$Example-", [StringComparison]::Ordinal)
    })
    if (!$rows.Count) { throw "No readings for $Example." }
    foreach ($group in ($rows | Group-Object example)) {
        $key = if ($group.Name -ceq $Example) { 'request' } else { $group.Name.Substring($Example.Length+1) }
        if ($key -notin $files.BaseName -or $key -eq 'Measures') { throw "No query for $($group.Name)." }
        $targets = @{ dax = [ordered]@{}; mdx = [ordered]@{} }
        foreach ($cell in $group.Group) {
            $id = "$($cell.row)/$($cell.column)"
            $target = $targets[$cell.target]
            if ($cell.status -cne 'pass' -or $null -eq $target -or $target.Contains($id)) {
                throw "Failed, unknown or duplicate result for $($group.Name) $($cell.target) $id."
            }
            $target.Add($id, $cell)
        }
        if ($targets.dax.Count -ne $targets.mdx.Count) { throw "Missing target for $($group.Name)." }
        if ($targets.dax.Contains('0/rows')) {
            foreach ($target in $targets.Values) {
                $shape = $target['0/rows']
                if ($target.Count -ne 1 -or $shape.type -cne 'RowCount' -or
                    $shape.expected -cne '0' -or $shape.actual -cne '0') {
                    throw "Mismatched empty result for $($group.Name)."
                }
            }
            $readings[$key] = '<p>Expected zero rows. Both engines returned zero rows.</p>'
            continue
        }
        $body = foreach ($id in $targets.dax.Keys) {
            $a = $targets.dax[$id]
            $b = $targets.mdx[$id]
            if ($null -eq $b -or $a.expected -cne $b.expected) { throw "Inconsistent readings at $($group.Name) $id." }
            "<tr><td>$(ConvertTo-ByHtml $a.row)</td><td>$(ConvertTo-ByHtml $a.column)</td>" +
            "<td>$(ConvertTo-ByHtml $a.expected)</td><td>$(ConvertTo-ByHtml $a.actual)</td><td>$(ConvertTo-ByHtml $b.actual)</td></tr>"
        }
        $readings[$key] = "<details><summary>Native results &middot; $($targets.dax.Count) cells per engine</summary>" +
            "<div class='table'><table><thead><tr><th>Row</th><th>Column</th><th>Expected</th><th>DAX</th><th>MDX</th></tr></thead>" +
            "<tbody>$($body -join '')</tbody></table></div></details>"
    }
}
$panels = foreach ($file in $files) {
    if ($Results -and $file.BaseName -ne 'Measures' -and !$readings.ContainsKey($file.BaseName)) {
        throw "Missing native results for $Example $($file.BaseName)."
    }
    $label = switch ($file.BaseName) {
        'Measures' { 'Model expressions' }
        'request'  { 'Report query' }
        default    { 'Report query &middot; ' + [Net.WebUtility]::HtmlEncode($file.BaseName) }
    }
    $mdx = $file.BaseName + '.mdx'
    $daxText = Read-ByText $file.Name
    $mdxText = Read-ByText $mdx
    if (!$mdxText) { $mdxText = '<i>No calculated members or named sets.</i>' }
    if (!$daxText) { $daxText = '<i>No measure expressions.</i>' }
    "<section><h2>$label</h2>$($readings[$file.BaseName])<div class='pair'><div><h3>DAX</h3><pre>$daxText</pre></div><div><h3>MDX</h3><pre>$mdxText</pre></div></div></section>"
}
$html = @"
<!doctype html>
<html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>By / $title</title>
<style>
:root{color-scheme:light dark;font:16px/1.5 system-ui;--rule:color-mix(in srgb,currentColor 18%,transparent)}
body{max-width:110rem;margin:2.5rem auto;padding:0 4vw}
h1{font-size:2rem;font-weight:600}h2{font-size:1.15rem;border-top:1px solid var(--rule);padding-top:1rem}
h3,summary{font-size:.875rem;font-weight:600}summary{cursor:pointer}
a,summary{color:light-dark(#1654a3,#92c6ff)}
.table{overflow:auto;max-height:68vh}table{border-collapse:collapse;font:14px/1.5 Consolas,monospace}
td,th{padding:.32rem .74rem;border-bottom:1px solid var(--rule);white-space:pre;text-align:right}
td:nth-child(2){text-align:left}th{position:sticky;top:0;background:Canvas}
.pair{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:2rem}
pre{white-space:pre-wrap;overflow-wrap:anywhere;font:14px/1.6 Consolas,monospace;tab-size:4}
details,section{margin:1.6rem 0} @media(max-width:850px){.pair{grid-template-columns:minmax(0,1fr);gap:0}}
</style>
<body><main>$navigation<h1>By / $title</h1>$intro
<pre>$(Read-ByText $source[0].Name)</pre>
$reports
<details><summary>Model bindings</summary><pre>$(Read-ByText 'Bindings.mas')</pre></details>
<p>$caption</p>
$($panels -join [Environment]::NewLine)
</main></body></html>
"@
if (!$OutFile) { $OutFile = Join-Path $folder.FullName 'Compare.html' }
$destination = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutFile)
$stream = [IO.File]::Open($destination, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write)
try {
    $bytes = [Text.Encoding]::UTF8.GetBytes($html)
    $stream.Write($bytes, 0, $bytes.Length)
} finally { $stream.Dispose() }
$destination
