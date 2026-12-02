Set-StrictMode -Version 2.0
$ErrorActionPreference = "Stop"
$script:ProbeScriptRoot = Split-Path -Parent $PSCommandPath

function Write-ProbeLine {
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

function Format-ProbeOptionalValue {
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

function Get-ProbeImportTargetSqlIdentifier {
    param(
        [Parameter(Mandatory = $true)][string]$ObjectKind,
        [Parameter(Mandatory = $true)][string]$BaseName,
        [string]$TargetPrefix
    )

    if ($ObjectKind -ne "View") {
        return $null
    }

    $targetViewSuffix = "_TargetView"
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
        Write-ProbeLine ("{0} {1}: no View/InlineTvf files found for {2}" -f $Phase, $Database, $WorkspaceRelative)
        return [PSCustomObject]@{
            Workspace = $WorkspaceRelative
            Created = $workspaceCreated
            SuccessfulImports = $successfulImports
        }
    }

    Write-ProbeLine ("{0} {1}: importing {2} file(s) into {3}" -f $Phase, $Database, $totalFiles, $WorkspaceRelative)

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
            $target = Get-ProbeImportTargetSqlIdentifier -ObjectKind $fileSet.Kind -BaseName $file.BaseName -TargetPrefix $effectivePrefix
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

    Write-ProbeLine ("{0} {1}: bulk import command starting." -f $Phase, $Database)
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

    Write-ProbeLine ("{0} {1}: completed with {2} success(es), {3} failure(s)" -f $Phase, $Database, $successfulImports, ($totalFiles - $successfulImports))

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

        $rows = Import-Csv -LiteralPath $manifestPath -Delimiter "`t"
        $groups = $rows | Group-Object ObjectKind | Sort-Object Name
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
    Write-ProbeLine ("{0}: running {1}" -f $Phase, (Format-CommandLine -Executable $Executable -Arguments $Arguments))
    $result = Invoke-LoggedCommand -Executable $Executable -Arguments $Arguments -LogFile $logFile -WorkingDirectory $RootFull
    if ($result.ExitCode -ne 0) {
        $null = $PhaseFailureRecords.Add([PSCustomObject]@{
            Phase = $Phase
            ExitCode = $result.ExitCode
            Summary = Get-ErrorSummary -Output $result.Output
            LogFile = $logFile
        })
        Write-ProbeLine ("{0}: failed in {1} - {2}" -f $Phase, (Format-ElapsedShort -Elapsed $result.Elapsed), (Get-ErrorSummary -Output $result.Output))
    } else {
        Write-ProbeLine ("{0}: ok in {1}" -f $Phase, (Format-ElapsedShort -Elapsed $result.Elapsed))
    }

    return $result
}

function Get-ProbeTransformDatabases {
    return @("Extract", "ExtractPersistent", "Staging", "DataWarehouse")
}

function Get-ProbeSchemaDatabases {
    return @("Extract", "ExtractPersistent", "Mgmt", "Staging", "DataWarehouse")
}

function Get-ProbeDqDatabases {
    return @("Staging", "DataWarehouse")
}

function Get-ProbeDatabases {
    return Get-ProbeTransformDatabases
}

function Test-ProbeOptionalTransformDatabase {
    param([Parameter(Mandatory = $true)][string]$Database)

    return $Database -eq "ExtractPersistent"
}

function Get-ProbeRawInputs {
    return @{
        Extract = "Extract-Views.txt"
        ExtractPersistent = "ExtractPersistent-Views.txt"
        DataWarehouse = "DataWarehouse-Views.txt"
        Staging = "Staging-Views.txt"
    }
}

function Get-ProbeSystemNameForTarget {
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

function Assert-ProbeSystemNames {
    param(
        [Parameter(Mandatory = $true)]$SystemNames,
        [Parameter(Mandatory = $true)][string]$Reason
    )

    $missing = @()
    foreach ($database in (Get-ProbeSchemaDatabases)) {
        if ([string]::IsNullOrWhiteSpace($SystemNames[$database])) {
            $missing += $database
        }
    }

    if ($missing.Count -gt 0) {
        throw ("{0} requires explicit database/system names. Set ExtractSystem, ExtractPersistentSystem, MgmtSystem, StagingSystem, and DataWarehouseSystem in probe-settings.ps1, or set EXTRACT_SYSTEM, EXTRACT_PERSISTENT_SYSTEM, MGMT_SYSTEM, STAGING_SYSTEM, and DATA_WAREHOUSE_SYSTEM. Missing: {1}." -f $Reason, ($missing -join ", "))
    }
}

function Assert-ProbeSqlConnections {
    param([Parameter(Mandatory = $true)]$SqlConnections)

    $missing = @()
    foreach ($database in (Get-ProbeSchemaDatabases)) {
        if ([string]::IsNullOrWhiteSpace($SqlConnections[$database])) {
            $missing += $database
        }
    }

    if ($missing.Count -gt 0) {
        throw ("Schema extraction requires explicit SQL connection strings. Set ExtractSql, ExtractPersistentSql, MgmtSql, StagingSql, and DataWarehouseSql in probe-settings.ps1, or set EXTRACT_SQL, EXTRACT_PERSISTENT_SQL, MGMT_SQL, STAGING_SQL, and DATA_WAREHOUSE_SQL. Missing: {0}." -f ($missing -join ", "))
    }
}

function Assert-ProbeDqDeploySqlConnections {
    param([Parameter(Mandatory = $true)]$SqlConnections)

    $missing = @()
    foreach ($database in (Get-ProbeDqDatabases)) {
        if ([string]::IsNullOrWhiteSpace($SqlConnections[$database])) {
            $missing += $database
        }
    }

    if ($missing.Count -gt 0) {
        throw ("DataQuality deployment requires SQL connection strings for the DQ source databases. Set StagingSql and DataWarehouseSql in probe-settings.ps1, or set STAGING_SQL and DATA_WAREHOUSE_SQL. Missing: {0}." -f ($missing -join ", "))
    }
}

function Set-ProbeSqlConnectionEnvironment {
    param([Parameter(Mandatory = $true)]$SqlConnections)

    $env:EXTRACT_SQL = $SqlConnections["Extract"]
    $env:EXTRACT_PERSISTENT_SQL = $SqlConnections["ExtractPersistent"]
    $env:MGMT_SQL = $SqlConnections["Mgmt"]
    $env:STAGING_SQL = $SqlConnections["Staging"]
    $env:DATA_WAREHOUSE_SQL = $SqlConnections["DataWarehouse"]
}

function Write-ProbeSummary {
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

function Get-ProbeSettings {
    param([Parameter(Mandatory = $true)][string]$RootFull)

    $settingsPath = Join-Path $RootFull "probe-settings.ps1"
    $loaded = @{}
    if (Test-Path -LiteralPath $settingsPath -PathType Leaf) {
        $loaded = & $settingsPath
        if ($null -eq $loaded) {
            $loaded = @{}
        }
        if (-not ($loaded -is [System.Collections.IDictionary])) {
            throw "probe-settings.ps1 must return a hashtable. See probe-settings.example.ps1."
        }
    }

    function Get-ProbeSettingValue {
        param([string]$Key, [string]$EnvName)
        if ($loaded.Contains($Key) -and -not [string]::IsNullOrWhiteSpace($loaded[$Key])) {
            return [string]$loaded[$Key]
        }

        return [Environment]::GetEnvironmentVariable($EnvName)
    }

    function Get-ProbeSettingList {
        param(
            [string]$Key,
            [string]$EnvName,
            [string[]]$Default = @()
        )

        $raw = $null
        if ($loaded.Contains($Key) -and $null -ne $loaded[$Key]) {
            $raw = $loaded[$Key]
        } else {
            $raw = [Environment]::GetEnvironmentVariable($EnvName)
        }

        if ($null -eq $raw) {
            return @($Default)
        }

        if ($raw -is [System.Array]) {
            return @($raw | ForEach-Object { [string]$_ } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | ForEach-Object { $_.Trim() })
        }

        $text = [string]$raw
        if ([string]::IsNullOrWhiteSpace($text)) {
            return @($Default)
        }

        return @($text -split ',' | ForEach-Object { $_.Trim() } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    }

    function Get-ProbeSettingInt {
        param(
            [string]$Key,
            [string]$EnvName,
            [int]$Default
        )

        $raw = $null
        if ($loaded.Contains($Key) -and $null -ne $loaded[$Key]) {
            $raw = $loaded[$Key]
        } else {
            $raw = [Environment]::GetEnvironmentVariable($EnvName)
        }

        if ($null -eq $raw -or [string]::IsNullOrWhiteSpace([string]$raw)) {
            return $Default
        }

        $parsed = 0
        if (-not [int]::TryParse([string]$raw, [ref]$parsed) -or $parsed -lt 0) {
            throw ("{0} must be a non-negative integer. Value: {1}" -f $Key, $raw)
        }

        return $parsed
    }

    return [PSCustomObject]@{
        SettingsPath = $settingsPath
        MetaBinPath = Get-ProbeSettingValue -Key "MetaBinPath" -EnvName "META_BIN_PATH"
        SystemNames = @{
            Extract = Get-ProbeSettingValue -Key "ExtractSystem" -EnvName "EXTRACT_SYSTEM"
            ExtractPersistent = Get-ProbeSettingValue -Key "ExtractPersistentSystem" -EnvName "EXTRACT_PERSISTENT_SYSTEM"
            Mgmt = Get-ProbeSettingValue -Key "MgmtSystem" -EnvName "MGMT_SYSTEM"
            Staging = Get-ProbeSettingValue -Key "StagingSystem" -EnvName "STAGING_SYSTEM"
            DataWarehouse = Get-ProbeSettingValue -Key "DataWarehouseSystem" -EnvName "DATA_WAREHOUSE_SYSTEM"
        }
        DefaultSchemaNames = @{
            Extract = Get-ProbeSettingValue -Key "ExtractDefaultSchema" -EnvName "EXTRACT_DEFAULT_SCHEMA"
            ExtractPersistent = Get-ProbeSettingValue -Key "ExtractPersistentDefaultSchema" -EnvName "EXTRACT_PERSISTENT_DEFAULT_SCHEMA"
            Staging = Get-ProbeSettingValue -Key "StagingDefaultSchema" -EnvName "STAGING_DEFAULT_SCHEMA"
            DataWarehouse = Get-ProbeSettingValue -Key "DataWarehouseDefaultSchema" -EnvName "DATA_WAREHOUSE_DEFAULT_SCHEMA"
        }
        SqlConnections = @{
            Extract = Get-ProbeSettingValue -Key "ExtractSql" -EnvName "EXTRACT_SQL"
            ExtractPersistent = Get-ProbeSettingValue -Key "ExtractPersistentSql" -EnvName "EXTRACT_PERSISTENT_SQL"
            Mgmt = Get-ProbeSettingValue -Key "MgmtSql" -EnvName "MGMT_SQL"
            Staging = Get-ProbeSettingValue -Key "StagingSql" -EnvName "STAGING_SQL"
            DataWarehouse = Get-ProbeSettingValue -Key "DataWarehouseSql" -EnvName "DATA_WAREHOUSE_SQL"
        }
        PlatformTargetColumnsToIgnoreIfPresent = Get-ProbeSettingList -Key "PlatformTargetColumnsToIgnoreIfPresent" -EnvName "PLATFORM_TARGET_COLUMNS_TO_IGNORE_IF_PRESENT" -Default @("UpdateAudit_ID")
        DqDeployTimeoutSeconds = Get-ProbeSettingInt -Key "DqDeployTimeoutSeconds" -EnvName "DQ_DEPLOY_TIMEOUT_SECONDS" -Default 120
    }
}

function Initialize-ProbeToolPath {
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

function New-ProbeRunContext {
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

function Complete-ProbeStepRun {
    param(
        [Parameter(Mandatory = $true)]$Context,
        [Parameter(Mandatory = $true)][DateTime]$StartTime,
        [Parameter(Mandatory = $true)][string]$RootFull,
        [Parameter(Mandatory = $true)][string[]]$Databases,
        [Parameter(Mandatory = $true)][string]$FinalStatus
    )

    Write-ProbeSummary `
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
    Write-Host "Probe reports written to $($Context.RunPath)"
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
        $splitScript = Join-Path $script:ProbeScriptRoot "split-sql-objects.ps1"
        if (-not (Test-Path -LiteralPath $splitScript -PathType Leaf)) {
            throw "Missing required splitter: $splitScript"
        }

        foreach ($database in $Databases) {
            $inputPath = Join-Path $RootFull $RawInputs[$database]
            if (-not (Test-Path -LiteralPath $inputPath -PathType Leaf)) {
                if (Test-ProbeOptionalTransformDatabase -Database $database) {
                    foreach ($generated in @("Views", "Tvf", "Functions", "_Unmatched", "split-manifest.tsv")) {
                        Remove-GeneratedPath -RootFull $RootFull -RelativePath (Join-Path $database $generated)
                    }
                    Write-ProbeLine ("Split {0}: optional raw input not found; skipping transform split." -f $database)
                    Add-Content -LiteralPath $SplitSummaryPath -Value "[$database] optional raw input not found; transform split skipped." -Encoding UTF8
                    Add-Content -LiteralPath $SplitSummaryPath -Value "" -Encoding UTF8
                    continue
                }

                throw "Missing required raw input for ${database}: $inputPath"
            }

            $logFile = New-LogFilePath -LogsPath $LogsPath -Phase "Split" -Database $database -ObjectKind "raw" -SourceName $RawInputs[$database] -Index $LogIndex
            $arguments = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $splitScript, "-InputFile", $inputPath, "-OutputPath", (Join-Path $RootFull $database), "-Overwrite")
            Write-ProbeLine ("Split {0}: {1}" -f $database, $RawInputs[$database])
            $result = Invoke-LoggedCommand -Executable "powershell" -Arguments $arguments -LogFile $logFile -WorkingDirectory $RootFull
            Add-Content -LiteralPath $SplitSummaryPath -Value "[$database] $($RawInputs[$database]) -> $database" -Encoding UTF8
            Add-Content -LiteralPath $SplitSummaryPath -Value ($result.Output -join [Environment]::NewLine) -Encoding UTF8
            Add-Content -LiteralPath $SplitSummaryPath -Value "" -Encoding UTF8
            if ($result.ExitCode -ne 0) {
                Write-ProbeLine ("Split {0}: failed in {1}" -f $database, (Format-ElapsedShort -Elapsed $result.Elapsed))
                throw "Split failed for $database. See $logFile"
            }
            Write-ProbeLine ("Split {0}: ok in {1}" -f $database, (Format-ElapsedShort -Elapsed $result.Elapsed))
        }
    } else {
        "Split skipped. Existing split folders are being reused and may be stale." | Set-Content -LiteralPath $SplitSummaryPath -Encoding UTF8
        Write-ProbeLine "Split skipped. Existing split folders are being reused and may be stale."
        foreach ($database in $Databases) {
            $viewsPath = Join-Path (Join-Path $RootFull $database) "Views"
            if (-not (Test-Path -LiteralPath $viewsPath -PathType Container)) {
                if (Test-ProbeOptionalTransformDatabase -Database $database) {
                    Write-ProbeLine ("Split skipped: optional split folder not found for {0}; continuing." -f $database)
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

    Write-ProbeLine "Resolving meta-transform-script."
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
        $corpusTargetPrefixes[$database] = "{0}." -f (Get-ProbeSystemNameForTarget -SystemNames $SystemNames -Database $database)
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

    Write-ProbeLine "Schema extraction enabled."
    Assert-ProbeSystemNames -SystemNames $SystemNames -Reason "Schema extraction"
    Assert-ProbeSqlConnections -SqlConnections $SqlConnections
    Set-ProbeSqlConnectionEnvironment -SqlConnections $SqlConnections

    $metaSchema = Resolve-Executable -Name "meta-schema"
    $null = $ExecutableReports.Add([PSCustomObject]@{ Name = "meta-schema"; Path = $metaSchema; Version = Get-ExecutableVersionText -Executable $metaSchema })

    $schemaCommands = @(
        @{ Name = "Extract"; Args = @("extract", "sqlserver", "--output-xml", "SchemaWS\Extract", "--connection-env", "EXTRACT_SQL", "--system", $SystemNames["Extract"], "--all-schemas", "--all-tables") },
        @{ Name = "ExtractPersistent"; Args = @("extract", "sqlserver", "--output-xml", "SchemaWS\ExtractPersistent", "--connection-env", "EXTRACT_PERSISTENT_SQL", "--system", $SystemNames["ExtractPersistent"], "--all-schemas", "--all-tables") },
        @{ Name = "Mgmt"; Args = @("extract", "sqlserver", "--output-xml", "SchemaWS\Mgmt", "--connection-env", "MGMT_SQL", "--system", $SystemNames["Mgmt"], "--all-schemas", "--all-tables") },
        @{ Name = "Staging"; Args = @("extract", "sqlserver", "--output-xml", "SchemaWS\Staging", "--connection-env", "STAGING_SQL", "--system", $SystemNames["Staging"], "--all-schemas", "--all-tables") },
        @{ Name = "DataWarehouse"; Args = @("extract", "sqlserver", "--output-xml", "SchemaWS\DataWarehouse", "--connection-env", "DATA_WAREHOUSE_SQL", "--system", $SystemNames["DataWarehouse"], "--all-schemas", "--all-tables") }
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
        [Parameter(Mandatory = $true)][string[]]$PlatformTargetColumnsToIgnoreIfPresent,
        [Parameter(Mandatory = $true)][string]$LogsPath,
        [Parameter(Mandatory = $true)]$ExecutableReports,
        [Parameter(Mandatory = $true)]$PhaseFailureRecords,
        [Parameter(Mandatory = $true)][ref]$LogIndex
    )

    if (-not $RunBindingEffective) {
        return
    }

    Write-ProbeLine "Binding enabled."
    Assert-ProbeSystemNames -SystemNames $SystemNames -Reason "Binding"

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

    function Add-ProbeBindingModeArgs {
        param(
            [Parameter(Mandatory = $true)][object[]]$Args,
            [Parameter(Mandatory = $true)][string]$Name
        )

        $modeArgs = @($Args)
        if ($PlatformTargetColumnsToIgnoreIfPresent.Count -gt 0) {
            $modeArgs += @("--ignore-target-columns-if-present", ($PlatformTargetColumnsToIgnoreIfPresent -join ","))
        }

        return @($modeArgs + @(
            "--allow-partial",
            "--partial-report", (Join-Path $RunPath ("binding-{0}-partial.tsv" -f $Name))
        ))
    }

    $bindingCommands = @(
        @{
            Name = "Extract"
            TransformWorkspace = "TransformWS\Extract"
            Required = $true
            Args = Add-DefaultSchemaArg -Database "Extract" -Args (Add-ProbeBindingModeArgs -Name "Extract" -Args @(
                "bind",
                "--transform-workspace", "TransformWS\Extract",
                "--source-schema", "SchemaWS\Extract",
                "--source-schema", "SchemaWS\ExtractPersistent",
                "--source-schema", "SchemaWS\Mgmt",
                "--target-schema", "SchemaWS\Extract",
                "--execute-system", $SystemNames["Extract"],
                "--output-xml", "BindingWS\Extract"
            ))
        },
        @{
            Name = "ExtractPersistent"
            TransformWorkspace = "TransformWS\ExtractPersistent"
            Required = $false
            Args = Add-DefaultSchemaArg -Database "ExtractPersistent" -Args (Add-ProbeBindingModeArgs -Name "ExtractPersistent" -Args @(
                "bind",
                "--transform-workspace", "TransformWS\ExtractPersistent",
                "--source-schema", "SchemaWS\ExtractPersistent",
                "--source-schema", "SchemaWS\Mgmt",
                "--target-schema", "SchemaWS\ExtractPersistent",
                "--execute-system", $SystemNames["ExtractPersistent"],
                "--output-xml", "BindingWS\ExtractPersistent"
            ))
        },
        @{
            Name = "Staging"
            TransformWorkspace = "TransformWS\Staging"
            Required = $true
            Args = Add-DefaultSchemaArg -Database "Staging" -Args (Add-ProbeBindingModeArgs -Name "Staging" -Args @(
                "bind",
                "--transform-workspace", "TransformWS\Staging",
                "--source-schema", "SchemaWS\Extract",
                "--source-schema", "SchemaWS\ExtractPersistent",
                "--source-schema", "SchemaWS\Mgmt",
                "--source-schema", "SchemaWS\Staging",
                "--target-schema", "SchemaWS\Staging",
                "--execute-system", $SystemNames["Staging"],
                "--output-xml", "BindingWS\Staging"
            ))
        },
        @{
            Name = "DataWarehouse"
            TransformWorkspace = "TransformWS\DataWarehouse"
            Required = $true
            Args = Add-DefaultSchemaArg -Database "DataWarehouse" -Args (Add-ProbeBindingModeArgs -Name "DataWarehouse" -Args @(
                "bind",
                "--transform-workspace", "TransformWS\DataWarehouse",
                "--source-schema", "SchemaWS\Extract",
                "--source-schema", "SchemaWS\ExtractPersistent",
                "--source-schema", "SchemaWS\Mgmt",
                "--source-schema", "SchemaWS\Staging",
                "--source-schema", "SchemaWS\DataWarehouse",
                "--target-schema", "SchemaWS\DataWarehouse",
                "--execute-system", $SystemNames["DataWarehouse"],
                "--output-xml", "BindingWS\DataWarehouse"
            ))
        }
    )

    foreach ($command in $bindingCommands) {
        $transformWorkspaceFull = [System.IO.Path]::GetFullPath((Join-Path $RootFull $command.TransformWorkspace))
        if (-not (Test-Path -LiteralPath $transformWorkspaceFull -PathType Container)) {
            if (-not $command.Required) {
                Write-ProbeLine ("Binding {0}: optional TransformScript workspace not found; skipping." -f $command.Name)
                continue
            }
        }

        $null = Invoke-PhaseCommand -Phase ("Binding-" + $command.Name) -Executable $metaTransformBinding -Arguments $command.Args -RootFull $RootFull -LogsPath $LogsPath -LogIndex $LogIndex -PhaseFailureRecords $PhaseFailureRecords
    }
}
function Invoke-StepRunDataQuality {
    param(
        [Parameter(Mandatory = $true)][bool]$RunDqEffective,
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

    Write-ProbeLine "DataQuality generation enabled."
    $metaDataQuality = Resolve-Executable -Name "meta-data-quality"
    $metaConvert = Resolve-Executable -Name "meta-convert"
    $null = $ExecutableReports.Add([PSCustomObject]@{ Name = "meta-data-quality"; Path = $metaDataQuality; Version = Get-ExecutableVersionText -Executable $metaDataQuality })
    $null = $ExecutableReports.Add([PSCustomObject]@{ Name = "meta-convert"; Path = $metaConvert; Version = Get-ExecutableVersionText -Executable $metaConvert })

    $dqRuns = @(
        @{ Name = "Staging"; TransformWorkspace = "TransformWS\Staging"; BindingWorkspace = "BindingWS\Staging"; QualityWorkspace = "DataQualityWS\Staging"; SqlOutput = "DataQualityViews-Staging.sql"; Required = $true },
        @{ Name = "DataWarehouse"; TransformWorkspace = "TransformWS\DataWarehouse"; BindingWorkspace = "BindingWS\DataWarehouse"; QualityWorkspace = "DataQualityWS\DataWarehouse"; SqlOutput = "DataQualityViews-DataWarehouse.sql"; Required = $true }
    )

    foreach ($run in $dqRuns) {
        $transformWorkspaceFull = [System.IO.Path]::GetFullPath((Join-Path $RootFull $run.TransformWorkspace))
        $bindingWorkspaceFull = [System.IO.Path]::GetFullPath((Join-Path $RootFull $run.BindingWorkspace))
        if (-not (Test-Path -LiteralPath $transformWorkspaceFull -PathType Container) -or -not (Test-Path -LiteralPath $bindingWorkspaceFull -PathType Container)) {
            if (-not $run.Required) {
                Write-ProbeLine ("DataQuality {0}: optional TransformWS/BindingWS pair not found; skipping." -f $run.Name)
                continue
            }

            throw ("DataQuality {0} requires both {1} and {2}. Run steps 2 and 4 first." -f $run.Name, $run.TransformWorkspace, $run.BindingWorkspace)
        }

        $dqCommands = @(
            @{ Phase = ("DataQuality-Create-" + $run.Name); Exe = $metaDataQuality; Args = @("from-transform-workspace", "--transform-workspace", $run.TransformWorkspace, "--binding-workspace", $run.BindingWorkspace, "--output-xml", $run.QualityWorkspace) },
            @{ Phase = ("DataQuality-Inspect-" + $run.Name); Exe = $metaDataQuality; Args = @("inspect", "--workspace", $run.QualityWorkspace) },
            @{ Phase = ("DataQuality-Promote-" + $run.Name); Exe = $metaDataQuality; Args = @("promote", "--workspace", $run.QualityWorkspace, "--all") },
            @{ Phase = ("DataQuality-ToSql-" + $run.Name); Exe = $metaConvert; Args = @("data-quality-to-sql", "--workspace", $run.QualityWorkspace, "--out", $run.SqlOutput) }
        )

        foreach ($command in $dqCommands) {
            $phaseResult = Invoke-PhaseCommand -Phase $command.Phase -Executable $command.Exe -Arguments $command.Args -RootFull $RootFull -LogsPath $LogsPath -LogIndex $LogIndex -PhaseFailureRecords $PhaseFailureRecords
            if ($phaseResult.ExitCode -ne 0) { break }
        }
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

    Write-ProbeLine "DataQuality deployment enabled."
    Write-ProbeLine "Deploying each DataQualityViews-*.sql file to its matching source database; the generated SQL also creates or updates [MetaDQ]."
    Assert-ProbeDqDeploySqlConnections -SqlConnections $SqlConnections
    Set-ProbeSqlConnectionEnvironment -SqlConnections $SqlConnections

    $metaSql = Resolve-Executable -Name "meta-sql"
    $null = $ExecutableReports.Add([PSCustomObject]@{ Name = "meta-sql"; Path = $metaSql; Version = Get-ExecutableVersionText -Executable $metaSql })

    $dqDeployRuns = @(
        @{ Name = "Staging"; ConnectionEnv = "STAGING_SQL"; SqlOutput = "DataQualityViews-Staging.sql"; Required = $true },
        @{ Name = "DataWarehouse"; ConnectionEnv = "DATA_WAREHOUSE_SQL"; SqlOutput = "DataQualityViews-DataWarehouse.sql"; Required = $true }
    )

    foreach ($run in $dqDeployRuns) {
        $sqlOutputFull = [System.IO.Path]::GetFullPath((Join-Path $RootFull $run.SqlOutput))
        if (-not (Test-Path -LiteralPath $sqlOutputFull -PathType Leaf)) {
            if (-not $run.Required) {
                Write-ProbeLine ("DataQuality deploy {0}: optional SQL output not found; skipping." -f $run.Name)
                continue
            }

            throw ("DataQuality deploy {0} requires {1}. Run step 5 first." -f $run.Name, $run.SqlOutput)
        }

        $args = @(
            "execute",
            "--connection-env", $run.ConnectionEnv,
            "--file", $run.SqlOutput,
            "--timeout-seconds", ([string]$DqDeployTimeoutSeconds),
            "--quiet"
        )

        $null = Invoke-PhaseCommand -Phase ("DataQuality-Deploy-" + $run.Name) -Executable $metaSql -Arguments $args -RootFull $RootFull -LogsPath $LogsPath -LogIndex $LogIndex -PhaseFailureRecords $PhaseFailureRecords
    }
}
