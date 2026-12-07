Set-StrictMode -Version 2.0
$ErrorActionPreference = "Stop"
$script:DataQualityScriptRoot = Split-Path -Parent $PSCommandPath

function Write-DataQualityLine {
    param([Parameter(Mandatory = $true)][string]$Message)

    Write-Host ("[{0}] {1}" -f ([DateTime]::Now.ToString("HH:mm:ss")), $Message)
}

function Format-ElapsedShort {
    param([Parameter(Mandatory = $true)][TimeSpan]$Elapsed)

    if ($Elapsed.TotalHours -ge 1) {
        return "{0:hh\:mm\:ss}" -f $Elapsed
    }

    return "{0:mm\:ss}" -f $Elapsed
}

function Format-DataQualityOptionalValue {
    param([string]$Value)

    if ([string]::IsNullOrWhiteSpace($Value)) {
        return "<none>"
    }

    return $Value
}

function Get-EnvFlag {
    param([Parameter(Mandatory = $true)][string]$Name)

    $value = [Environment]::GetEnvironmentVariable($Name)
    if ([string]::IsNullOrWhiteSpace($value)) {
        return $null
    }

    switch ($value.Trim().ToLowerInvariant()) {
        "1" { return $true }
        "true" { return $true }
        "yes" { return $true }
        "on" { return $true }
        "0" { return $false }
        "false" { return $false }
        "no" { return $false }
        "off" { return $false }
        default { throw "Environment variable $Name must be one of 1/0, true/false, yes/no, or on/off. Actual value: '$value'." }
    }
}

function ConvertTo-SafeName {
    param([Parameter(Mandatory = $true)][string]$Value)

    $safe = [Regex]::Replace($Value, '[<>:"/\\|?*\x00-\x1F]', "_").Trim()
    $safe = $safe.TrimEnd([char[]]@(".", " "))
    if ([string]::IsNullOrWhiteSpace($safe)) {
        return "unnamed"
    }

    return $safe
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

function Format-CommandLine {
    param(
        [Parameter(Mandatory = $true)][string]$Executable,
        [Parameter(Mandatory = $true)][string[]]$Arguments
    )

    $parts = @($Executable)
    foreach ($argument in $Arguments) {
        if ($argument -match '\s|"' -or $argument.Length -eq 0) {
            $parts += ('"' + $argument.Replace('"', '\"') + '"')
        } else {
            $parts += $argument
        }
    }

    return ($parts -join " ")
}

function Invoke-LoggedCommand {
    param(
        [Parameter(Mandatory = $true)][string]$Executable,
        [Parameter(Mandatory = $true)][string[]]$Arguments,
        [Parameter(Mandatory = $true)][string]$LogFile,
        [Parameter(Mandatory = $true)][string]$WorkingDirectory
    )

    $logDirectory = Split-Path -Parent $LogFile
    if (-not (Test-Path -LiteralPath $logDirectory -PathType Container)) {
        New-Item -ItemType Directory -Path $logDirectory | Out-Null
    }

    $outputLines = @()
    $exitCode = 0
    $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
    Push-Location -LiteralPath $WorkingDirectory
    # Windows PowerShell can turn native stderr into terminating errors under Stop.
    # Capture the complete CLI output and use the native exit code instead.
    $ErrorActionPreference = "Continue"
    try {
        $outputLines = & $Executable @Arguments 2>&1 | ForEach-Object {
            $line = [string]$_
            Write-Host $line
            $line
        }
        if ($null -ne $global:LASTEXITCODE) {
            $exitCode = $global:LASTEXITCODE
        }
    } catch {
        $exitCode = 999
        $outputLines = @($_.Exception.ToString())
    } finally {
        Pop-Location
        $stopwatch.Stop()
    }

    $header = @(
        "Command: $(Format-CommandLine -Executable $Executable -Arguments $Arguments)",
        "WorkingDirectory: $WorkingDirectory",
        "ExitCode: $exitCode",
        "Elapsed: $($stopwatch.Elapsed)",
        ""
    )
    $header + $outputLines | Set-Content -LiteralPath $LogFile -Encoding UTF8

    return [PSCustomObject]@{
        ExitCode = $exitCode
        Output = $outputLines
        Elapsed = $stopwatch.Elapsed
    }
}

function Get-ErrorSummary {
    param([string[]]$Output)

    $detailPatterns = @(
        "Transform script .* already exists",
        "SQL import for .* does not allow",
        "Expected .* but found",
        "Unexpected .*",
        "Only .* supported",
        "Only .* wrappers are supported",
        "unsupported SQL",
        "Unsupported",
        "not supported",
        "does not support",
        "does not allow",
        "already exists",
        "line [0-9]+, column [0-9]+",
        "Error:",
        "SQL import failed",
        "Cannot parse sql-file"
    )

    $genericPatterns = @(
        "Cannot import SQL file",
        "Cannot continue",
        "sql-file import found unsupported SQL input shape"
    )

    $lines = @($Output | ForEach-Object { [string]$_ } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    foreach ($line in $lines) {
        $trimmed = $line.Trim()
        if ($trimmed.StartsWith("Next:", [System.StringComparison]::OrdinalIgnoreCase)) {
            continue
        }

        foreach ($pattern in $detailPatterns) {
            if ($trimmed -match $pattern) {
                if ($trimmed.Length -gt 300) {
                    return $trimmed.Substring(0, 300)
                }

                return $trimmed
            }
        }
    }

    foreach ($line in $lines) {
        $trimmed = $line.Trim()
        if ($trimmed.StartsWith("Next:", [System.StringComparison]::OrdinalIgnoreCase)) {
            continue
        }

        foreach ($pattern in $genericPatterns) {
            if ($trimmed -match $pattern) {
                if ($trimmed.Length -gt 300) {
                    return $trimmed.Substring(0, 300)
                }

                return $trimmed
            }
        }
    }

    foreach ($line in $Output) {
        $trimmed = $line.Trim()
        if ($trimmed.StartsWith("Next:", [System.StringComparison]::OrdinalIgnoreCase)) {
            continue
        }

        if ($trimmed.Length -gt 0) {
            if ($trimmed.Length -gt 300) {
                return $trimmed.Substring(0, 300)
            }

            return $trimmed
        }
    }

    for ($i = $Output.Count - 1; $i -ge 0; $i--) {
        $line = $Output[$i].Trim()
        if ($line.Length -gt 0 -and -not $line.StartsWith("Next:", [System.StringComparison]::OrdinalIgnoreCase)) {
            if ($line.Length -gt 300) {
                return $line.Substring(0, 300)
            }

            return $line
        }
    }

    return "No command output captured."
}

function Get-ObjectPropertyString {
    param(
        [object]$Object,
        [Parameter(Mandatory = $true)][string]$Name
    )

    if ($null -eq $Object) {
        return ""
    }

    $property = $Object.PSObject.Properties[$Name]
    if ($null -eq $property -or $null -eq $property.Value) {
        return ""
    }

    return [string]$property.Value
}

function Resolve-Executable {
    param([Parameter(Mandatory = $true)][string]$Name)

    $command = Get-Command $Name -ErrorAction SilentlyContinue
    if ($null -eq $command) {
        throw "Required executable '$Name' was not found on PATH. Use -MetaBinPath or META_BIN_PATH to point at the offline package bin folder."
    }

    return $command.Source
}

function Get-ExecutableVersionText {
    param([Parameter(Mandatory = $true)][string]$Executable)

    try {
        $versionOutput = & $Executable --version 2>&1 | Select-Object -First 1
        if ($LASTEXITCODE -eq 0 -and -not [string]::IsNullOrWhiteSpace($versionOutput)) {
            return [string]$versionOutput
        }
    } catch {
    }

    return ""
}

function Remove-GeneratedPath {
    param(
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string]$RelativePath
    )

    $target = [System.IO.Path]::GetFullPath((Join-Path $RootFull $RelativePath))
    if (-not $target.StartsWith($RootFull, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "Refusing to remove generated path outside root: $target"
    }

    if (Test-Path -LiteralPath $target) {
        Remove-Item -LiteralPath $target -Recurse -Force
    }
}

function Get-SqlFiles {
    param([Parameter(Mandatory = $true)][string]$Path)

    if (-not (Test-Path -LiteralPath $Path -PathType Container)) {
        return @()
    }

    return @(Get-ChildItem -LiteralPath $Path -Filter "*.sql" -File | Sort-Object FullName)
}

function New-LogFilePath {
    param(
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)][string]$Phase,
        [Parameter(Mandatory = $true)][string]$Database,
        [Parameter(Mandatory = $true)][string]$ObjectKind,
        [Parameter(Mandatory = $true)][string]$SourceName,
        [Parameter(Mandatory = $true)][ref]$Index
    )

    $fileName = "{0:D4}-{1}-{2}-{3}-{4}.log" -f $Index.Value, (ConvertTo-SafeName $Phase), (ConvertTo-SafeName $Database), (ConvertTo-SafeName $ObjectKind), (ConvertTo-SafeName $SourceName)
    $Index.Value++
    return Join-Path $LogsPath $fileName
}

