param(
    [Parameter(Mandatory = $true)]
    [string]$InputFile,

    [Parameter(Mandatory = $true)]
    [string]$OutputPath,

    [string]$DefaultSchema = "dbo",

    [switch]$Overwrite,

    [switch]$VerboseSummary
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = "Stop"

function Get-FullPath {
    param([Parameter(Mandatory = $true)][string]$Path)

    return [System.IO.Path]::GetFullPath($Path)
}

function Remove-GeneratedOutput {
    param([Parameter(Mandatory = $true)][string]$OutputPathFull)

    $generatedNames = @("Views", "Tvf", "Functions", "_Unmatched", "split-manifest.tsv")
    foreach ($name in $generatedNames) {
        $path = Join-Path $OutputPathFull $name
        if (Test-Path -LiteralPath $path) {
            $fullPath = [System.IO.Path]::GetFullPath($path)
            if (-not $fullPath.StartsWith($OutputPathFull, [System.StringComparison]::OrdinalIgnoreCase)) {
                throw "Refusing to remove generated path outside output path: $fullPath"
            }

            Remove-Item -LiteralPath $path -Recurse -Force
        }
    }
}

function Get-InvalidFileNamePattern {
    $invalidChars = [System.IO.Path]::GetInvalidFileNameChars()
    $escaped = @()
    foreach ($char in $invalidChars) {
        $escaped += [Regex]::Escape([string]$char)
    }

    return "[{0}]" -f ($escaped -join "")
}

function ConvertTo-SafeFileSegment {
    param([Parameter(Mandatory = $true)][string]$Value)

    $segment = [Regex]::Replace($Value, (Get-InvalidFileNamePattern), "_")
    $segment = [Regex]::Replace($segment, "[\x00-\x1F]", "_").Trim()
    $segment = $segment.TrimEnd([char[]]@(".", " "))
    if ([string]::IsNullOrWhiteSpace($segment)) {
        throw "Identifier part '$Value' cannot be converted to a safe Windows file name segment."
    }

    return $segment
}

function Normalize-IdentifierPart {
    param([Parameter(Mandatory = $true)][string]$Value)

    $trimmed = $Value.Trim()
    if ($trimmed.StartsWith("[") -and $trimmed.EndsWith("]")) {
        return $trimmed.Substring(1, $trimmed.Length - 2).Replace("]]", "]")
    }

    if ($trimmed.StartsWith('"') -and $trimmed.EndsWith('"')) {
        return $trimmed.Substring(1, $trimmed.Length - 2).Replace('""', '"')
    }

    return $trimmed
}

function Split-SqlMultipartName {
    param([Parameter(Mandatory = $true)][string]$IdentifierText)

    $matches = [Regex]::Matches(
        $IdentifierText,
        '\[(?:[^\]]|\]\])+\]|"[^"]*(?:""[^"]*)*"|[^.\s(),]+'
    )

    $parts = New-Object System.Collections.ArrayList
    foreach ($match in $matches) {
        $null = $parts.Add((Normalize-IdentifierPart -Value $match.Value))
    }

    if ($parts.Count -eq 0) {
        throw "Could not parse SQL object identifier '$IdentifierText'."
    }

    return ,$parts.ToArray()
}

function Remove-SqlCommentsForDetection {
    param([Parameter(Mandatory = $true)][string]$Sql)

    $withoutBlockComments = [Regex]::Replace($Sql, '(?s)/\*.*?\*/', '')
    return [Regex]::Replace($withoutBlockComments, '(?m)--.*$', '')
}

function Test-SetOptionsBatch {
    param([Parameter(Mandatory = $true)][string]$BatchText)

    $detectionText = Remove-SqlCommentsForDetection -Sql $BatchText
    $hasSetOption = $false
    foreach ($line in ($detectionText -split "`r?`n")) {
        $trimmed = $line.Trim()
        if ([string]::IsNullOrWhiteSpace($trimmed)) {
            continue
        }

        if ($trimmed -match '^(?i)SET\s+(ANSI_NULLS|QUOTED_IDENTIFIER)\s+(ON|OFF)\s*;?$') {
            $hasSetOption = $true
            continue
        }

        return $false
    }

    return $hasSetOption
}

function Get-ObjectHeader {
    param(
        [Parameter(Mandatory = $true)][string]$BatchText,
        [Parameter(Mandatory = $true)][string]$DefaultSchemaName
    )

    $nameToken = '(?:\[(?:[^\]]|\]\])+\]|"[^"]*(?:""[^"]*)*"|[A-Za-z_#@][A-Za-z0-9_@$#]*)'
    $pattern = '(?is)\A(?:\s+|--[^\r\n]*(?:\r?\n|$)|/\*.*?\*/)*(?<verb>CREATE\s+(?:OR\s+ALTER\s+)?|ALTER\s+)(?<kind>VIEW|FUNCTION)\s+(?<name>' + $nameToken + '(?:\s*\.\s*' + $nameToken + '){0,2})'
    $match = [Regex]::Match($BatchText, $pattern)
    if (-not $match.Success) {
        return $null
    }

    $identifierParts = Split-SqlMultipartName -IdentifierText $match.Groups["name"].Value
    if ($identifierParts.Count -ge 2) {
        $schemaName = $identifierParts[$identifierParts.Count - 2]
        $objectName = $identifierParts[$identifierParts.Count - 1]
    } else {
        $schemaName = $DefaultSchemaName
        $objectName = $identifierParts[0]
    }

    return [PSCustomObject]@{
        Kind = $match.Groups["kind"].Value.ToUpperInvariant()
        SchemaName = $schemaName
        ObjectName = $objectName
    }
}

function Get-FunctionObjectKind {
    param([Parameter(Mandatory = $true)][string]$BatchText)

    if ($BatchText -match '(?is)\bRETURNS\s+@[A-Za-z_#@][A-Za-z0-9_@$#]*\s+TABLE\b') {
        return "MultiStatementTvf"
    }

    if ($BatchText -match '(?is)\bRETURNS\s+TABLE\b') {
        if ($BatchText -match '(?is)\bAS\s+RETURN\b' -or $BatchText -match '(?is)\bRETURN\s*\(' -or $BatchText -match '(?is)\bRETURN\s+SELECT\b') {
            return "InlineTvf"
        }

        return "UnknownFunction"
    }

    if ($BatchText -match '(?is)\bRETURNS\b') {
        return "ScalarFunction"
    }

    return "UnknownFunction"
}

function Get-ObjectKind {
    param(
        [Parameter(Mandatory = $true)]$Header,
        [Parameter(Mandatory = $true)][string]$BatchText
    )

    if ($Header.Kind -eq "VIEW") {
        return "View"
    }

    return Get-FunctionObjectKind -BatchText $BatchText
}

function Get-ObjectOutputDirectory {
    param([Parameter(Mandatory = $true)][string]$ObjectKind)

    switch ($ObjectKind) {
        "View" { return "Views" }
        "InlineTvf" { return "Tvf" }
        "ScalarFunction" { return "Functions\Scalar" }
        "MultiStatementTvf" { return "Functions\MultiStatementTvf" }
        default { return "Functions\Unknown" }
    }
}

function Get-ManifestObjectKind {
    param([Parameter(Mandatory = $true)][string]$ObjectKind)

    switch ($ObjectKind) {
        "View" { return "View" }
        "InlineTvf" { return "InlineTvf" }
        "ScalarFunction" { return "ScalarFunction" }
        "MultiStatementTvf" { return "MultiStatementTvf" }
        default { return "UnknownFunction" }
    }
}

function Split-IntoBatches {
    param([string[]]$Lines)

    $batches = New-Object System.Collections.ArrayList
    $currentLines = New-Object System.Collections.ArrayList
    $batchNumber = 1
    $startLine = 1
    $lineNumber = 0

    foreach ($line in $Lines) {
        $lineNumber++
        if ($line -match '^\s*GO\s*$') {
            $text = ($currentLines.ToArray() -join [Environment]::NewLine)
            $null = $batches.Add([PSCustomObject]@{
                BatchNumber = $batchNumber
                StartLine = $startLine
                EndLine = $lineNumber - 1
                Text = $text
                GoTerminated = $true
            })

            $currentLines.Clear()
            $batchNumber++
            $startLine = $lineNumber + 1
            continue
        }

        $null = $currentLines.Add($line)
    }

    if ($currentLines.Count -gt 0 -or $Lines.Count -eq 0) {
        $text = ($currentLines.ToArray() -join [Environment]::NewLine)
        $null = $batches.Add([PSCustomObject]@{
            BatchNumber = $batchNumber
            StartLine = $startLine
            EndLine = $lineNumber
            Text = $text
            GoTerminated = $false
        })
    }

    return ,$batches.ToArray()
}

function New-UniqueObjectFilePath {
    param(
        [Parameter(Mandatory = $true)][string]$DirectoryPath,
        [Parameter(Mandatory = $true)][string]$SchemaName,
        [Parameter(Mandatory = $true)][string]$ObjectName,
        [Parameter(Mandatory = $true)]$UsedPaths
    )

    $safeSchema = ConvertTo-SafeFileSegment -Value $SchemaName
    $safeObject = ConvertTo-SafeFileSegment -Value $ObjectName
    $baseFileName = "$safeSchema.$safeObject"
    $candidate = Join-Path $DirectoryPath "$baseFileName.sql"
    $index = 2

    while ($UsedPaths.ContainsKey($candidate.ToLowerInvariant()) -or (Test-Path -LiteralPath $candidate -PathType Leaf)) {
        $candidate = Join-Path $DirectoryPath "$baseFileName-$index.sql"
        $index++
    }

    $UsedPaths[$candidate.ToLowerInvariant()] = $true
    return $candidate
}

function Write-SqlBatches {
    param(
        [Parameter(Mandatory = $true)][object[]]$BatchesToWrite,
        [Parameter(Mandatory = $true)][string]$Path
    )

    $lines = New-Object System.Collections.ArrayList
    for ($i = 0; $i -lt $BatchesToWrite.Count; $i++) {
        $batch = $BatchesToWrite[$i]
        if ($batch.Text.Length -gt 0) {
            $batchLines = $batch.Text -split "`r?`n", -1
            foreach ($batchLine in $batchLines) {
                $null = $lines.Add($batchLine)
            }
        }

        if ($batch.GoTerminated -or $i -lt ($BatchesToWrite.Count - 1)) {
            $null = $lines.Add("GO")
        }

        if ($i -lt ($BatchesToWrite.Count - 1)) {
            $null = $lines.Add("")
        }
    }

    $content = ($lines.ToArray() -join [Environment]::NewLine) + [Environment]::NewLine
    [System.IO.File]::WriteAllText($Path, $content, (New-Object System.Text.UTF8Encoding -ArgumentList $false))
}

function Add-TsvRow {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [Parameter(Mandatory = $true)][object[]]$Values
    )

    $escaped = @()
    foreach ($value in $Values) {
        if ($null -eq $value) {
            $escaped += ""
        } else {
            $escaped += ([string]$value).Replace("`t", " ").Replace("`r", " ").Replace("`n", " ")
        }
    }

    Add-Content -LiteralPath $Path -Value ($escaped -join "`t") -Encoding UTF8
}

