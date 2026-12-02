param(
    [string]$OutputPath,
    [switch]$KeepOutput
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = "Stop"

function Assert-Exists {
    param([Parameter(Mandatory = $true)][string]$Path)

    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) {
        throw "Expected file was not created: $Path"
    }
}

function Assert-Contains {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [Parameter(Mandatory = $true)][string]$Text
    )

    $content = Get-Content -LiteralPath $Path -Raw
    if ($content.IndexOf($Text, [System.StringComparison]::OrdinalIgnoreCase) -lt 0) {
        throw "Expected '$Path' to contain '$Text'."
    }
}

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$splitter = Join-Path $root "split-sql-objects.ps1"
$common = Join-Path $root "0-probe-common.ps1"
$fixture = Join-Path $root "Tests\sample-objects.sql"
. $common

$createdTemporaryOutput = $false
if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $OutputPath = Join-Path ([System.IO.Path]::GetTempPath()) ("meta-bi-splitter-self-test-" + [Guid]::NewGuid().ToString("N"))
    $createdTemporaryOutput = $true
}

try {
    & powershell -NoProfile -ExecutionPolicy Bypass -File $splitter -InputFile $fixture -OutputPath $OutputPath -Overwrite
    if ($LASTEXITCODE -ne 0) {
        throw "Splitter exited with code $LASTEXITCODE."
    }

    $viewFile = Join-Path $OutputPath "Views\dbo.Customer View.sql"
    $inlineTvfFile = Join-Path $OutputPath "Tvf\dbo.fnInlineOrders.sql"
    $scalarFile = Join-Path $OutputPath "Functions\Scalar\dbo.fnScalarCode.sql"
    $multiStatementFile = Join-Path $OutputPath "Functions\MultiStatementTvf\dbo.fnMultiStatement.sql"
    $manifestFile = Join-Path $OutputPath "split-manifest.tsv"

    Assert-Exists -Path $viewFile
    Assert-Exists -Path $inlineTvfFile
    Assert-Exists -Path $scalarFile
    Assert-Exists -Path $multiStatementFile
    Assert-Exists -Path $manifestFile

    Assert-Contains -Path $viewFile -Text "SET ANSI_NULLS ON"
    Assert-Contains -Path $viewFile -Text "SET QUOTED_IDENTIFIER ON"
    Assert-Contains -Path $viewFile -Text "SELECT N'104' AS Code"

    $manifestRows = Import-Csv -LiteralPath $manifestFile -Delimiter "`t"
    $requiredKinds = @("View", "InlineTvf", "ScalarFunction", "MultiStatementTvf")
    foreach ($kind in $requiredKinds) {
        if (-not ($manifestRows | Where-Object { $_.ObjectKind -eq $kind })) {
            throw "Manifest did not contain expected ObjectKind '$kind'."
        }
    }

    $targetViewTarget = Get-ProbeImportTargetSqlIdentifier -ObjectKind "View" -BaseName "dbo.Customer_TargetView" -TargetPrefix "WarehouseDb."
    if ($targetViewTarget -ne "WarehouseDb.dbo.Customer") {
        throw "Expected _TargetView import target to drop suffix and keep prefix; got '$targetViewTarget'."
    }

    $helperTarget = Get-ProbeImportTargetSqlIdentifier -ObjectKind "View" -BaseName "dbo.Customer" -TargetPrefix "WarehouseDb."
    if ($null -ne $helperTarget) {
        throw "Expected non-_TargetView import target to be blank; got '$helperTarget'."
    }

    $tvfTarget = Get-ProbeImportTargetSqlIdentifier -ObjectKind "InlineTvf" -BaseName "dbo.fnCustomer_TargetView" -TargetPrefix "WarehouseDb."
    if ($null -ne $tvfTarget) {
        throw "Expected InlineTvf import target to be blank; got '$tvfTarget'."
    }

    Write-Host "Splitter self-test passed."
    Write-Host "Output: $OutputPath"
} finally {
    if ($createdTemporaryOutput -and -not $KeepOutput -and (Test-Path -LiteralPath $OutputPath)) {
        Remove-Item -LiteralPath $OutputPath -Recurse -Force
    }
}