function Write-SkipRows {
    param(
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string]$SkippedPath,
        [Parameter(Mandatory = $true)]$SkippedRecords,
        [Parameter(Mandatory = $true)][string]$Database
    )

    $skipSets = @(
        @{ Kind = "ScalarFunction"; Relative = "Functions\Scalar"; Reason = "Scalar UDF files are split and reported, but not imported into required corpus workspaces by default." },
        @{ Kind = "MultiStatementTvf"; Relative = "Functions\MultiStatementTvf"; Reason = "Multistatement TVFs are out of scope for the default TransformScript corpus import." },
        @{ Kind = "UnknownFunction"; Relative = "Functions\Unknown"; Reason = "Function wrapper type could not be classified as inline TVF, scalar UDF, or multistatement TVF." }
    )

    foreach ($skipSet in $skipSets) {
        $directory = Join-Path (Join-Path $RootFull $Database) $skipSet.Relative
        foreach ($file in (Get-SqlFiles -Path $directory)) {
            $row = [PSCustomObject]@{
                Timestamp = [DateTime]::Now.ToString("s")
                Phase = "FunctionSkip"
                Database = $Database
                ObjectKind = $skipSet.Kind
                Path = $file.FullName
                Reason = $skipSet.Reason
            }
            $null = $SkippedRecords.Add($row)
            Add-TsvRow -Path $SkippedPath -Values @($row.Timestamp, $row.Phase, $row.Database, $row.ObjectKind, $row.Path, $row.Reason)
        }
    }
}

function Get-DataQualityImportTargetSqlIdentifier {
    param(
        [Parameter(Mandatory = $true)][string]$ObjectKind,
        [Parameter(Mandatory = $true)][string]$BaseName,
        [string]$TargetPrefix,
        [Parameter(Mandatory = $true)][string]$Database
    )

    if ($ObjectKind -ne "View") {
        return $null
    }

    $system = Get-DataQualitySystemConfig -Database $Database
    # Match the schema-qualified view base name before adding a corpus system prefix.
    # Explicit mappings are ordered; only the first matching rule is applied.
    foreach ($mapping in $system.TargetMappings) {
        $match = $mapping.Regex.Match($BaseName)
        if (-not $match.Success) { continue }

        $targetBaseName = $mapping.Regex.Replace($BaseName, $mapping.Replacement, 1)
        if ([string]::IsNullOrWhiteSpace($targetBaseName)) {
            throw "Target mapping for system '$Database' produced an empty target for '$BaseName'."
        }
        return $TargetPrefix + $targetBaseName
    }

    $targetViewSuffix = $system.TargetViewSuffix
    if ([string]::IsNullOrWhiteSpace($targetViewSuffix)) { return $null }
    if (-not $BaseName.EndsWith($targetViewSuffix, [System.StringComparison]::OrdinalIgnoreCase)) {
        return $null
    }

    $targetBaseName = $BaseName.Substring(0, $BaseName.Length - $targetViewSuffix.Length)
    if ([string]::IsNullOrWhiteSpace($targetBaseName)) {
        return $null
    }

    return $TargetPrefix + $targetBaseName
}

function Invoke-ImportFiles {
    param(
        [Parameter(Mandatory = $true)][string]$Phase,
        [Parameter(Mandatory = $true)][string]$Database,
        [Parameter(Mandatory = $true)][string]$WorkspaceRelative,
        [string]$TargetPrefix,
        [hashtable]$TargetPrefixes,
        [Parameter(Mandatory = $true)]$FileSets,
        [Parameter(Mandatory = $true)][string]$MetaTransformScript,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)][string]$SuccessPath,
        [Parameter(Mandatory = $true)][string]$FailurePath,
        [Parameter(Mandatory = $true)]$AttemptRecords,
        [Parameter(Mandatory = $true)]$SuccessRecords,
        [Parameter(Mandatory = $true)]$FailureRecords,
        [Parameter(Mandatory = $true)][ref]$LogIndex
    )

    $workspaceFull = [System.IO.Path]::GetFullPath((Join-Path $RootFull $WorkspaceRelative))
    $workspaceCreated = Test-Path -LiteralPath $workspaceFull
    $successfulImports = 0
    $allFileSets = @()
    foreach ($fileSet in $FileSets) {
        $files = @(Get-SqlFiles -Path $fileSet.Path)
        $fileSetDatabase = $Database
        if ($fileSet -is [hashtable] -and $fileSet.ContainsKey("Database")) {
            $fileSetDatabase = $fileSet["Database"]
        } elseif ($fileSet.PSObject.Properties.Name -contains "Database") {
            $fileSetDatabase = $fileSet.Database
        }

        $allFileSets += [PSCustomObject]@{
            Database = $fileSetDatabase
            Kind = $fileSet.Kind
            Files = $files
        }
    }

    $totalFiles = @($allFileSets | ForEach-Object { $_.Files }).Count
    if ($totalFiles -eq 0) {
        Write-DataQualityLine ("{0} {1}: no View/InlineTvf files found for {2}" -f $Phase, $Database, $WorkspaceRelative)
        return [PSCustomObject]@{
            Workspace = $WorkspaceRelative
            Created = $workspaceCreated
            SuccessfulImports = $successfulImports
        }
    }

    Write-DataQualityLine ("{0} {1}: importing {2} file(s) into {3}" -f $Phase, $Database, $totalFiles, $WorkspaceRelative)

    $manifestLogFile = New-LogFilePath -LogsPath $LogsPath -Phase $Phase -Database $Database -ObjectKind "bulk" -SourceName "import" -Index $LogIndex
    $manifestPath = [System.IO.Path]::ChangeExtension($manifestLogFile, ".manifest.tsv")
    $reportPath = [System.IO.Path]::ChangeExtension($manifestLogFile, ".report.tsv")
    "Path`tTarget`tDatabase`tObjectKind" | Set-Content -LiteralPath $manifestPath -Encoding UTF8

    $metadataByPath = @{}
    $currentFile = 0
    foreach ($fileSet in $allFileSets) {
        foreach ($file in $fileSet.Files) {
            $currentFile++
            $recordDatabase = $fileSet.Database
            $effectivePrefix = $TargetPrefix
            if ($null -ne $TargetPrefixes -and $TargetPrefixes.ContainsKey($recordDatabase)) {
                $effectivePrefix = $TargetPrefixes[$recordDatabase]
            }
            $target = Get-DataQualityImportTargetSqlIdentifier -ObjectKind $fileSet.Kind -BaseName $file.BaseName -TargetPrefix $effectivePrefix -Database $recordDatabase
            $manifestTarget = if ($null -eq $target) { "" } else { $target }

            Add-TsvRow -Path $manifestPath -Values @($file.FullName, $manifestTarget, $recordDatabase, $fileSet.Kind)
            $metadataByPath[$file.FullName] = [PSCustomObject]@{
                Phase = $Phase
                Database = $recordDatabase
                ObjectKind = $fileSet.Kind
                Path = $file.FullName
                Target = $manifestTarget
                Workspace = $WorkspaceRelative
            }

            $attempt = [PSCustomObject]@{
                Phase = $Phase
                Database = $recordDatabase
                ObjectKind = $fileSet.Kind
                Path = $file.FullName
                Target = $manifestTarget
                Workspace = $WorkspaceRelative
            }
            $null = $AttemptRecords.Add($attempt)
        }
    }

    $arguments = @("from", "sql-files", "--manifest", $manifestPath, "--report", $reportPath, "--verbose")
    if ($workspaceCreated) {
        throw "Output workspace already exists: $workspaceFull. Clean generated workspaces before importing."
    }
    $arguments += @("--output-xml", $WorkspaceRelative)

    Write-DataQualityLine ("{0} {1}: bulk import command starting." -f $Phase, $Database)
    $result = Invoke-LoggedCommand -Executable $MetaTransformScript -Arguments $arguments -LogFile $manifestLogFile -WorkingDirectory $RootFull
    $workspaceCreated = Test-Path -LiteralPath $workspaceFull

    if (Test-Path -LiteralPath $reportPath -PathType Leaf) {
        $reportRows = Import-Csv -LiteralPath $reportPath -Delimiter "`t"
        foreach ($reportRow in $reportRows) {
            $metadata = $metadataByPath[$reportRow.Path]
            if ($null -eq $metadata) {
                $metadata = [PSCustomObject]@{
                    Phase = $Phase
                    Database = $Database
                    ObjectKind = "Unknown"
                    Path = $reportRow.Path
                    Target = $reportRow.Target
                    Workspace = $WorkspaceRelative
                }
            }

            if ($reportRow.Status -eq "Success") {
                $successfulImports++
                $row = [PSCustomObject]@{
                    Timestamp = [DateTime]::Now.ToString("s")
                    Phase = $metadata.Phase
                    Database = $metadata.Database
                    ObjectKind = $metadata.ObjectKind
                    Path = $metadata.Path
                    Target = $metadata.Target
                    Workspace = $metadata.Workspace
                    LogFile = $manifestLogFile
                }
                $null = $SuccessRecords.Add($row)
                Add-TsvRow -Path $SuccessPath -Values @($row.Timestamp, $row.Phase, $row.Database, $row.ObjectKind, $row.Path, $row.Target, $row.Workspace, $row.LogFile)
            } elseif ($reportRow.Status -eq "Failure") {
                $failureKind = Get-ObjectPropertyString -Object $reportRow -Name "FailureKind"
                $line = Get-ObjectPropertyString -Object $reportRow -Name "Line"
                $column = Get-ObjectPropertyString -Object $reportRow -Name "Column"
                $reportSummary = Get-ObjectPropertyString -Object $reportRow -Name "ErrorSummary"
                $reportMessage = Get-ObjectPropertyString -Object $reportRow -Name "Message"
                $summary = if (-not [string]::IsNullOrWhiteSpace($reportSummary)) {
                    $reportSummary
                } elseif (-not [string]::IsNullOrWhiteSpace($reportMessage)) {
                    Get-ErrorSummary -Output @($reportMessage)
                } else {
                    Get-ErrorSummary -Output $result.Output
                }
                $row = [PSCustomObject]@{
                    Timestamp = [DateTime]::Now.ToString("s")
                    Phase = $metadata.Phase
                    Database = $metadata.Database
                    ObjectKind = $metadata.ObjectKind
                    Path = $metadata.Path
                    Target = $metadata.Target
                    Workspace = $metadata.Workspace
                    ExitCode = $result.ExitCode
                    FailureKind = $failureKind
                    ErrorSummary = $summary
                    Line = $line
                    Column = $column
                    LogFile = $manifestLogFile
                }
                $null = $FailureRecords.Add($row)
                Add-TsvRow -Path $FailurePath -Values @($row.Timestamp, $row.Phase, $row.Database, $row.ObjectKind, $row.Path, $row.Target, $row.Workspace, $row.ExitCode, $row.FailureKind, $row.ErrorSummary, $row.Line, $row.Column, $row.LogFile)
            }
        }
    } elseif ($result.ExitCode -ne 0) {
        $summary = Get-ErrorSummary -Output $result.Output
        foreach ($metadata in $metadataByPath.Values) {
            $row = [PSCustomObject]@{
                Timestamp = [DateTime]::Now.ToString("s")
                Phase = $metadata.Phase
                Database = $metadata.Database
                ObjectKind = $metadata.ObjectKind
                Path = $metadata.Path
                Target = $metadata.Target
                Workspace = $metadata.Workspace
                ExitCode = $result.ExitCode
                FailureKind = "CommandFailed"
                ErrorSummary = $summary
                Line = ""
                Column = ""
                LogFile = $manifestLogFile
            }
            $null = $FailureRecords.Add($row)
            Add-TsvRow -Path $FailurePath -Values @($row.Timestamp, $row.Phase, $row.Database, $row.ObjectKind, $row.Path, $row.Target, $row.Workspace, $row.ExitCode, $row.FailureKind, $row.ErrorSummary, $row.Line, $row.Column, $row.LogFile)
        }
    }

    # The current CLI writes a new workspace only when every file in that
    # invocation succeeds. Preserve the original report and replay its successful
    # subset once, so partial corpus analysis remains possible.
    if (-not (Test-Path -LiteralPath (Join-Path $workspaceFull "workspace.meta") -PathType Leaf) -and $result.ExitCode -ne 0 -and $successfulImports -gt 0) {
        if (Test-Path -LiteralPath $workspaceFull) {
            throw "Incomplete output workspace exists: $workspaceFull. Inspect $manifestLogFile."
        }
        $retryManifest = [System.IO.Path]::ChangeExtension($manifestLogFile, ".successful.manifest.tsv")
        $retryReport = [System.IO.Path]::ChangeExtension($manifestLogFile, ".successful.report.tsv")
        $retryLog = [System.IO.Path]::ChangeExtension($manifestLogFile, ".successful.log")
        "Path`tTarget`tDatabase`tObjectKind" | Set-Content -LiteralPath $retryManifest -Encoding UTF8
        foreach ($reportRow in @($reportRows | Where-Object { $_.Status -eq "Success" })) {
            $metadata = $metadataByPath[$reportRow.Path]
            if ($null -eq $metadata) { throw "Unexpected path in import report: $($reportRow.Path)" }
            Add-TsvRow -Path $retryManifest -Values @($metadata.Path, $metadata.Target, $metadata.Database, $metadata.ObjectKind)
        }
        $retry = Invoke-LoggedCommand -Executable $MetaTransformScript -Arguments @("from", "sql-files", "--manifest", $retryManifest, "--report", $retryReport, "--verbose", "--output-xml", $WorkspaceRelative) -LogFile $retryLog -WorkingDirectory $RootFull
        if ($retry.ExitCode -ne 0) { throw "Successful-subset import failed. See $retryLog" }
    }
    $workspaceCreated = Test-Path -LiteralPath (Join-Path $workspaceFull "workspace.meta") -PathType Leaf
    if ($successfulImports -gt 0 -and -not $workspaceCreated) {
        throw "Import reported successes but produced no workspace. See $manifestLogFile"
    }
    if ($result.ExitCode -eq 0 -and ($successfulImports -ne $totalFiles -or -not $workspaceCreated)) {
        throw "Import returned success without a complete report and workspace. See $manifestLogFile"
    }
    if ($result.ExitCode -ne 0 -and ($successfulImports -eq $totalFiles -or -not (Test-Path -LiteralPath $reportPath -PathType Leaf))) {
        throw "Import command failed. See $manifestLogFile"
    }

    Write-DataQualityLine ("{0} {1}: completed with {2} success(es), {3} failure(s)" -f $Phase, $Database, $successfulImports, ($totalFiles - $successfulImports))

    return [PSCustomObject]@{
        Workspace = $WorkspaceRelative
        Created = $workspaceCreated
        SuccessfulImports = $successfulImports
    }
}