function Write-UnmatchedBatch {
    param(
        [Parameter(Mandatory = $true)]$Batch,
        [Parameter(Mandatory = $true)][string]$UnmatchedPath,
        [Parameter(Mandatory = $true)][ref]$UnmatchedIndex
    )

    if ([string]::IsNullOrWhiteSpace($Batch.Text)) {
        return
    }

    if (-not (Test-Path -LiteralPath $UnmatchedPath -PathType Container)) {
        New-Item -ItemType Directory -Path $UnmatchedPath | Out-Null
    }

    $fileName = "batch-{0:D4}.sql" -f $UnmatchedIndex.Value
    $UnmatchedIndex.Value++
    Write-SqlBatches -BatchesToWrite @($Batch) -Path (Join-Path $UnmatchedPath $fileName)
}

$inputFileFullPath = Get-FullPath -Path $InputFile
if (-not (Test-Path -LiteralPath $inputFileFullPath -PathType Leaf)) {
    throw "Input file not found: $inputFileFullPath"
}

$outputPathFull = Get-FullPath -Path $OutputPath
if (Test-Path -LiteralPath $outputPathFull) {
    if (-not $Overwrite) {
        throw "Output path already exists: $outputPathFull. Re-run with -Overwrite to replace generated split output."
    }

    Remove-GeneratedOutput -OutputPathFull $outputPathFull
} else {
    New-Item -ItemType Directory -Path $outputPathFull | Out-Null
}

