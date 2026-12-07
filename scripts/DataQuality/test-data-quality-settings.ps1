Set-StrictMode -Version 2.0
$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "0-data-quality-common.ps1")
$root = Join-Path ([System.IO.Path]::GetTempPath()) ("dq-config-" + [Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $root | Out-Null
try {
    @'
@{
    Systems = [ordered]@{
        Alpha = @{ ConnectionString = "Server=.;Database=Alpha;Integrated Security=true"; ImportTransforms = $false }
        Beta = @{ SourceSystems = @("Alpha"); TargetViewSuffix = "_Load"; GenerateDataQuality = $true }
        Gamma = @{
            AllowEmptyTransforms = $true
            TargetMappings = @(
                @{ Pattern = '^(dbo\.Summary.+)_LoadView$'; Replacement = '$1' }
                @{ Pattern = '^(.+)_LoadView$'; Replacement = '${1}_Live' }
            )
        }
    }
}
'@ | Set-Content -LiteralPath (Join-Path $root "data-quality-settings.ps1") -Encoding UTF8
    $settings = Get-DataQualitySettings -RootFull $root
    if ((@(Get-DataQualitySchemaDatabases) -join ",") -ne "Alpha,Beta,Gamma") { throw "Unexpected schema systems" }
    if ((@(Get-DataQualityTransformDatabases) -join ",") -ne "Beta,Gamma") { throw "Unexpected transform systems" }
    if ((@(Get-DataQualityDatabases) -join ",") -ne "Beta") { throw "Unexpected DQ systems" }
    if (($settings.Systems.Beta.SourceSystems -join ",") -ne "Beta,Alpha") { throw "Unexpected source systems" }
    if ((Get-DataQualityRawInputs)["Gamma"] -ne "Gamma-Views.txt") { throw "Unexpected raw export name" }
    if (-not (Test-DataQualityOptionalTransformDatabase -Database "Gamma")) { throw "Expected optional transform" }
    if ((Get-DataQualityImportTargetSqlIdentifier -ObjectKind View -BaseName "dbo.Sales_Load" -TargetPrefix "Beta." -Database Beta) -ne "Beta.dbo.Sales") { throw "Unexpected target" }
    if ($null -ne (Get-DataQualityImportTargetSqlIdentifier -ObjectKind View -BaseName "dbo.Sales" -TargetPrefix "Beta." -Database Beta)) { throw "Unmatched suffix must be targetless" }
    if ($null -ne (Get-DataQualityImportTargetSqlIdentifier -ObjectKind InlineTvf -BaseName "dbo.Sales_Load" -TargetPrefix "Beta." -Database Beta)) { throw "Functions must not acquire a suffix-mapped target" }
    if ($null -ne (Get-DataQualityImportTargetSqlIdentifier -ObjectKind View -BaseName "dbo.Sales_Load" -Database Gamma)) { throw "Targetless default violated" }
    if ($settings.Systems.Gamma.IgnoreTargetColumnsIfPresent.Count -ne 0) { throw "Unexpected default column ignores" }
    if ((Get-DataQualityImportTargetSqlIdentifier -ObjectKind View -BaseName "dbo.SummarySales_LoadView" -Database Gamma) -ne "dbo.SummarySales") { throw "First mapping must win" }
    if ((Get-DataQualityImportTargetSqlIdentifier -ObjectKind View -BaseName "stage.Sales_LoadView" -Database Gamma) -ne "stage.Sales_Live") { throw "Unexpected mapped target" }
    if ((Get-DataQualityImportTargetSqlIdentifier -ObjectKind View -BaseName "stage.Sales_loadview" -TargetPrefix "Gamma." -Database Gamma) -ne "Gamma.stage.Sales_Live") { throw "Unexpected case-insensitive corpus mapping" }
    if ($null -ne (Get-DataQualityImportTargetSqlIdentifier -ObjectKind View -BaseName "dbo.Other" -Database Gamma)) { throw "Unmatched view must be targetless" }
    if ($null -ne (Get-DataQualityImportTargetSqlIdentifier -ObjectKind InlineTvf -BaseName "dbo.Sales_LoadView" -Database Gamma)) { throw "Function must be targetless" }

    @'
@{ Systems = @{ Alpha = @{ TargetMappings = @(@{ Pattern = '['; Replacement = 'x' }) } } }
'@ | Set-Content -LiteralPath (Join-Path $root "data-quality-settings.ps1") -Encoding UTF8
    $rejected = $false
    try { $null = Get-DataQualitySettings -RootFull $root } catch { $rejected = $_.Exception.Message -like "*Invalid target mapping regex*" }
    if (-not $rejected) { throw "Invalid regex was not rejected" }
    @'
@{ Systems = @{ Alpha = @{ TargetViewSuffix = '_Old'; TargetMappings = @() } } }
'@ | Set-Content -LiteralPath (Join-Path $root "data-quality-settings.ps1") -Encoding UTF8
    $rejected = $false
    try { $null = Get-DataQualitySettings -RootFull $root } catch { $rejected = $_.Exception.Message -like "*not both*" }
    if (-not $rejected) { throw "Conflicting target settings were not rejected" }
    @'
@{ Systems = @{ Alpha = @{ SourceSystems = @("Missing") } } }
'@ | Set-Content -LiteralPath (Join-Path $root "data-quality-settings.ps1") -Encoding UTF8
    $rejected = $false
    try { $null = Get-DataQualitySettings -RootFull $root } catch { $rejected = $_.Exception.Message -like "*Unknown source system*" }
    if (-not $rejected) { throw "Unknown source reference was not rejected" }
    @'
@{ Systems = @{ Alpha = @{ ExpectedDatabase = ('x' * 129) } } }
'@ | Set-Content -LiteralPath (Join-Path $root "data-quality-settings.ps1") -Encoding UTF8
    $rejected = $false
    try { $null = Get-DataQualitySettings -RootFull $root } catch { $rejected = $_.Exception.Message -like "*ExpectedDatabase*" }
    if (-not $rejected) { throw "Overlong catalog name was not rejected" }
    $pack = Join-Path $root 'Review.sql'
    $source = "Sales'2026"
    Set-Content -LiteralPath $pack -Encoding UTF8 -Value @(
        '/* MetaDQ central deployment v2 */',
        "DECLARE @source sysname = DB_NAME(DB_ID(N'Sales''2026'));"
    )
    Assert-DataQualityPack -Path $pack -SourceDatabaseName $source
    $rejected = $false
    try { Assert-DataQualityPack $pack 'AnotherSource' } catch { $rejected = $_.Exception.Message -like '*configured source*' }
    if (!$rejected) { throw 'Pack for another source was accepted.' }
    foreach ($oldHeader in @('CREATE SCHEMA [dq];', '/* MetaDQ central deployment v1 */')) {
        Set-Content -LiteralPath $pack -Value $oldHeader
        $rejected = $false
        try { Assert-DataQualityPack $pack $source } catch { $rejected = $_.Exception.Message -like '*assessment-aware MetaDQ pack*' }
        if (!$rejected) { throw "Outdated pack was accepted: $oldHeader" }
    }
    Write-Host "Data-quality configuration tests passed."
} finally {
    Remove-Item -LiteralPath $root -Recurse -Force
}