function Get-SplitCountsText {
    param(
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string[]]$Databases
    )

    $lines = New-Object System.Collections.ArrayList
    foreach ($database in $Databases) {
        $manifestPath = Join-Path (Join-Path $RootFull $database) "split-manifest.tsv"
        if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) {
            $null = $lines.Add("${database}: split manifest not found")
            continue
        }

        $rows = @(Import-Csv -LiteralPath $manifestPath -Delimiter "`t")
        $groups = @($rows | Group-Object ObjectKind | Sort-Object Name)
        if ($groups.Count -eq 0) {
            $null = $lines.Add("${database}: no split objects")
            continue
        }

        foreach ($group in $groups) {
            $null = $lines.Add(("{0} {1}: {2}" -f $database, $group.Name, $group.Count))
        }
    }

    return ,$lines.ToArray()
}

function Invoke-PhaseCommand {
    param(
        [Parameter(Mandatory = $true)][string]$Phase,
        [Parameter(Mandatory = $true)][string]$Executable,
        [Parameter(Mandatory = $true)][string[]]$Arguments,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)][ref]$LogIndex,
        [Parameter(Mandatory = $true)]$PhaseFailureRecords
    )

    $logFile = New-LogFilePath -LogsPath $LogsPath -Phase $Phase -Database "phase" -ObjectKind "command" -SourceName $Arguments[0] -Index $LogIndex
    Write-DataQualityLine ("{0}: running {1}" -f $Phase, (Format-CommandLine -Executable $Executable -Arguments $Arguments))
    $result = Invoke-LoggedCommand -Executable $Executable -Arguments $Arguments -LogFile $logFile -WorkingDirectory $RootFull
    if ($result.ExitCode -ne 0) {
        $null = $PhaseFailureRecords.Add([PSCustomObject]@{
            Phase = $Phase
            ExitCode = $result.ExitCode
            Summary = Get-ErrorSummary -Output $result.Output
            LogFile = $logFile
        })
        Write-DataQualityLine ("{0}: failed in {1} - {2}" -f $Phase, (Format-ElapsedShort -Elapsed $result.Elapsed), (Get-ErrorSummary -Output $result.Output))
    } else {
        Write-DataQualityLine ("{0}: ok in {1}" -f $Phase, (Format-ElapsedShort -Elapsed $result.Elapsed))
    }

    return $result
}

# Each key identifies a local workspace and export, not a predefined database role.
function Get-DataQualitySystemConfig {
    param([Parameter(Mandatory = $true)][string]$Database)
    return $script:DataQualitySystems[$Database]
}

function Get-DataQualityTransformDatabases {
    foreach ($name in $script:DataQualitySystems.Keys) {
        if ($script:DataQualitySystems[$name].ImportTransforms) { $name }
    }
}

function Get-DataQualitySchemaDatabases {
    foreach ($name in $script:DataQualitySystems.Keys) { $name }
}

function Get-DataQualityDatabases {
    foreach ($name in $script:DataQualitySystems.Keys) {
        if ($script:DataQualitySystems[$name].GenerateDataQuality) { $name }
    }
}

function Get-DataQualityDatabases {
    Get-DataQualityTransformDatabases
}

function Test-DataQualityOptionalTransformDatabase {
    param([Parameter(Mandatory = $true)][string]$Database)
    return (Get-DataQualitySystemConfig -Database $Database).AllowEmptyTransforms
}

function Get-DataQualityRawInputs {
    $raw = @{}
    foreach ($name in (Get-DataQualityTransformDatabases)) { $raw[$name] = "$name-Views.txt" }
    return $raw
}

