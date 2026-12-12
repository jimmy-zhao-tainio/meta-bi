#requires -Version 5.1
<#
.SYNOPSIS
    Build both product trees from copied sources using the installed Windows .NET SDK.
.DESCRIPTION
    Targets framework-dependent .NET 8 using the VS 2022 toolchain. Restore uses
    the existing NuGet cache and the supplied local package folders. Without an
    explicit folder, it can use Visual Studio's offline package folder. This builds
    product projects and both installers, excluding tests and demos. The optional
    -Package step needs Git to record both local source commits in the release.
.EXAMPLE
    .\scripts\build-offline.ps1
    Uses sibling meta and meta-bi source trees plus the machine's local packages.
.EXAMPLE
    .\scripts\build-offline.ps1 -MetaRoot F:\src\meta -PackageDirectory F:\NuGet
    Adds a folder of supplemental NuGet packages to the available sources.
.EXAMPLE
    .\scripts\build-offline.ps1 -PackageDirectory C:\NuGet -Package
    Builds both products and creates one Meta-BI installer ZIP including Meta.
#>
[CmdletBinding()]
param(
    [string] $MetaBiRoot,
    [string] $MetaRoot,
    [string[]] $PackageDirectory = @(),
    [switch] $Package
)
$ErrorActionPreference = 'Stop'
if (-not $MetaBiRoot) { $MetaBiRoot = Split-Path -Parent $PSScriptRoot }
$MetaBiRoot = (Resolve-Path -LiteralPath $MetaBiRoot).ProviderPath
if (-not $MetaRoot) { $MetaRoot = Join-Path (Split-Path -Parent $MetaBiRoot) 'meta' }
$MetaRoot = (Resolve-Path -LiteralPath $MetaRoot).ProviderPath

function Invoke-Dotnet {
    & dotnet @args
    if ($LASTEXITCODE) { throw "dotnet $($args[0]) failed (exit $LASTEXITCODE)." }
}

# Discover source projects under the product families. Never walk build outputs.
function Get-SourceProjects([string] $Directory) {
    Get-ChildItem -LiteralPath $Directory -Filter '*.csproj' -File |
        Where-Object Name -NotLike '*.Tests.csproj'
    foreach ($child in (Get-ChildItem -LiteralPath $Directory -Directory)) {
        if ($child.Name -in @('bin','obj','Tests','Demos','Installer','Workspaces') -or
            ($child.Attributes -band [IO.FileAttributes]::ReparsePoint)) { continue }
        Get-SourceProjects $child.FullName
    }
}
function Get-Products([string] $Root) {
    foreach ($family in (Get-ChildItem -LiteralPath $Root -Directory -Filter 'Meta*')) {
        Get-SourceProjects $family.FullName
    }
}

$meta = @(Get-Products $MetaRoot)
$bi = @(Get-Products $MetaBiRoot)
if (-not ($meta.Name -contains 'Meta.Surfaces.CSharp.csproj') -or
    -not ($bi.Name -contains 'MetaSql.Cli.csproj')) { throw 'Check the two source directory paths.' }
