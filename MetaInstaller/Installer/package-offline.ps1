param(
    [switch] $ReadyToRun,
    [switch] $SelfContained,
    [switch] $SingleFile,
    [string] $MetaRepo,
    [string[]] $PackageDirectory = @()
)

$ErrorActionPreference = 'Stop'

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = (Resolve-Path (Join-Path $scriptDir '..\..')).Path
$publishRoot = Join-Path $repoRoot 'MetaInstaller\Installer\bin\publish'
$packageFlavor = if ($SelfContained) {
    if ($SingleFile) { 'self-contained-singlefile' } else { 'self-contained-shared' }
}
else {
    if ($SingleFile) { 'framework-dependent-singlefile' } else { 'framework-dependent-shared' }
}
$outDir = Join-Path $publishRoot "win-x64-$packageFlavor"
$payloadDir = Join-Path $outDir 'payload\meta-bi\bin'
$publishStagingRoot = Join-Path $publishRoot "staging-$packageFlavor"
$packageDate = Get-Date -Format 'yyyy-MM-dd'
$zipPath = Join-Path $publishRoot "meta-bi-offline-win-x64-$packageDate-$packageFlavor.zip"
$publishReadyToRun = if ($ReadyToRun) { 'true' } else { 'false' }
$publishSelfContained = if ($SelfContained) { 'true' } else { 'false' }
$publishSingleFile = if ($SingleFile) { 'true' } else { 'false' }
$installerPublishSingleFile = 'true'
$payloadUseAppHost = 'true'
$includeNativeLibrariesForSelfExtract = if ($SingleFile) { 'true' } else { 'false' }
$installerIncludeNativeLibraries = if ($SelfContained) { 'true' } else { $includeNativeLibrariesForSelfExtract }
$metaRepoRoot = if ([string]::IsNullOrWhiteSpace($MetaRepo)) {
    (Resolve-Path (Join-Path $repoRoot '..\meta')).Path
}
else {
    (Resolve-Path $MetaRepo).Path
}
. (Join-Path $metaRepoRoot 'Meta\Installer\ReleasePackaging.ps1')

function ConvertTo-SafePathSegment {
    param([Parameter(Mandatory = $true)][string] $Value)

    $safe = [Regex]::Replace($Value, '[<>:"/\\|?*]', '_').Trim()
    if ([string]::IsNullOrWhiteSpace($safe)) {
        return 'unnamed'
    }

    return $safe.TrimEnd([char[]]@('.', ' '))
}

function New-ReleaseSourceReferences {
    param([string] $Directory)

    $map = [xml]'<Project><ItemGroup /></Project>'
    $group = $map.SelectSingleNode('/Project/ItemGroup')
    foreach ($family in Get-ChildItem -LiteralPath $metaRepoRoot -Directory -Filter 'Meta*') {
        foreach ($project in Get-ChildItem -LiteralPath $family.FullName -Recurse -File -Filter '*.csproj') {
            $definition = [xml](Get-Content -LiteralPath $project.FullName -Raw)
            $id = $definition.SelectSingleNode('/Project/PropertyGroup/PackageId')
            if (!$id) { continue }
            $reference = $map.CreateElement('ProjectReference')
            $reference.SetAttribute('Include', "@(PackageReference->WithMetadataValue('Identity','$($id.InnerText)')->'$($project.FullName.Replace("'","%27"))')")
            [void]$group.AppendChild($reference)
            $remove = $map.CreateElement('PackageReference')
            $remove.SetAttribute('Remove', $id.InnerText)
            [void]$group.AppendChild($remove)
        }
    }
    $path = Join-Path $Directory 'source.targets'
    $map.Save($path)
    $path
}

