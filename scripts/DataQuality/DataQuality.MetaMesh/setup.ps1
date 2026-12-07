#requires -Version 5.1
param([string] $ApplicationDirectory, [string] $SettingsPath)

$root = Split-Path -Parent $PSScriptRoot
. (Join-Path $root '0-data-quality-common.ps1')
if ([Console]::IsInputRedirected) { [Console]::InputEncoding = New-Object Text.UTF8Encoding($false) }

function Ask([string]$Prompt, [string]$Default = '') {
    if ($Default) { $Prompt += " [$Default]" }
    # PowerShell pipelines deliver native program output one complete line at a time.
    [Console]::WriteLine(('{0}:' -f $Prompt))
    $answer = [Console]::ReadLine()
    if ($null -eq $answer) { throw 'Input ended before setup was complete.' }
    if ($answer.Trim()) { return $answer.Trim() }
    return $Default
}

function Literal([string]$Value) {
    return "'" + [Management.Automation.Language.CodeGeneration]::EscapeSingleQuotedStringContent($Value) + "'"
}

function New-Settings([string]$Path) {
    $systems = [ordered]@{}
    $name = Ask 'Database containing transforms to check'
    if (!$name) { throw 'Enter a database name.' }
    while ($name) {
        $defaultKey = if ($name -match '\A[A-Za-z][A-Za-z0-9_-]*\z') { $name } else { 'System' + ($systems.Count + 1) }
        $key = Ask 'Local system key (used for folders and reports)' $defaultKey
        if ($systems.Contains($key)) { throw "Duplicate system key '$key'." }
        $variable = Ask "Connection variable for $name" ('DQ_' + $key.ToUpperInvariant().Replace('-', '_') + '_SQL')
        if ($variable -notmatch '\A[A-Za-z_][A-Za-z0-9_]*\z') { throw 'Enter the name of an environment variable.' }
        $role = if (!$systems.Count) { 'check' } else { Ask 'Role (check/reference)' 'reference' }
        if ($role -notin @('check', 'reference')) { throw 'Choose check or reference.' }
        $systems[$key] = @{ Name = $name; Variable = $variable; Check = $role -eq 'check' }
        $name = Ask 'Another database (Enter to finish)'
    }

    $lines = [Collections.Generic.List[string]]::new()
    $lines.Add('@{ Systems = [ordered]@{')
    $example = & (Join-Path $root 'data-quality-settings.example.ps1')
    foreach ($key in $systems.Keys) {
        $db = $systems[$key]
        $lines.Add("    $(Literal $key) = @{")
        $lines.Add("        SystemName = $(Literal $db.Name)")
        $lines.Add("        ConnectionEnv = $(Literal $db.Variable)")
        if ($db.Check) {
            $lines.Add('        GenerateDataQuality = $true')
            $lines.Add("        ExpectedDatabase = $(Literal $db.Name)")
            $lines.Add("        DefaultSchema = $(Literal (Ask "Default schema for $key" 'dbo'))")
            $otherKeys = @($systems.Keys | Where-Object { $_ -ne $key })
            if ($otherKeys.Count) {
                $sources = Ask "Additional source keys for $key ($($otherKeys -join ', '), Enter for local only)"
                $keys = @($sources -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
                $lines.Add("        SourceSystems = @($(($keys | ForEach-Object { Literal $_ }) -join ', '))")
            }
            Write-Host "Default target rules for $key (first match wins):"
            foreach ($rule in $example.Systems.Sales.TargetMappings) { Write-Host "  $($rule.Pattern) -> $($rule.Replacement)" }
            $mode = Ask 'Naming rules (standard/custom/none)' 'standard'
            $rules = switch ($mode) {
                'standard' { $example.Systems.Sales.TargetMappings }
                'none' { }
                'custom' {
                    while ($pattern = Ask 'Source regex (Enter to finish)') {
                        @{ Pattern = $pattern; Replacement = (Ask 'Replacement (for example $1_Live)') }
                    }
                }
                default { throw 'Choose standard, custom or none.' }
            }
            $lines.Add('        TargetMappings = @(')
            foreach ($rule in $rules) {
                $lines.Add("            @{ Pattern = $(Literal $rule.Pattern); Replacement = $(Literal $rule.Replacement) }")
            }
            $lines.Add('        )')
        } else {
            $lines.Add('        ImportTransforms = $false')
        }
        $lines.Add('    }')
    }
    $lines.Add('} }')
    [IO.File]::WriteAllLines($Path, $lines, [Text.UTF8Encoding]::new($true))
}

$answer = if ($ApplicationDirectory) { $ApplicationDirectory } else { Ask 'New data-quality application folder (full path)' }
if ($answer -notmatch '^(?:[a-zA-Z]:[\\/]|\\\\[^\\/]+[\\/][^\\/]+)') { throw 'Enter a full path for the new application folder.' }
$site = [IO.Path]::GetFullPath($answer).TrimEnd('\', '/')
if (Test-Path -LiteralPath $site) { throw "Choose a new folder. '$site' already exists." }
$settingsFile = if ($SettingsPath) { (Resolve-Path -LiteralPath $SettingsPath).ProviderPath } else {
    Ask 'Existing data-quality-settings.ps1 to reuse (Enter for guided setup)'
}
$stage = "$site.setup-$([Guid]::NewGuid().ToString('N'))"
try {
    [void][IO.Directory]::CreateDirectory($stage)
    $workspace = Join-Path $stage 'DataQuality.MetaMesh'
    [void][IO.Directory]::CreateDirectory($workspace)
    foreach ($entry in @('workspace.meta', 'model.xml', 'instances')) {
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot $entry) -Destination $workspace -Recurse
    }
    [IO.File]::Copy((Join-Path $PSScriptRoot 'application.gitignore'), (Join-Path $stage '.gitignore'))
    $settingsPath = Join-Path $stage 'data-quality-settings.ps1'
    if ($settingsFile) { [IO.File]::Copy($settingsFile, $settingsPath) } else { New-Settings $settingsPath }
    $settings = Get-DataQualitySettings -RootFull $stage -RequireEnvironmentConnections
    [IO.Directory]::Move($stage, $site)
    Write-Host "Configured $($settings.Systems.Count) system(s) in $site"
    Write-Host ('meta-mesh run --workspace "{0}\DataQuality.MetaMesh" --operation import --verbose' -f $site)
} finally {
    if ([IO.Directory]::Exists($stage)) { [IO.Directory]::Delete($stage, $true) }
}