function Get-DataQualityConnectionEnvName {
    param([Parameter(Mandatory = $true)][string]$Database)
    return "META_DQ_SQL_$Database"
}

function Get-DataQualitySystemNameForTarget {
    param(
        [Parameter(Mandatory = $true)]$SystemNames,
        [Parameter(Mandatory = $true)][string]$Database
    )

    $value = $SystemNames[$Database]
    if ([string]::IsNullOrWhiteSpace($value)) {
        return $Database
    }

    return $value
}

function Assert-DataQualitySystemNames {
    param(
        [Parameter(Mandatory = $true)]$SystemNames,
        [Parameter(Mandatory = $true)][string]$Reason
    )

    $missing = @()
    foreach ($database in (Get-DataQualitySchemaDatabases)) {
        if ([string]::IsNullOrWhiteSpace($SystemNames[$database])) {
            $missing += $database
        }
    }

    if ($missing.Count -gt 0) {
        throw ("{0} requires explicit database/system names. Set SystemName for each entry in Systems in data-quality-settings.ps1. Missing: {1}." -f $Reason, ($missing -join ", "))
    }
}

function Assert-DataQualitySqlConnections {
    param([Parameter(Mandatory = $true)]$SqlConnections)

    $missing = @()
    foreach ($database in (Get-DataQualitySchemaDatabases)) {
        if ([string]::IsNullOrWhiteSpace($SqlConnections[$database])) {
            $missing += $database
        }
    }

    if ($missing.Count -gt 0) {
        throw ("Schema extraction requires explicit SQL connection strings. Set ConnectionString or ConnectionEnv for each system in data-quality-settings.ps1. Missing: {0}." -f ($missing -join ", "))
    }
}

function Assert-DataQualityDeploymentConnections {
    param([Parameter(Mandatory = $true)]$SqlConnections)

    $missing = @()
    foreach ($database in (Get-DataQualityDatabases)) {
        if ([string]::IsNullOrWhiteSpace($SqlConnections[$database])) {
            $missing += $database
        }
    }

    if ($missing.Count -gt 0) {
        throw ("DataQuality deployment requires SQL connection strings for the DQ source databases. Set ConnectionString or ConnectionEnv for each system with GenerateDataQuality enabled. Missing: {0}." -f ($missing -join ", "))
    }
}

function Set-DataQualitySqlConnectionEnvironment {
    param([Parameter(Mandatory = $true)]$SqlConnections)

    foreach ($database in (Get-DataQualitySchemaDatabases)) {
        [Environment]::SetEnvironmentVariable((Get-DataQualityConnectionEnvName -Database $database), $SqlConnections[$database], "Process")
    }
}

function Write-DataQualitySummary {
    param(
        [Parameter(Mandatory = $true)][DateTime]$StartTime,
        [Parameter(Mandatory = $true)][DateTime]$EndTime,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string]$SummaryPath,
        [Parameter(Mandatory = $true)][string[]]$Databases,
        [Parameter(Mandatory = $true)]$ExecutableReports,
        [Parameter(Mandatory = $true)]$AttemptRecords,
        [Parameter(Mandatory = $true)]$SuccessRecords,
        [Parameter(Mandatory = $true)]$FailureRecords,
        [Parameter(Mandatory = $true)]$SkippedRecords,
        [Parameter(Mandatory = $true)]$PhaseFailureRecords,
        [Parameter(Mandatory = $true)][string]$FinalStatus
    )

    $summaryLines = New-Object System.Collections.ArrayList
    $null = $summaryLines.Add("Start time: $($StartTime.ToString("s"))")
    $null = $summaryLines.Add("End time: $($EndTime.ToString("s"))")
    $null = $summaryLines.Add("Root folder: $RootFull")
    $null = $summaryLines.Add("")
    $null = $summaryLines.Add("Executables:")
    if ($ExecutableReports.Count -eq 0) {
        $null = $summaryLines.Add("  None resolved.")
    } else {
        foreach ($exe in $ExecutableReports) {
            $version = $exe.Version
            if ([string]::IsNullOrWhiteSpace($version)) { $version = "version unavailable" }
            $null = $summaryLines.Add("  $($exe.Name): $($exe.Path) ($version)")
        }
    }

    $null = $summaryLines.Add("")
    $null = $summaryLines.Add("Split counts:")
    foreach ($line in (Get-SplitCountsText -RootFull $RootFull -Databases $Databases)) {
        $null = $summaryLines.Add("  $line")
    }

    $null = $summaryLines.Add("")
    $null = $summaryLines.Add("Attempted counts:")
    foreach ($group in ($AttemptRecords | Group-Object Phase, Database, ObjectKind | Sort-Object Name)) {
        $null = $summaryLines.Add("  $($group.Name): $($group.Count)")
    }

    $null = $summaryLines.Add("")
    $null = $summaryLines.Add("Success count: $($SuccessRecords.Count)")
    $null = $summaryLines.Add("Failure count: $($FailureRecords.Count)")
    $null = $summaryLines.Add("Skipped count: $($SkippedRecords.Count)")

    if ($FailureRecords.Count -gt 0) {
        $null = $summaryLines.Add("")
        $null = $summaryLines.Add("Failed files:")
        foreach ($failure in $FailureRecords) {
            $null = $summaryLines.Add("  [$($failure.Phase)] $($failure.Database) $($failure.ObjectKind) $($failure.Path)")
            $location = ""
            if (-not [string]::IsNullOrWhiteSpace($failure.Line)) {
                $location = " line $($failure.Line)"
                if (-not [string]::IsNullOrWhiteSpace($failure.Column)) {
                    $location += ", column $($failure.Column)"
                }
            }
            $null = $summaryLines.Add("    [$($failure.FailureKind)]$location $($failure.ErrorSummary)")
        }

        $null = $summaryLines.Add("")
        $null = $summaryLines.Add("Top repeated failure groups:")
        foreach ($group in ($FailureRecords | Group-Object FailureKind, ErrorSummary | Sort-Object Count -Descending | Select-Object -First 10)) {
            $representative = $group.Group[0]
            $null = $summaryLines.Add("  $($group.Count)x [$($representative.FailureKind)] $($representative.ErrorSummary)")
        }
    }

    if ($PhaseFailureRecords.Count -gt 0) {
        $null = $summaryLines.Add("")
        $null = $summaryLines.Add("Optional phase failures:")
        foreach ($failure in $PhaseFailureRecords) {
            $null = $summaryLines.Add("  [$($failure.Phase)] exit $($failure.ExitCode): $($failure.Summary)")
            $null = $summaryLines.Add("    $($failure.LogFile)")
        }
    }

    $null = $summaryLines.Add("")
    $null = $summaryLines.Add("Final status: $FinalStatus")
    $summaryLines | Set-Content -LiteralPath $SummaryPath -Encoding UTF8
}