$metaCliProjects = @(Get-MetaReleaseCliProjects)
$cliProjects = @(
    'MetaSchema\Cli\MetaSchema.Cli.csproj',
    'MetaDataType\Cli\MetaDataType.Cli.csproj',
    'MetaDataTypeConversion\Cli\MetaDataTypeConversion.Cli.csproj',
    'MetaDataQuality\Cli\MetaDataQuality.Cli.csproj',
    'MetaLineage\Cli\MetaLineage.Cli.csproj',
    'MetaDataWarehouse\Cli\MetaDataWarehouse.Cli.csproj',
    'MetaAnalytics\Cli\MetaAnalytics.Cli.csproj',
    'MetaTabular\Cli\MetaTabular.Cli.csproj',
    'MetaMultiDimensional\Cli\MetaMultiDimensional.Cli.csproj',
    'MetaSql\Cli\MetaSql.Cli.csproj',
    'MetaConvert\Cli\MetaConvert.Cli.csproj',
    'MetaDataVault\Cli\Raw\MetaDataVault.Raw.Cli.csproj',
    'MetaDataVault\Cli\Business\MetaDataVault.Business.Cli.csproj',
    'MetaPipeline\Cli\MetaPipeline.Cli.csproj',
    'MetaOrchestration\Cli\MetaOrchestration.Cli.csproj',
    'MetaTransform\Script\Cli\MetaTransformScript.Cli.csproj',
    'MetaTransform\Pattern\Cli\MetaTransformPattern.Cli.csproj',
    'MetaTransform\Binding\Cli\MetaTransformBinding.Cli.csproj'
)

$workspaces = @(
    @{ Source = 'MetaSchema\Workspaces\MetaSchema'; Target = 'MetaSchema' },
    @{ Source = 'MetaDataType\Workspace'; Target = 'MetaDataType' },
    @{ Source = 'MetaDataTypeConversion\Workspace'; Target = 'MetaDataTypeConversion' },
    @{ Source = 'MetaDataVault\Workspaces\MetaRawDataVault'; Target = 'MetaRawDataVault' },
    @{ Source = 'MetaDataVault\Workspaces\MetaBusinessDataVault'; Target = 'MetaBusinessDataVault' },
    @{ Source = 'MetaDataVault\Workspaces\MetaDataVaultImplementation'; Target = 'MetaDataVaultImplementation' },
    @{ Source = 'MetaDataWarehouse\Workspaces\MetaDataWarehouse'; Target = 'MetaDataWarehouse' },
    @{ Source = 'MetaDataWarehouse\Workspaces\MetaDataWarehouseImplementation'; Target = 'MetaDataWarehouseImplementation' },
    @{ Source = 'MetaAnalytics\Workspaces\MetaAnalytics'; Target = 'MetaAnalytics' },
    @{ Source = 'MetaTabular\Workspaces\MetaTabular'; Target = 'MetaTabular' },
    @{ Source = 'MetaMultiDimensional\Workspaces\MetaMultiDimensional'; Target = 'MetaMultiDimensional' },
    @{ Source = 'MetaSql\Workspace'; Target = 'MetaSql' },
    @{ Source = 'MetaSql\DeployManifest\Workspace'; Target = 'MetaSqlDeployManifest' },
    @{ Source = 'MetaTransform\Script\Workspaces\MetaTransformScript'; Target = 'MetaTransformScript' },
    @{ Source = 'MetaTransform\Pattern\Workspace'; Target = 'MetaTransformPattern' },
    @{ Source = 'MetaTransform\PatternInstance\Workspace'; Target = 'MetaTransformPatternInstance' },
    @{ Source = 'MetaSqlScript\Workspace'; Target = 'MetaSqlScript' },
    @{ Source = 'MetaTransform\Binding\Workspaces\MetaTransformBinding'; Target = 'MetaTransformBinding' },
    @{ Source = 'MetaPipeline\Workspaces\MetaPipeline'; Target = 'MetaPipeline' },
    @{ Source = 'MetaOrchestration\Workspaces\MetaOrchestration'; Target = 'MetaOrchestration' },
    @{ Source = 'MetaDataQuality\Workspaces\MetaDataQuality'; Target = 'MetaDataQuality' },
    @{ Source = 'MetaLineage\Workspaces\MetaLineage'; Target = 'MetaLineage' }
)

