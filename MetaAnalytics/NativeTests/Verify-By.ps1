# Verify a complete archived run without loading Meta, Analysis Services or the By translator.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Evidence,
    [string]$Regenerated
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath $Evidence).Path
$culture = [Globalization.CultureInfo]::InvariantCulture

function Read-ReviewValues([string]$Path) {
    $rows = [IO.File]::ReadAllLines($Path)
    if ($rows[0] -cne "index`tvalue") { throw "Invalid header in $Path" }
    for ($i = 1; $i -lt $rows.Length; $i++) {
        $parts = $rows[$i].Split([char]9)
        if ($parts.Length -ne 2 -or $parts[0] -cne [string]($i - 1)) { throw "Bad cell index in $Path" }
        $parts[1]
    }
}

function Assert-ReviewValue([string]$Expected, [string]$Actual, [string]$Location) {
    if ([string]::Equals($Expected, $Actual, [StringComparison]::Ordinal)) { return }
    $pattern = '^(integer|double|decimal|single):'
    if ($Expected -cmatch $pattern -and $Actual -cmatch $pattern) {
        $x = [double]::Parse($Expected.Split(':')[1], $culture)
        $y = [double]::Parse($Actual.Split(':')[1], $culture)
        if ([Math]::Abs($x - $y) -le 1e-7 * [Math]::Max(1.0, [Math]::Abs($x))) { return }
    }
    throw "$Location expected [$Expected], found [$Actual]"
}

$checks = @(Import-Csv -Encoding UTF8 -Delimiter "`t" -LiteralPath (Join-Path $root 'checks.tsv'))
$dirs = @(Get-ChildItem -LiteralPath $root -Directory | Sort-Object Name)
if ($dirs.Count -ne 30) { throw 'Expected a full 30-sketch archive.' }
$total = 0
$probes = 0
$values = 0
$slots = 0
foreach ($case in $dirs) {
    $total++
    if (!$case.Name.StartsWith(('{0:00}-' -f $total))) { throw "Unexpected directory $case" }
    $source = Join-Path $case.FullName ($case.Name.Substring(3) + '.mas')
    if (!(Test-Path -LiteralPath $source -PathType Leaf)) { throw "Missing $source" }
    $parts = @(Get-ChildItem -LiteralPath $case.FullName -Directory | Sort-Object Name)
    if (!$parts.Count) { throw "No probes for $case" }
    foreach ($probe in $parts) {
        $probes++
        $id = $case.Name + '/' + $probe.Name
        $dir = $probe.FullName
        foreach ($asset in 'inputs.tsv','request.txt','layout.tsv','expected.tsv','query.dax','query.mdx') {
            $file = Join-Path $dir $asset
            if ((Get-Item -LiteralPath $file).Length -eq 0) { throw "Empty $file" }
            if ($Regenerated) {
                $other = Join-Path (Join-Path $Regenerated $id) $asset
                if ((Get-FileHash -LiteralPath $file).Hash -cne (Get-FileHash -LiteralPath $other).Hash) {
                    throw "Regeneration changed $id/$asset"
                }
            }
        }
        $expected = @(Read-ReviewValues (Join-Path $dir 'expected.tsv'))
        $layout = @(Import-Csv -Encoding UTF8 -Delimiter "`t" -LiteralPath (Join-Path $dir 'layout.tsv'))
        foreach ($lang in 'dax','mdx') {
            $entry = @($checks | Where-Object { $_.probe -ceq $id -and $_.target -ceq $lang })
            if ($entry.Count -ne 1 -or $entry[0].status -cne 'PASS') { throw "Missing pass for $id/$lang" }
            $raw = @(Read-ReviewValues (Join-Path $dir "$lang.raw.tsv"))
            $actual = @(Read-ReviewValues (Join-Path $dir "$lang.actual.tsv"))
            if ($raw.Count -ne $layout.Count -or $raw.Count -ne [int]$entry[0].cells) { throw "$id/$lang raw width" }
            if ($actual.Count -ne $expected.Count -or $actual.Count -ne [int]$entry[0].values) { throw "$id/$lang result width" }
            $read = 0
            $keep = $true
            for ($i = 0; $i -lt $raw.Count; $i++) {
                if ($i -ne [int]$layout[$i].slot) { throw "$id/$lang layout at $i" }
                if ($layout[$i].field -ceq 'included') {
                    if ($raw[$i] -cnotmatch '^(integer|double|decimal|single):[01](\.0+)?$') { throw "$id/$lang invalid inclusion at $i" }
                    $keep = [double]::Parse($raw[$i].Split(':')[1], $culture) -eq 1
                } elseif ($keep) {
                    if (![string]::Equals($raw[$i], $actual[$read], [StringComparison]::Ordinal)) { throw "$id/$lang decoding at $i" }
                    Assert-ReviewValue $expected[$read] $actual[$read] "$id/$lang value $read"
                    $read++
                } elseif ($raw[$i] -cne 'missing') { throw "$id/$lang unmasked field at $i" }
            }
            if ($read -ne $expected.Count) { throw "$id/$lang decoded width" }
            $values += $read
            $slots += $raw.Count
        }
    }
}
if ($checks.Count -ne 2 * $probes) { throw 'Unexpected extra status rows.' }
"Verified $total sketches, $probes probes, $($checks.Count) query results, $slots raw cells and $values returned values."