function Get-DataQualitySettings {
    param([Parameter(Mandatory = $true)][string]$RootFull, [switch]$RequireEnvironmentConnections)

    $settingsPath = Join-Path $RootFull "data-quality-settings.ps1"
    if (-not (Test-Path -LiteralPath $settingsPath -PathType Leaf)) {
        throw "Missing $settingsPath. Copy data-quality-settings.example.ps1 and configure Systems."
    }
    $loaded = & $settingsPath
    if ($loaded -isnot [System.Collections.IDictionary] -or -not $loaded.Contains("Systems") -or $loaded.Systems -isnot [System.Collections.IDictionary] -or $loaded.Systems.Count -eq 0) {
        throw "data-quality-settings.ps1 must return a hashtable with a nonempty Systems dictionary. See data-quality-settings.example.ps1."
    }
    foreach ($property in $loaded.Keys) {
        if ($property -notin @("Systems", "MetaBinPath", "DqDeployTimeoutSeconds")) { throw "Unknown data-quality setting '$property'." }
    }

    $systems = [ordered]@{}
    $systemNames = @{}
    $defaultSchemas = @{}
    $sqlConnections = @{}
    $reserved = @("Corpus", "TransformWS", "SchemaWS", "BindingWS", "DataQualityWS", "TestRuns", "Tests", "Rules")
    $allowed = @("SystemName", "ExpectedDatabase", "ConnectionString", "ConnectionEnv", "DefaultSchema", "ImportTransforms", "AllowEmptyTransforms", "SourceSystems", "TargetViewSuffix", "TargetMappings", "IgnoreTargetColumnsIfPresent", "GenerateDataQuality")
    foreach ($key in $loaded.Systems.Keys) {
        $name = [string]$key
        if ($name -notmatch '\A[A-Za-z][A-Za-z0-9_-]*\z' -or $name -in $reserved -or $name -match '\A(?:CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])\z' -or $systems.Contains($name)) {
            throw "Invalid, duplicate or reserved system key: $name"
        }
        $entry = $loaded.Systems[$key]
        if ($entry -isnot [System.Collections.IDictionary]) {
            throw "System $name must be a hashtable."
        }
        foreach ($property in $entry.Keys) {
            if ($property -notin $allowed) { throw "Unknown setting '$property' for system $name." }
        }
        foreach ($flag in @("ImportTransforms", "AllowEmptyTransforms", "GenerateDataQuality")) {
            if ($entry.Contains($flag) -and $entry[$flag] -isnot [bool]) {
                throw "$name.$flag must be a Boolean."
            }
        }
        $import = if ($entry.Contains("ImportTransforms")) { $entry.ImportTransforms } else { $true }
        $optional = if ($entry.Contains("AllowEmptyTransforms")) { $entry.AllowEmptyTransforms } else { $false }
        $dq = if ($entry.Contains("GenerateDataQuality")) { $entry.GenerateDataQuality } else { $false }
        if ($dq -and -not $import) { throw "System $name cannot generate DataQuality without importing transforms." }
        $systemName = if ($entry.Contains("SystemName")) { [string]$entry.SystemName } else { $name }
        if ([string]::IsNullOrWhiteSpace($systemName) -or $systemName -in @($systemNames.Values)) {
            throw "Missing or duplicate SystemName for $name."
        }
        if ($entry.Contains("ExpectedDatabase") -and ($entry.ExpectedDatabase -isnot [string] -or
            [string]::IsNullOrWhiteSpace($entry.ExpectedDatabase) -or $entry.ExpectedDatabase.Length -gt 128)) {
            throw "$name.ExpectedDatabase must be a SQL Server database name of 1 to 128 characters."
        }
        $defaultSchema = if ($entry.Contains("DefaultSchema")) { [string]$entry.DefaultSchema } else { "dbo" }
        $connectionString = [string]$entry["ConnectionString"]
        $connectionEnv = [string]$entry["ConnectionEnv"]
        if ($RequireEnvironmentConnections -and $entry.Contains("ConnectionString")) {
            throw "Use ConnectionEnv for $name before copying settings into the application repository."
        }
        if ($connectionString -and $connectionEnv) { throw "Configure either ConnectionString or ConnectionEnv for $name, not both." }
        if ($connectionEnv) {
            if ($connectionEnv -like "META_DQ_SQL_*") { throw "The META_DQ_SQL_ prefix is reserved for internal CLI connections." }
            $connectionString = [Environment]::GetEnvironmentVariable($connectionEnv)
        }
        $sources = @($name)
        if ($entry.Contains("SourceSystems")) {
            foreach ($source in @($entry.SourceSystems)) {
                if ([string]::IsNullOrWhiteSpace([string]$source)) { throw "Empty SourceSystems entry for $name." }
                if ($source -notin $sources) { $sources += [string]$source }
            }
        }
        $ignores = @()
        if ($entry.Contains("IgnoreTargetColumnsIfPresent")) {
            $ignores = @($entry.IgnoreTargetColumnsIfPresent | ForEach-Object { [string]$_ } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
        }
        $targetMappings = @()
        if ($entry.Contains("TargetMappings")) {
            if ($entry.Contains("TargetViewSuffix")) {
                throw "Configure either TargetMappings or TargetViewSuffix for system '$name', not both."
            }
            if ($entry.TargetMappings -isnot [System.Array]) {
                throw "$name.TargetMappings must be an ordered array of Pattern/Replacement dictionaries."
            }
            foreach ($mapping in $entry.TargetMappings) {
                if ($mapping -isnot [System.Collections.IDictionary] -or -not $mapping.Contains("Pattern") -or -not $mapping.Contains("Replacement") -or $mapping.Pattern -isnot [string] -or [string]::IsNullOrWhiteSpace($mapping.Pattern) -or $mapping.Replacement -isnot [string]) {
                    throw "Each $name.TargetMappings entry requires a nonempty string Pattern and a string Replacement."
                }
                foreach ($property in $mapping.Keys) {
                    if ($property -notin @("Pattern", "Replacement")) {
                        throw "Unknown target mapping property '$property' for system '$name'."
                    }
                }
                try {
                    $regexOptions = [System.Text.RegularExpressions.RegexOptions]::IgnoreCase -bor [System.Text.RegularExpressions.RegexOptions]::CultureInvariant
                    $regex = [regex]::new($mapping.Pattern, $regexOptions, [TimeSpan]::FromSeconds(2))
                } catch {
                    throw "Invalid target mapping regex '$($mapping.Pattern)' for system '$name': $($_.Exception.Message)"
                }
                $targetMappings += @{
                    Regex = $regex
                    Replacement = $mapping.Replacement
                }
            }
        }
        $systems[$name] = @{
            SystemName = $systemName
            ExpectedDatabase = [string]$entry["ExpectedDatabase"]
            DefaultSchema = $defaultSchema
            ImportTransforms = $import
            AllowEmptyTransforms = $optional
            SourceSystems = $sources
            TargetViewSuffix = [string]$entry["TargetViewSuffix"]
            TargetMappings = $targetMappings
            IgnoreTargetColumnsIfPresent = $ignores
            GenerateDataQuality = $dq
        }
        $systemNames[$name] = $systemName
        $defaultSchemas[$name] = $defaultSchema
        $sqlConnections[$name] = $connectionString
    }

    foreach ($name in $systems.Keys) {
        foreach ($source in $systems[$name].SourceSystems) {
            if (-not $systems.Contains($source)) { throw "Unknown source system '$source' referenced by '$name'." }
        }
    }
    if (@($systems.Keys | Where-Object { $systems[$_].ImportTransforms }).Count -eq 0) {
        throw "At least one system must import transforms."
    }

    $metaBin = [Environment]::GetEnvironmentVariable("META_DQ_INSTALLED_BIN")
    if (-not $metaBin) { $metaBin = [string]$loaded["MetaBinPath"] }
    if (-not $metaBin) { $metaBin = [Environment]::GetEnvironmentVariable("META_BIN_PATH") }
    $timeout = 120
    if ($loaded.Contains("DqDeployTimeoutSeconds")) {
        if (-not [int]::TryParse([string]$loaded.DqDeployTimeoutSeconds, [ref]$timeout) -or $timeout -lt 0) {
            throw "DqDeployTimeoutSeconds must be a non-negative integer."
        }
    }

    $script:DataQualitySystems = $systems
    return [PSCustomObject]@{
        SettingsPath = $settingsPath
        Systems = $systems
        MetaBinPath = $metaBin
        SystemNames = $systemNames
        DefaultSchemaNames = $defaultSchemas
        SqlConnections = $sqlConnections
        DqDeployTimeoutSeconds = $timeout
    }
}

function Initialize-DataQualityToolPath {
    param([Parameter(Mandatory = $true)]$Settings)

    if ([string]::IsNullOrWhiteSpace($Settings.MetaBinPath)) {
        return
    }

    $metaBinFull = [System.IO.Path]::GetFullPath($Settings.MetaBinPath)
    if (-not (Test-Path -LiteralPath $metaBinFull -PathType Container)) {
        throw "MetaBinPath folder not found: $metaBinFull"
    }

    $env:PATH = $metaBinFull + [System.IO.Path]::PathSeparator + $env:PATH
}

function New-DataQualityRunContext {
    param(
        [Parameter(Mandatory = $true)][string]$RootFull,
        [string]$RunName
    )

    $timestamp = [DateTime]::Now.ToString("yyyyMMdd-HHmmss")
    $runFolderName = $timestamp
    if (-not [string]::IsNullOrWhiteSpace($RunName)) {
        $runFolderName += "_" + (ConvertTo-SafeName -Value $RunName)
    }

    $testRunsPath = Join-Path $RootFull "TestRuns"
    $runPath = Join-Path $testRunsPath $runFolderName
    $logsPath = Join-Path $runPath "logs"
    New-Item -ItemType Directory -Path $logsPath -Force | Out-Null

    $successPath = Join-Path $runPath "import-successes.tsv"
    $failurePath = Join-Path $runPath "import-failures.tsv"
    $skippedPath = Join-Path $runPath "import-skipped.tsv"
    $summaryPath = Join-Path $runPath "import-summary.txt"
    $splitSummaryPath = Join-Path $runPath "split-summary.txt"

    "Timestamp`tPhase`tDatabase`tObjectKind`tPath`tTarget`tWorkspace`tLogFile" | Set-Content -LiteralPath $successPath -Encoding UTF8
    "Timestamp`tPhase`tDatabase`tObjectKind`tPath`tTarget`tWorkspace`tExitCode`tFailureKind`tErrorSummary`tLine`tColumn`tLogFile" | Set-Content -LiteralPath $failurePath -Encoding UTF8
    "Timestamp`tPhase`tDatabase`tObjectKind`tPath`tReason" | Set-Content -LiteralPath $skippedPath -Encoding UTF8

    return [PSCustomObject]@{
        RunPath = $runPath
        LogsPath = $logsPath
        SuccessPath = $successPath
        FailurePath = $failurePath
        SkippedPath = $skippedPath
        SummaryPath = $summaryPath
        SplitSummaryPath = $splitSummaryPath
        AttemptRecords = New-Object System.Collections.ArrayList
        SuccessRecords = New-Object System.Collections.ArrayList
        FailureRecords = New-Object System.Collections.ArrayList
        SkippedRecords = New-Object System.Collections.ArrayList
        PhaseFailureRecords = New-Object System.Collections.ArrayList
        ExecutableReports = New-Object System.Collections.ArrayList
        WorkspaceResults = New-Object System.Collections.ArrayList
    }
}

function Complete-DataQualityStepRun {
    param(
        [Parameter(Mandatory = $true)]$Context,
        [Parameter(Mandatory = $true)][DateTime]$StartTime,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string[]]$Databases,
        [Parameter(Mandatory = $true)][string]$FinalStatus
    )

    Write-DataQualitySummary `
        -StartTime $StartTime `
        -EndTime ([DateTime]::Now) `
        -RootFull $RootFull `
        -SummaryPath $Context.SummaryPath `
        -Databases $Databases `
        -ExecutableReports $Context.ExecutableReports `
        -AttemptRecords $Context.AttemptRecords `
        -SuccessRecords $Context.SuccessRecords `
        -FailureRecords $Context.FailureRecords `
        -SkippedRecords $Context.SkippedRecords `
        -PhaseFailureRecords $Context.PhaseFailureRecords `
        -FinalStatus $FinalStatus

    Write-Host ""
    Write-Host "Application reports written to $($Context.RunPath)"
    Write-Host "Final status: $FinalStatus"
}