$installers = @(
    (Join-Path $MetaRoot 'Meta\Installer\Meta.Installer.csproj')
    (Join-Path $MetaBiRoot 'MetaInstaller\Installer\MetaBi.Installer.csproj')
)
$work = New-Item -ItemType Directory -Path (Join-Path ([IO.Path]::GetTempPath()) ('meta-build-' + [guid]::NewGuid().ToString('N')))
$previousWorkloadCheck = $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE
$previousRevocationMode = $env:NUGET_CERT_REVOCATION_MODE
try {
    $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
    $env:NUGET_CERT_REVOCATION_MODE = 'offline'
    # Derive the project substitutions from Meta's authored PackageId declarations.
    $map = [xml]'<Project><ItemGroup /></Project>'
    $group = $map.SelectSingleNode('/Project/ItemGroup')
    foreach ($project in $meta) {
        $definition = [xml](Get-Content -LiteralPath $project.FullName -Raw)
        $id = $definition.SelectSingleNode('/Project/PropertyGroup/PackageId')
        if (-not $id) { continue }
        $ref = $map.CreateElement('ProjectReference')
        $ref.SetAttribute('Include', "@(PackageReference->WithMetadataValue('Identity','$($id.InnerText)')->'$($project.FullName.Replace("'","%27"))')")
        [void]$group.AppendChild($ref)
        $remove = $map.CreateElement('PackageReference')
        $remove.SetAttribute('Remove', $id.InnerText)
        [void]$group.AppendChild($remove)
    }
    $mapPath = Join-Path $work.FullName 'source.targets'
    $map.Save($mapPath)
    $options = @("-p:MetaSourceReferencesFile=$mapPath", '-p:MetaUseSdkRoslyn=true',
        '-p:RuntimeIdentifiers=', '-p:NuGetAudit=false', '-m:1', '--nologo')

    $sources = @()
    if (!$PackageDirectory -and ${env:ProgramFiles(x86)}) {
        $vs = Join-Path ${env:ProgramFiles(x86)} 'Microsoft SDKs\NuGetPackages'
        if (Test-Path -LiteralPath $vs -PathType Container) { $sources += $vs }
    }
    foreach ($folder in $PackageDirectory) {
        if (-not (Test-Path -LiteralPath $folder -PathType Container)) { throw "Missing local feed: $folder" }
        $sources += (Resolve-Path -LiteralPath $folder).ProviderPath
    }
    if (-not $sources) { $sources = @($work.FullName) }
    # Keep UNC paths out of the solution restore command line, where MSBuild can lose the leading backslash.
    $config = [xml]'<configuration><packageSources><clear /></packageSources></configuration>'
    for ($i = 0; $i -lt $sources.Count; $i++) {
        $entry = $config.CreateElement('add')
        $entry.SetAttribute('key', "offline-$i")
        $entry.SetAttribute('value', $sources[$i])
        [void]$config.configuration.packageSources.AppendChild($entry)
    }
    $configPath = Join-Path $work.FullName 'NuGet.Config'
    $config.Save($configPath)
    Write-Host "Restoring from the NuGet cache and local folders: $($sources -join ', ')"
    Invoke-Dotnet new sln --name Products --output $work.FullName --no-update-check
    $solution = (Get-ChildItem -LiteralPath $work.FullName -File -Filter 'Products.sln*').FullName
    $paths = ($meta + $bi).FullName + $installers
    Invoke-Dotnet sln $solution add @paths
    Invoke-Dotnet restore $solution --force --no-http-cache --configfile $configPath @options
    Invoke-Dotnet build $solution -c Release --no-restore @options -p:UpdateMetaPublishDir=false -p:UpdateMetaDocsPublishDir=false -p:UpdateMetaWeavePublishDir=false `
        -p:UpdateInstallMetaPublishDir=false -p:UpdateInstallMetaBiPublishDir=false
    Write-Host "Built $($meta.Count) Meta projects, $($bi.Count) Meta-BI projects, and both installers."
    if ($Package) {
        & (Join-Path $MetaBiRoot 'MetaInstaller\Installer\package-offline.ps1') -MetaRepo $MetaRoot
        if ($LASTEXITCODE) { throw "Packaging failed (exit $LASTEXITCODE)." }
    }
}
finally {
    $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = $previousWorkloadCheck
    $env:NUGET_CERT_REVOCATION_MODE = $previousRevocationMode
    foreach ($name in @('source.targets','NuGet.Config','Products.sln','Products.slnx')) {
        $file = Join-Path $work.FullName $name
        if (Test-Path -LiteralPath $file -PathType Leaf) { Remove-Item -LiteralPath $file }
    }
    if (-not (Get-ChildItem -LiteralPath $work.FullName -Force)) { Remove-Item -LiteralPath $work.FullName }
}
