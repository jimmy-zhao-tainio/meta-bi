Set-StrictMode -Version 2.0
$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "0-probe-common.ps1")
$root = Join-Path ([System.IO.Path]::GetTempPath()) ("probe-config-" + [Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $root | Out-Null
try {
    @'
@{
    Systems = [ordered]@{
        Alpha = @{ ConnectionString = "Server=.;Database=Alpha;Integrated Security=true"; ImportTransforms = $false }
        Beta = @{ SourceSystems = @("Alpha"); TargetViewSuffix = "_Load"; GenerateDataQuality = $true }
        Gamma = @{ AllowEmptyTransforms = $true }
    }
}
'@ | Set-Content -LiteralPath (Join-Path $root "probe-settings.ps1") -Encoding UTF8
    $settings = Get-ProbeSettings -RootFull $root
    if ((@(Get-ProbeSchemaDatabases) -join ",") -ne "Alpha,Beta,Gamma") { throw "Unexpected schema systems" }
    if ((@(Get-ProbeTransformDatabases) -join ",") -ne "Beta,Gamma") { throw "Unexpected transform systems" }
    if ((@(Get-ProbeDqDatabases) -join ",") -ne "Beta") { throw "Unexpected DQ systems" }
    if (($settings.Systems.Beta.SourceSystems -join ",") -ne "Beta,Alpha") { throw "Unexpected source systems" }
    if ((Get-ProbeRawInputs)["Gamma"] -ne "Gamma-Views.txt") { throw "Unexpected raw export name" }
    if (-not (Test-ProbeOptionalTransformDatabase -Database "Gamma")) { throw "Expected optional transform" }
    if ((Get-ProbeImportTargetSqlIdentifier -ObjectKind View -BaseName "dbo.Sales_Load" -TargetPrefix "Beta." -Database Beta) -ne "Beta.dbo.Sales") { throw "Unexpected target" }
    if ($null -ne (Get-ProbeImportTargetSqlIdentifier -ObjectKind View -BaseName "dbo.Sales_Load" -Database Gamma)) { throw "Targetless default violated" }
    if ($settings.Systems.Gamma.IgnoreTargetColumnsIfPresent.Count -ne 0) { throw "Unexpected default column ignores" }
    @'
@{ Systems = @{ Alpha = @{ SourceSystems = @("Missing") } } }
'@ | Set-Content -LiteralPath (Join-Path $root "probe-settings.ps1") -Encoding UTF8
    $rejected = $false
    try { $null = Get-ProbeSettings -RootFull $root } catch { $rejected = $_.Exception.Message -like "*Unknown source system*" }
    if (-not $rejected) { throw "Unknown source reference was not rejected" }
    Write-Host "Probe configuration tests passed."
} finally {
    Remove-Item -LiteralPath $root -Recurse -Force
}