function Publish-CliProject {
    param([string] $Root, [string] $Project)

    $projectPath = Join-Path $Root $Project
    $projectStageName = ConvertTo-SafePathSegment -Value ([System.IO.Path]::ChangeExtension($Project, $null))
    $projectPublishDir = Join-Path $publishStagingRoot $projectStageName
    Remove-DirectoryUnderRoot -Path $projectPublishDir -Root $publishStagingRoot
    New-Item -ItemType Directory -Path $projectPublishDir -Force | Out-Null

    Write-Host "Publishing payload from: $projectPath"
    dotnet publish $projectPath -c Release -r win-x64 --self-contained $publishSelfContained -p:UseAppHost=$payloadUseAppHost -p:PublishSingleFile=$publishSingleFile -p:IncludeNativeLibrariesForSelfExtract=$includeNativeLibrariesForSelfExtract -p:PublishReadyToRun=$publishReadyToRun -o $projectPublishDir @publishRestoreArgs
    if ($LASTEXITCODE -ne 0) {
        throw "Publishing payload failed for '$Project' with exit code $LASTEXITCODE."
    }

    Copy-ReleaseFiles -SourceDirectory $projectPublishDir -DestinationDirectory $payloadDir
}

function Copy-SanctionedWorkspace {
    param(
        [string] $Source,
        [string] $Target
    )

    $sourceWorkspace = Join-Path $repoRoot $Source
    $targetWorkspace = Join-Path $payloadDir $Target
    $workspaceMeta = Join-Path $sourceWorkspace 'workspace.meta'
    if (-not (Test-Path -LiteralPath $workspaceMeta)) {
        throw "Missing sanctioned workspace.meta: $sourceWorkspace"
    }

    Write-Host "Copying sanctioned workspace: $Target"
    Copy-ReleaseFiles -SourceDirectory $sourceWorkspace -DestinationDirectory $targetWorkspace
}

$meta = Get-ReleaseProduct 'meta' $metaRepoRoot
$bi = Get-ReleaseProduct 'meta-bi' $repoRoot
if ($meta.Foundation -ne $bi.Foundation) {
    throw "Meta-BI requires foundation $($bi.Foundation). The selected Meta sources declare $($meta.Foundation)."
}
$installerProject = Join-Path $PSScriptRoot 'MetaBi.Installer.csproj'