function Get-LatestRequiredCorpusFailures {
    param([Parameter(Mandatory = $true)][string]$RootFull)

    $testRunsPath = Join-Path $RootFull "TestRuns"
    if (-not (Test-Path -LiteralPath $testRunsPath -PathType Container)) {
        throw "Run step 2 before generating DataQuality."
    }

    $latestImport = $null
    foreach ($run in @(Get-ChildItem -LiteralPath $testRunsPath -Directory | Sort-Object Name -Descending)) {
        $summaryPath = Join-Path $run.FullName "import-summary.txt"
        if (-not (Test-Path -LiteralPath $summaryPath -PathType Leaf)) { continue }
        $summary = Get-Content -LiteralPath $summaryPath -Raw
        if ($summary -match '(?m)^Final status: STEP 2 (?:PASSED|FAILED):') {
            $latestImport = $run
            if ($summary -notmatch '(?m)^Final status: STEP 2 PASSED:') {
                throw "Latest step 2 did not complete cleanly. Inspect $summaryPath before generating DataQuality."
            }
            break
        }
    }
    if ($null -eq $latestImport) {
        throw "No completed step 2 report found. Run step 2 before generating DataQuality."
    }

    $failurePath = Join-Path $latestImport.FullName "import-failures.tsv"
    if (-not (Test-Path -LiteralPath $failurePath -PathType Leaf)) {
        throw "Step 2 failure report is missing: $failurePath"
    }
    return @(Import-Csv -LiteralPath $failurePath -Delimiter ([char]9) | Where-Object { $_.Phase -eq "CorpusImport" -and ($_.ObjectKind -eq "View" -or $_.ObjectKind -eq "InlineTvf") })
}