$lines = @([System.IO.File]::ReadAllLines($inputFileFullPath, [System.Text.Encoding]::UTF8))
$batches = Split-IntoBatches -Lines $lines
$manifestPath = Join-Path $outputPathFull "split-manifest.tsv"
"ObjectKind`tSchema`tName`tFilePath`tSourceBatchStart`tSourceBatchEnd" | Set-Content -LiteralPath $manifestPath -Encoding UTF8

$counts = @{
    View = 0
    InlineTvf = 0
    ScalarFunction = 0
    MultiStatementTvf = 0
    UnknownFunction = 0
    Unmatched = 0
}

$pendingSetBatches = New-Object System.Collections.ArrayList
$usedPaths = @{}
$unmatchedIndex = 1
$unmatchedPath = Join-Path $outputPathFull "_Unmatched"

foreach ($batch in $batches) {
    if ([string]::IsNullOrWhiteSpace($batch.Text)) {
        continue
    }

    if (Test-SetOptionsBatch -BatchText $batch.Text) {
        $null = $pendingSetBatches.Add($batch)
        continue
    }

    $header = Get-ObjectHeader -BatchText $batch.Text -DefaultSchemaName $DefaultSchema
    if ($null -eq $header) {
        foreach ($pendingBatch in $pendingSetBatches) {
            Write-UnmatchedBatch -Batch $pendingBatch -UnmatchedPath $unmatchedPath -UnmatchedIndex ([ref]$unmatchedIndex)
            $counts["Unmatched"]++
        }

        $pendingSetBatches.Clear()
        Write-UnmatchedBatch -Batch $batch -UnmatchedPath $unmatchedPath -UnmatchedIndex ([ref]$unmatchedIndex)
        $counts["Unmatched"]++
        continue
    }

    $objectKind = Get-ObjectKind -Header $header -BatchText $batch.Text
    $manifestKind = Get-ManifestObjectKind -ObjectKind $objectKind
    $relativeDirectory = Get-ObjectOutputDirectory -ObjectKind $objectKind
    $directoryPath = Join-Path $outputPathFull $relativeDirectory
    if (-not (Test-Path -LiteralPath $directoryPath -PathType Container)) {
        New-Item -ItemType Directory -Path $directoryPath | Out-Null
    }

    $filePath = New-UniqueObjectFilePath -DirectoryPath $directoryPath -SchemaName $header.SchemaName -ObjectName $header.ObjectName -UsedPaths $usedPaths
    $batchesToWrite = New-Object System.Collections.ArrayList
    $sourceBatchStart = $batch.BatchNumber
    foreach ($setBatch in $pendingSetBatches) {
        if ($batchesToWrite.Count -eq 0) {
            $sourceBatchStart = $setBatch.BatchNumber
        }

        $null = $batchesToWrite.Add($setBatch)
    }

    $null = $batchesToWrite.Add($batch)
    $pendingSetBatches.Clear()
    Write-SqlBatches -BatchesToWrite $batchesToWrite.ToArray() -Path $filePath

    $counts[$objectKind]++
    Add-TsvRow -Path $manifestPath -Values @(
        $manifestKind,
        $header.SchemaName,
        $header.ObjectName,
        $filePath,
        $sourceBatchStart,
        $batch.BatchNumber
    )

    if ($VerboseSummary) {
        Write-Host ("{0}: {1}.{2} -> {3}" -f $manifestKind, $header.SchemaName, $header.ObjectName, $filePath)
    }
}

foreach ($pendingBatch in $pendingSetBatches) {
    Write-UnmatchedBatch -Batch $pendingBatch -UnmatchedPath $unmatchedPath -UnmatchedIndex ([ref]$unmatchedIndex)
    $counts["Unmatched"]++
}

Write-Host "Split completed."
Write-Host "  Input: $inputFileFullPath"
Write-Host "  Output: $outputPathFull"
Write-Host "  Views: $($counts["View"])"
Write-Host "  Inline TVFs: $($counts["InlineTvf"])"
Write-Host "  Scalar functions: $($counts["ScalarFunction"])"
Write-Host "  Multi-statement TVFs: $($counts["MultiStatementTvf"])"
Write-Host "  Unknown functions: $($counts["UnknownFunction"])"
Write-Host "  Unmatched batches: $($counts["Unmatched"])"
Write-Host "  Manifest: $manifestPath"