if ($ReadyToRun -or $SelfContained -or $SingleFile) {
    $restoreRoot = [IO.Path]::GetTempPath()
    $restoreDirectory = Join-Path $restoreRoot ('metapkg-' + [guid]::NewGuid().ToString('N').Substring(0,12))
    [void][IO.Directory]::CreateDirectory($restoreDirectory)
    $previousWorkloadCheck = $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE
    $previousRevocationMode = $env:NUGET_CERT_REVOCATION_MODE
    try {
        $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
        $env:NUGET_CERT_REVOCATION_MODE = 'offline'
        $publishRestoreArgs = @(New-ReleaseRestoreArguments $restoreDirectory $PackageDirectory)
        $publishRestoreArgs += "-p:MetaSourceReferencesFile=$(New-ReleaseSourceReferences $restoreDirectory)"
        $publishRestoreArgs += @('-p:UpdateMetaPublishDir=false', '-p:UpdateMetaDocsPublishDir=false', '-p:UpdateMetaWeavePublishDir=false')

        Remove-DirectoryUnderRoot -Path $outDir -Root $publishRoot
        Remove-DirectoryUnderRoot -Path $publishStagingRoot -Root $publishRoot
        New-Item -ItemType Directory -Path $payloadDir -Force | Out-Null
        New-Item -ItemType Directory -Path $publishStagingRoot -Force | Out-Null
        dotnet publish $installerProject -c Release -r win-x64 --self-contained $publishSelfContained -p:UseAppHost=true -p:PublishSingleFile=$installerPublishSingleFile -p:IncludeNativeLibrariesForSelfExtract=$installerIncludeNativeLibraries -p:PublishReadyToRun=$publishReadyToRun -p:UpdateInstallMetaBiPublishDir=false -o $outDir @publishRestoreArgs
        if ($LASTEXITCODE) { exit $LASTEXITCODE }

        foreach ($project in $metaCliProjects) {
            Publish-CliProject $metaRepoRoot $project
        }
        foreach ($project in $cliProjects) {
            Publish-CliProject $repoRoot $project
        }
        Get-ChildItem -LiteralPath $outDir -Recurse -Filter '*.pdb' -File | Remove-Item -Force
    } finally {
        $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = $previousWorkloadCheck
        $env:NUGET_CERT_REVOCATION_MODE = $previousRevocationMode
        Remove-DirectoryUnderRoot -Path $restoreDirectory -Root $restoreRoot
    }
} else {
    $installerOutput = Get-ReleaseBuildOutput $installerProject
    $cliOutputs = @(
        foreach ($project in $metaCliProjects) {
            Get-ReleaseBuildOutput (Join-Path $metaRepoRoot $project)
        }
        foreach ($project in $cliProjects) {
            Get-ReleaseBuildOutput (Join-Path $repoRoot $project)
        }
    )
    Remove-DirectoryUnderRoot -Path $outDir -Root $publishRoot
    Copy-ReleaseFiles -SourceDirectory $installerOutput -DestinationDirectory $outDir -BuildOutput
    foreach ($output in $cliOutputs) {
        Copy-ReleaseFiles -SourceDirectory $output -DestinationDirectory $payloadDir -BuildOutput
    }
}

Copy-MetaReleaseWorkspaces -MetaRoot $metaRepoRoot -DestinationDirectory $payloadDir
foreach ($workspace in $workspaces) {
    Copy-SanctionedWorkspace -Source $workspace.Source -Target $workspace.Target
}

# The mesh, application and rule templates ship with the compiled meta-data-quality CLI.
$applicationTarget = Join-Path $payloadDir 'DataQuality'
foreach ($entry in @(
    'DataQuality.MetaMesh\workspace.meta', 'DataQuality.MetaMesh\model.xml',
    'DataQuality.MetaMesh\instances\OperationStep.xml', 'DataQuality.MetaMesh\application.gitignore',
    'MetaDataQualityApplication\workspace.meta', 'MetaDataQualityApplication\model.xml',
    'MetaDataQualityApplication\instances\Application.xml',
    'MetaDataQualityRule\workspace.meta', 'MetaDataQualityRule\model.xml'
)) {
    if (!(Test-Path -LiteralPath (Join-Path $applicationTarget $entry) -PathType Leaf)) {
        throw "Missing application template file '$entry'. Rebuild MetaDataQuality before packaging."
    }
}
if ((Test-Path -LiteralPath (Join-Path $payloadDir 'meta-dq.ps1')) -or
    (Get-ChildItem -LiteralPath $applicationTarget -Recurse -File -Filter '*.ps1')) {
    throw 'Unexpected application scripts in the product payload. Clean the old build outputs before packaging.'
}
Copy-Item -LiteralPath (Join-Path $repoRoot 'MetaDataQuality\Grafana') -Destination (Join-Path $payloadDir 'Grafana') -Recurse
Write-ReleaseManifest -Path (Join-Path $payloadDir 'meta.release.xml') -Flavor $packageFlavor -Products @($meta)
Write-ReleaseManifest -Path (Join-Path $payloadDir 'release.xml') -Flavor $packageFlavor -Products @($meta, $bi)

New-ReleaseZip -SourceDirectory $outDir -DestinationPath $zipPath
Write-Host "Zipped release: $zipPath"
Write-Host 'Extract the ZIP and run install-meta-bi.exe to install both Meta and Meta-BI.'