function Invoke-StepSplitSqlObjects {
    param(
        [Parameter(Mandatory = $true)][bool]$SkipSplitEffective,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string[]]$Databases,
        [Parameter(Mandatory = $true)]$RawInputs,
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)][string]$SplitSummaryPath,
        [Parameter(Mandatory = $true)][ref]$LogIndex
    )

    if (-not $SkipSplitEffective) {
        $splitScript = Join-Path $script:DataQualityScriptRoot "split-sql-objects.ps1"
        if (-not (Test-Path -LiteralPath $splitScript -PathType Leaf)) {
            throw "Missing required splitter: $splitScript"
        }

        foreach ($database in $Databases) {
            $inputPath = Join-Path $RootFull $RawInputs[$database]
            if (-not (Test-Path -LiteralPath $inputPath -PathType Leaf)) {
                if (Test-DataQualityOptionalTransformDatabase -Database $database) {
                    foreach ($generated in @("Views", "Tvf", "Functions", "_Unmatched", "split-manifest.tsv")) {
                        Remove-GeneratedPath -RootFull $RootFull -RelativePath (Join-Path $database $generated)
                    }
                    Write-DataQualityLine ("Split {0}: optional raw input not found; skipping transform split." -f $database)
                    Add-Content -LiteralPath $SplitSummaryPath -Value "[$database] optional raw input not found; transform split skipped." -Encoding UTF8
                    Add-Content -LiteralPath $SplitSummaryPath -Value "" -Encoding UTF8
                    continue
                }

                throw "Missing required raw input for ${database}: $inputPath"
            }

            $logFile = New-LogFilePath -LogsPath $LogsPath -Phase "Split" -Database $database -ObjectKind "raw" -SourceName $RawInputs[$database] -Index $LogIndex
            $arguments = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $splitScript, "-InputFile", $inputPath, "-OutputPath", (Join-Path $RootFull $database), "-Overwrite")
            Write-DataQualityLine ("Split {0}: {1}" -f $database, $RawInputs[$database])
            $result = Invoke-LoggedCommand -Executable "powershell" -Arguments $arguments -LogFile $logFile -WorkingDirectory $RootFull
            Add-Content -LiteralPath $SplitSummaryPath -Value "[$database] $($RawInputs[$database]) -> $database" -Encoding UTF8
            Add-Content -LiteralPath $SplitSummaryPath -Value ($result.Output -join [Environment]::NewLine) -Encoding UTF8
            Add-Content -LiteralPath $SplitSummaryPath -Value "" -Encoding UTF8
            if ($result.ExitCode -ne 0) {
                Write-DataQualityLine ("Split {0}: failed in {1}" -f $database, (Format-ElapsedShort -Elapsed $result.Elapsed))
                throw "Split failed for $database. See $logFile"
            }
            Write-DataQualityLine ("Split {0}: ok in {1}" -f $database, (Format-ElapsedShort -Elapsed $result.Elapsed))
        }
    } else {
        "Split skipped. Existing split folders are being reused and may be stale." | Set-Content -LiteralPath $SplitSummaryPath -Encoding UTF8
        Write-DataQualityLine "Split skipped. Existing split folders are being reused and may be stale."
        foreach ($database in $Databases) {
            $viewsPath = Join-Path (Join-Path $RootFull $database) "Views"
            if (-not (Test-Path -LiteralPath $viewsPath -PathType Container)) {
                if (Test-DataQualityOptionalTransformDatabase -Database $database) {
                    Write-DataQualityLine ("Split skipped: optional split folder not found for {0}; continuing." -f $database)
                    continue
                }

                throw "SkipSplit requires existing folder: $viewsPath"
            }
        }
    }
}
function Invoke-StepImportTransformWorkspaces {
    param(
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string[]]$Databases,
        [Parameter(Mandatory = $true)]$SystemNames,
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)][string]$SuccessPath,
        [Parameter(Mandatory = $true)][string]$FailurePath,
        [Parameter(Mandatory = $true)]$AttemptRecords,
        [Parameter(Mandatory = $true)]$SuccessRecords,
        [Parameter(Mandatory = $true)]$FailureRecords,
        [Parameter(Mandatory = $true)]$SkippedRecords,
        [Parameter(Mandatory = $true)][string]$SkippedPath,
        [Parameter(Mandatory = $true)]$ExecutableReports,
        [Parameter(Mandatory = $true)][ref]$LogIndex
    )

    $workspaceResults = New-Object System.Collections.ArrayList

    Write-DataQualityLine "Resolving meta-transform-script."
    $metaTransformScript = Resolve-Executable -Name "meta-transform-script"
    $null = $ExecutableReports.Add([PSCustomObject]@{
        Name = "meta-transform-script"
        Path = $metaTransformScript
        Version = Get-ExecutableVersionText -Executable $metaTransformScript
    })

    foreach ($database in $Databases) {
        Write-SkipRows -RootFull $RootFull -SkippedPath $SkippedPath -SkippedRecords $SkippedRecords -Database $database

        $dbRoot = Join-Path $RootFull $database
        $fileSets = @(
            @{ Kind = "View"; Path = Join-Path $dbRoot "Views" },
            @{ Kind = "InlineTvf"; Path = Join-Path $dbRoot "Tvf" }
        )
        $result = Invoke-ImportFiles `
            -Phase "DatabaseImport" `
            -Database $database `
            -WorkspaceRelative ("TransformWS\{0}" -f $database) `
            -TargetPrefix "" `
            -FileSets $fileSets `
            -MetaTransformScript $metaTransformScript `
            -RootFull $RootFull `
            -LogsPath $LogsPath `
            -SuccessPath $SuccessPath `
            -FailurePath $FailurePath `
            -AttemptRecords $AttemptRecords `
            -SuccessRecords $SuccessRecords `
            -FailureRecords $FailureRecords `
            -LogIndex $LogIndex
        $null = $workspaceResults.Add($result)
    }

    $corpusFileSets = New-Object System.Collections.ArrayList
    foreach ($database in $Databases) {
        $dbRoot = Join-Path $RootFull $database
        $null = $corpusFileSets.Add([PSCustomObject]@{ Database = $database; Kind = "View"; Path = Join-Path $dbRoot "Views" })
        $null = $corpusFileSets.Add([PSCustomObject]@{ Database = $database; Kind = "InlineTvf"; Path = Join-Path $dbRoot "Tvf" })
    }

    $corpusTargetPrefixes = @{}
    foreach ($database in $Databases) {
        $corpusTargetPrefixes[$database] = "{0}." -f (Get-DataQualitySystemNameForTarget -SystemNames $SystemNames -Database $database)
    }

    $corpusResult = Invoke-ImportFiles `
        -Phase "CorpusImport" `
        -Database "Corpus" `
        -WorkspaceRelative "TransformWS\Corpus" `
        -TargetPrefix "" `
        -TargetPrefixes $corpusTargetPrefixes `
        -FileSets ($corpusFileSets.ToArray() | Sort-Object Database, Kind) `
        -MetaTransformScript $metaTransformScript `
        -RootFull $RootFull `
        -LogsPath $LogsPath `
        -SuccessPath $SuccessPath `
        -FailurePath $FailurePath `
        -AttemptRecords $AttemptRecords `
        -SuccessRecords $SuccessRecords `
        -FailureRecords $FailureRecords `
        -LogIndex $LogIndex
    $null = $workspaceResults.Add($corpusResult)

    $requiredCorpusFailures = @($FailureRecords | Where-Object { $_.Phase -eq "CorpusImport" -and ($_.ObjectKind -eq "View" -or $_.ObjectKind -eq "InlineTvf") })

    return [PSCustomObject]@{
        WorkspaceResults = $workspaceResults
        RequiredCorpusFailures = $requiredCorpusFailures
    }
}
function Invoke-StepExtractSchemas {
    param(
        [Parameter(Mandatory = $true)][bool]$RunSchemaExtractEffective,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)]$SystemNames,
        [Parameter(Mandatory = $true)]$SqlConnections,
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)]$ExecutableReports,
        [Parameter(Mandatory = $true)]$PhaseFailureRecords,
        [Parameter(Mandatory = $true)][ref]$LogIndex
    )

    if (-not $RunSchemaExtractEffective) {
        return
    }

    Write-DataQualityLine "Schema extraction enabled."
    Assert-DataQualitySystemNames -SystemNames $SystemNames -Reason "Schema extraction"
    Assert-DataQualitySqlConnections -SqlConnections $SqlConnections
    Set-DataQualitySqlConnectionEnvironment -SqlConnections $SqlConnections

    $metaSchema = Resolve-Executable -Name "meta-schema"
    $null = $ExecutableReports.Add([PSCustomObject]@{ Name = "meta-schema"; Path = $metaSchema; Version = Get-ExecutableVersionText -Executable $metaSchema })

    $schemaCommands = @(
        foreach ($database in (Get-DataQualitySchemaDatabases)) {
            @{
                Name = $database
                Args = @("extract", "sqlserver", "--output-xml", "SchemaWS\$database", "--connection-env", (Get-DataQualityConnectionEnvName -Database $database), "--system", $SystemNames[$database], "--all-schemas", "--all-tables")
            }
        }
    )

    foreach ($command in $schemaCommands) {
        $null = Invoke-PhaseCommand -Phase ("SchemaExtract-" + $command.Name) -Executable $metaSchema -Arguments $command.Args -RootFull $RootFull -LogsPath $LogsPath -LogIndex $LogIndex -PhaseFailureRecords $PhaseFailureRecords
    }
}
function Invoke-StepBindTransforms {
    param(
        [Parameter(Mandatory = $true)][bool]$RunBindingEffective,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)]$SystemNames,
        [Parameter(Mandatory = $true)]$DefaultSchemaNames,
        [Parameter(Mandatory = $true)][string]$RunPath,
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)]$ExecutableReports,
        [Parameter(Mandatory = $true)]$PhaseFailureRecords,
        [Parameter(Mandatory = $true)][ref]$LogIndex
    )

    if (-not $RunBindingEffective) {
        return
    }

    Write-DataQualityLine "Binding enabled."
    Assert-DataQualitySystemNames -SystemNames $SystemNames -Reason "Binding"

    $metaTransformBinding = Resolve-Executable -Name "meta-transform-binding"
    $null = $ExecutableReports.Add([PSCustomObject]@{ Name = "meta-transform-binding"; Path = $metaTransformBinding; Version = Get-ExecutableVersionText -Executable $metaTransformBinding })

    function Add-DefaultSchemaArg {
        param(
            [Parameter(Mandatory = $true)][object[]]$Args,
            [Parameter(Mandatory = $true)][string]$Database
        )

        $defaultSchemaName = $DefaultSchemaNames[$Database]
        if ([string]::IsNullOrWhiteSpace($defaultSchemaName)) {
            return $Args
        }

        return @($Args + @("--execute-system-default-schema-name", [string]$defaultSchemaName))
    }

    function Add-DataQualityBindingModeArgs {
        param(
            [Parameter(Mandatory = $true)][object[]]$Args,
            [Parameter(Mandatory = $true)][string]$Name
        )

        $modeArgs = @($Args)
        $ignoreColumns = @((Get-DataQualitySystemConfig -Database $Name).IgnoreTargetColumnsIfPresent)
        if ($ignoreColumns.Count -gt 0) {
            $modeArgs += @("--ignore-target-columns-if-present", ($ignoreColumns -join ","))
        }

        return @($modeArgs + @(
            "--allow-partial",
            "--partial-report", (Join-Path $RunPath ("binding-{0}-partial.tsv" -f $Name))
        ))
    }

    $bindingCommands = @(
        foreach ($database in (Get-DataQualityTransformDatabases)) {
            $system = Get-DataQualitySystemConfig -Database $database
            $arguments = @("bind", "--transform-workspace", "TransformWS\$database")
            foreach ($source in $system.SourceSystems) {
                $arguments += @("--source-schema", "SchemaWS\$source")
            }
            $arguments += @("--target-schema", "SchemaWS\$database", "--execute-system", $SystemNames[$database], "--output-xml", "BindingWS\$database")
            @{
                Name = $database
                TransformWorkspace = "TransformWS\$database"
                Required = -not $system.AllowEmptyTransforms
                Args = Add-DefaultSchemaArg -Database $database -Args (Add-DataQualityBindingModeArgs -Name $database -Args $arguments)
            }
        }
    )

    foreach ($command in $bindingCommands) {
        $transformWorkspaceFull = [System.IO.Path]::GetFullPath((Join-Path $RootFull $command.TransformWorkspace))
        if (-not (Test-Path -LiteralPath $transformWorkspaceFull -PathType Container)) {
            if (-not $command.Required) {
                Write-DataQualityLine ("Binding {0}: optional TransformScript workspace not found; skipping." -f $command.Name)
                continue
            }
        }

        $null = Invoke-PhaseCommand -Phase ("Binding-" + $command.Name) -Executable $metaTransformBinding -Arguments $command.Args -RootFull $RootFull -LogsPath $LogsPath -LogIndex $LogIndex -PhaseFailureRecords $PhaseFailureRecords
    }
}
function Invoke-StepRunDataQuality {
    param(
        [Parameter(Mandatory = $true)][bool]$RunDqEffective,
        [Parameter(Mandatory = $true)]$SqlConnections,
        [Parameter(Mandatory = $true)][bool]$AllowDqWithImportFailuresEffective,
        [Parameter(Mandatory = $true)]$RequiredCorpusFailures,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)][string]$FailurePath,
        [Parameter(Mandatory = $true)]$ExecutableReports,
        [Parameter(Mandatory = $true)]$PhaseFailureRecords,
        [Parameter(Mandatory = $true)][ref]$LogIndex,
        [Parameter(Mandatory = $true)][ref]$FinalStatus,
        [Parameter(Mandatory = $true)][ref]$ExitCode
    )

    $requiredFailures = @($RequiredCorpusFailures)
    if (-not $RunDqEffective) {
        return
    }

    $dqBlocked = $false
    if ($requiredFailures.Count -gt 0 -and -not $AllowDqWithImportFailuresEffective) {
        $dqBlocked = $true
        Write-Host ""
        Write-Host "DQ BLOCKED because corpus import had failures."
        Write-Host "See $FailurePath"
        $FinalStatus.Value = "DQ BLOCKED: required corpus imports failed"
        $ExitCode.Value = 20
    }

    if ($dqBlocked) {
        return
    }

    if ($requiredFailures.Count -gt 0 -and $AllowDqWithImportFailuresEffective) {
        Write-Host ""
        Write-Host "DQ ALLOWED WITH WARNING: corpus import failures are present, so DQ output is incomplete and not trustworthy for final validation."
        $FinalStatus.Value = "DQ ALLOWED WITH WARNING: failures were present but override was enabled"
    }

    if (@(Get-DataQualityDatabases).Count -eq 0) { Write-DataQualityLine "No systems configured for DataQuality."; return }
    Write-DataQualityLine "DataQuality generation enabled."
    $metaDataQuality = Resolve-Executable -Name "meta-data-quality"
    $metaConvert = Resolve-Executable -Name "meta-convert"
    $null = $ExecutableReports.Add([PSCustomObject]@{ Name = "meta-data-quality"; Path = $metaDataQuality; Version = Get-ExecutableVersionText -Executable $metaDataQuality })
    $null = $ExecutableReports.Add([PSCustomObject]@{ Name = "meta-convert"; Path = $metaConvert; Version = Get-ExecutableVersionText -Executable $metaConvert })

    $dqRuns = @(
        foreach ($database in (Get-DataQualityDatabases)) {
            @{
                Name = $database
                TransformWorkspace = "TransformWS\$database"
                BindingWorkspace = "BindingWS\$database"
                QualityWorkspace = "DataQualityWS\$database"
                SqlOutput = "DataQualityViews-$database.sql"
                Required = -not (Test-DataQualityOptionalTransformDatabase -Database $database)
            }
        }
    )

    foreach ($run in $dqRuns) {
        $transformWorkspaceFull = [System.IO.Path]::GetFullPath((Join-Path $RootFull $run.TransformWorkspace))
        $bindingWorkspaceFull = [System.IO.Path]::GetFullPath((Join-Path $RootFull $run.BindingWorkspace))
        if (-not (Test-Path -LiteralPath $transformWorkspaceFull -PathType Container) -or -not (Test-Path -LiteralPath $bindingWorkspaceFull -PathType Container)) {
            if (-not $run.Required) {
                Write-DataQualityLine ("DataQuality {0}: optional TransformWS/BindingWS pair not found; skipping." -f $run.Name)
                continue
            }

            throw ("DataQuality {0} requires both {1} and {2}. Run steps 2 and 4 first." -f $run.Name, $run.TransformWorkspace, $run.BindingWorkspace)
        }

        $sourceName = (Get-DataQualitySystemConfig $run.Name).ExpectedDatabase
        if (!$sourceName -and $SqlConnections[$run.Name]) {
            $sourceName = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($SqlConnections[$run.Name]).InitialCatalog
        }
        $sourceArgs = @()
        if ($sourceName) { $sourceArgs = @("--source-database", $sourceName) }
        $dqCommands = @(
            @{ Phase = ("DataQuality-Create-" + $run.Name); Exe = $metaDataQuality; Args = @("from-transform-workspace", "--transform-workspace", $run.TransformWorkspace, "--binding-workspace", $run.BindingWorkspace, "--output-xml", $run.QualityWorkspace) },
            @{ Phase = ("DataQuality-Inspect-" + $run.Name); Exe = $metaDataQuality; Args = @("inspect", "--workspace", $run.QualityWorkspace) },
            @{ Phase = ("DataQuality-Promote-" + $run.Name); Exe = $metaDataQuality; Args = @("promote", "--workspace", $run.QualityWorkspace, "--all") },
            @{ Phase = ("DataQuality-ToSql-" + $run.Name); Exe = $metaConvert; Args = @("data-quality-to-sql", "--workspace", $run.QualityWorkspace, "--out", $run.SqlOutput) + $sourceArgs }
        )

        foreach ($command in $dqCommands) {
            $phaseResult = Invoke-PhaseCommand -Phase $command.Phase -Executable $command.Exe -Arguments $command.Args -RootFull $RootFull -LogsPath $LogsPath -LogIndex $LogIndex -PhaseFailureRecords $PhaseFailureRecords
            if ($phaseResult.ExitCode -ne 0) { break }
        }
    }
}

# Resolve one SQL Server instance before installing the shared MetaDQ store.
# This only reads the identity of each configured source connection.
function Get-DataQualityStoreConnection {
    param([Parameter(Mandatory)]$SqlConnections)
    $store = $null
    $serverName = $null
    foreach ($key in Get-DataQualityDatabases) {
        $conn = [System.Data.SqlClient.SqlConnection]::new($SqlConnections[$key])
        try {
            $conn.Open()
            $expected = (Get-DataQualitySystemConfig $key).ExpectedDatabase
            $cmd = $conn.CreateCommand()
            $cmd.CommandText = "SELECT CONVERT(nvarchar(128),SERVERPROPERTY('ServerName')) WHERE DB_ID() > 4 AND DB_ID() <> ISNULL(DB_ID(N'MetaDQ'),0) AND (@expected=N'' OR DB_ID(@expected)=DB_ID());"
            $null = $cmd.Parameters.Add('@expected',[System.Data.SqlDbType]::NVarChar,128)
            $cmd.Parameters['@expected'].Value = [string]$expected
            $server = $cmd.ExecuteScalar()
            if (!$server) { throw "Check the configured source database for '$key'." }
            if ($serverName -and $server -ne $serverName) { throw "The DQ sources must be readable from the same MetaDQ instance." }
            $serverName = $server
            if (!$store) {
                $store = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($SqlConnections[$key])
                $store['Initial Catalog'] = 'MetaDQ'
            }
        } finally { $conn.Dispose() }
    }
    return $store.ConnectionString
}

function Assert-DataQualityPack {
    param([Parameter(Mandatory)][string]$Path, [Parameter(Mandatory)][string]$SourceDatabaseName)
    if ((Get-Content -LiteralPath $Path -Encoding UTF8 -TotalCount 1) -cne '/* MetaDQ central deployment v2 */') {
        throw "Regenerate $Path with step 5 before deployment. The application requires an assessment-aware MetaDQ pack."
    }
    $sourceLiteral = $SourceDatabaseName.Replace("'", "''")
    $binding = "DECLARE @source sysname = DB_NAME(DB_ID(N'$sourceLiteral'));"
    if (!(Select-String -LiteralPath $Path -CaseSensitive -Encoding UTF8 -Pattern ('^' + [regex]::Escape($binding) + '$') -Quiet)) {
        throw "Regenerate $Path for the configured source '$SourceDatabaseName' before deploying."
    }
}

function Invoke-StepDeployDataQuality {
    param(
        [Parameter(Mandatory = $true)][bool]$RunDqDeployEffective,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)]$SqlConnections,
        [Parameter(Mandatory = $true)][int]$DqDeployTimeoutSeconds,
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)]$ExecutableReports,
        [Parameter(Mandatory = $true)]$PhaseFailureRecords,
        [Parameter(Mandatory = $true)][ref]$LogIndex
    )

    if (-not $RunDqDeployEffective) {
        return
    }

    if ($DqDeployTimeoutSeconds -lt 0) {
        throw "DqDeployTimeoutSeconds must be a non-negative integer."
    }

    if (@(Get-DataQualityDatabases).Count -eq 0) { Write-DataQualityLine "No systems configured for DataQuality."; return }
    Write-DataQualityLine "DataQuality deployment enabled."
    Write-DataQualityLine "Registering each source in MetaDQ. Source connections identify the source on the same SQL Server. All deployment writes target MetaDQ."
    Assert-DataQualityDeploymentConnections -SqlConnections $SqlConnections
    $storeConnection = Get-DataQualityStoreConnection $SqlConnections

    $metaSql = Resolve-Executable -Name "meta-sql"
    $null = $ExecutableReports.Add([PSCustomObject]@{ Name = "meta-sql"; Path = $metaSql; Version = Get-ExecutableVersionText -Executable $metaSql })

    $dqDeployRuns = @(
        foreach ($database in (Get-DataQualityDatabases)) {
            @{
                Name = $database
                SqlOutput = "DataQualityViews-$database.sql"
                Required = -not (Test-DataQualityOptionalTransformDatabase -Database $database)
            }
        }
    )

    $eligible = foreach ($run in $dqDeployRuns) {
        $sqlOutputFull = [System.IO.Path]::GetFullPath((Join-Path $RootFull $run.SqlOutput))
        if (-not (Test-Path -LiteralPath $sqlOutputFull -PathType Leaf)) {
            if (-not $run.Required) {
                Write-DataQualityLine ("DataQuality deploy {0}: optional SQL output not found; skipping." -f $run.Name)
                continue
            }

            throw ("DataQuality deploy {0} requires {1}. Run step 5 first." -f $run.Name, $run.SqlOutput)
        }

        $config = Get-DataQualitySystemConfig $run.Name
        $builder = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($SqlConnections[$run.Name])
        if (!$builder.InitialCatalog -or ($config.ExpectedDatabase -and $config.ExpectedDatabase -ne $builder.InitialCatalog)) {
            throw "Check the source Database/Initial Catalog for $($run.Name) before registering checks."
        }
        $sourceName = if ($config.ExpectedDatabase) { $config.ExpectedDatabase } else { $builder.InitialCatalog }
        Assert-DataQualityPack -Path $sqlOutputFull -SourceDatabaseName $sourceName
        $run
    }
    if (!$eligible) { return }
    $bootstrap = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($storeConnection)
    $bootstrap['Initial Catalog'] = 'master'
    $connection = [System.Data.SqlClient.SqlConnection]::new($bootstrap.ConnectionString)
    try {
        $connection.Open()
        $command = $connection.CreateCommand()
        $command.CommandText = "IF DB_ID(N'MetaDQ') IS NULL EXEC(N'CREATE DATABASE [MetaDQ]');"
        $null = $command.ExecuteNonQuery()
    } finally { $connection.Dispose() }
    [Environment]::SetEnvironmentVariable('META_DQ_STORE', $storeConnection, 'Process')
    foreach ($run in $eligible) {
        $args = @(
            "execute",
            "--connection-env", "META_DQ_STORE",
            "--file", $run.SqlOutput,
            "--timeout-seconds", ([string]$DqDeployTimeoutSeconds),
            "--quiet"
        )

        $null = Invoke-PhaseCommand -Phase ("DataQuality-Deploy-" + $run.Name) -Executable $metaSql -Arguments $args -RootFull $RootFull -LogsPath $LogsPath -LogIndex $LogIndex -PhaseFailureRecords $PhaseFailureRecords
    }
}
