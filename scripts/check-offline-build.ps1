#requires -Version 5.1
<#
.SYNOPSIS
    Inventory a Windows x64 machine for building Meta and Meta-BI from source.
.DESCRIPTION
    Prints a plain-text report. Reads local files only. The package list is the
    external restore closure of the SDK-based Release product build. Tests, demos,
    installers and self-contained publish are outside it.
    Meta's internal packages are built from source.
.PARAMETER PackageDirectory
    Additional local NuGet folders, flat or in package-id/version layout.
.PARAMETER MetaRoot
    Location of the Meta checkout if it is not next to Meta-BI.
#>
[CmdletBinding()]
param(
    [string[]] $PackageDirectory = @(),
    [string] $MetaRoot
)

$ErrorActionPreference = 'Stop'
$biRoot = Split-Path -Parent $PSScriptRoot
if (-not $MetaRoot) { $MetaRoot = Join-Path (Split-Path -Parent $biRoot) 'meta' }

# Package ID, normalized version, byte count and NuGet.org catalog SHA-512.
$manifest = @'
Package	Version	Bytes	SHA512
Microsoft.AnalysisServices.NetCore.retail.amd64	19.84.1	6463911	c16f4bd11ac84930393f4a5629f077a0b352d1705fc6deb7d817a8f70d51a4df987e58af3146acad3f2299389371d2f716e212e1b397b58fa6ef0765c1545d3b
Microsoft.Bcl.Cryptography	8.0.0	115576	d556d00d3f09ef244569a0d5034b6b2065749b97898ecb62f6d71535bb1b3330581df5c0faaba85f00a84ebff3842a1a50246bcf7c3d63ff87417d47881c4650
Microsoft.Data.SqlClient.Extensions.Abstractions	7.1.2	52799	9d00dc3df739c425ba27a49e494a4d1e191ea02bee144e636948bafccc8c043d6fe3159ca6cdd39f9546987fa0e513847c0f6bdd32f81e8d58236e4269aa31dc
Microsoft.Data.SqlClient.Internal.Logging	7.1.2	59363	c705b1cc48c21b0afc7babeac39d9bee96525392770eb1aa5648f7de1183bcfc60a85dbcb04337e02488b921a7c8be3ba7b5f2dc366039b7b87c41dd38311ea3
Microsoft.Data.SqlClient.SNI.runtime	7.1.2	693487	988336d7601f9726b180ad773773f8aec3304d321861aaaa7ac76ea57f98868f96044044b13b9b3b647b5bd62a53bf41e05b77a042a51464f0fbdb542f252164
Microsoft.Data.SqlClient	7.1.2	6806350	5f54245e3a8b6b0107b86c68dfa40982b2d7f50f0fe5d21fb81aded6bb06acac5c6c375f7074668435d2a7ab41a5a6ba9805b7240bef3c2ce9e4042ce21df3b6
Microsoft.Extensions.Caching.Abstractions	8.0.0	160393	1fdc30912cc1ead9362f70853de219a9dc7070bc28f621e387185670e605746ee2f13b0df9db03d0b1f8919d4bdaad40ebe9f8203e3a0cbb61145aa8848be136
Microsoft.Extensions.Caching.Memory	8.0.1	197330	39d053a5a92f413d012f910df6716cdac2f1cacfd234531b956dfcd10f1a83ea8cb84d017d4c72e011f87c53db27e33e9dc7c86f842eacdb1907cb895b448817
Microsoft.Extensions.DependencyInjection.Abstractions	8.0.2	278862	ba1960ef110ac7387a2a06eefc02c59ce57b0fe58b3e0cccb79b1c8f2150105c5d1f4b65e0ed95ff50d70f28142917c6a735b83f4e5406bb1d8f9dd1f9635d7d
Microsoft.Extensions.Logging.Abstractions	8.0.2	801164	f8b9df3fa7b837cb5f2fa53a86bfd47279f81bc332db55b8bb7ea14f55dfe2158f351d35199c0cc0e01c735f394ded2a3a8f1c85c3ff6ea1c3ab785bfbf362fd
Microsoft.Extensions.Options	8.0.2	494417	cc0c10336580c9519740a042b1e42d391bcb32b63732163ae1161e1c5b55a4cd4a736e1902eb2a4dbb89d784b0acf584b5042b4f3481a61dd30a4e229fb523c5
Microsoft.Extensions.Primitives	8.0.0	209772	1f5475ca3d3ce18463456dd135afac502d6f82fea6e4e4814a61f86616c348decf28b73d15c2bb276d1a3c039ea6064f75e1329f6f3a64caa3520d70ab92c32d
Microsoft.Identity.Client	4.92.0	3434897	0dc386ae0c72b45bb248f9c75f4704bb05834b108c0e1f945a0af7938915d002e9408dbb4f23a39715fdbdbf1720f945973536139527df73967d1d2a36b234a0
Microsoft.IdentityModel.Abstractions	8.16.0	129196	ac50abfaa71f96654ccc6d6043f86be6b2c704b03aab073091a1528a3a17fdd0f3cf09e486cefd46e8b5a0b1959ee318e8f70b4fbdd9dc40fb6d475fc561a91b
Microsoft.IdentityModel.JsonWebTokens	8.16.0	554258	ce127ec9b6034e11cefec82a88b9e4cfc6c598f8e38d4978c64ea5bc68233f30dafc915f88ccceabee3cb1c05ed78ed18f60c8fe0c32a5f2d3954aeadfd59f18
Microsoft.IdentityModel.Logging	8.16.0	197926	eca1a2b1a576ba1a63653bcc8d82619d2cc2046ced825be34f4ab3aa46ae3d410c10b9e5a5171299452924e12b4847b538d992e1e50b7b571d2f9693e25c17ee
Microsoft.IdentityModel.Protocols.OpenIdConnect	8.16.0	425527	dbf6426f4cc58e526779bb96d1ec58d9fc709ee6652b17fe0e772c558b047ad5d8569fbd464c240aa114ad39ff5f877a3349749bb43137e3cd8b302369e47362
Microsoft.IdentityModel.Protocols	8.16.0	241961	4a6c74ad24d67721757165feca787236795df849a6598e325c9f6d29d1f73ce473722feab839fe4e8934bff331280e71cb9dd397aab8f903b95d5d41ef8dac95
Microsoft.IdentityModel.Tokens	8.16.0	1335903	25c1702aa98557d0910e944d5920a72ae6ef4f6186c1a9334d520049b05c72c6919ef8e8b1f85ff04ac025c9f8649b15cfd8828914ec75d82ab5dde0602410c5
Microsoft.SqlServer.Server	1.0.0	68652	1bd90b08c94fadf3bb6112c95f6d34a6e1251f4710823fa995cba2ecd657146a1e594de338edb6e18ad351e300052e824ec81ed02f48d3ff2d8585169a9a4260
System.Configuration.ConfigurationManager	8.0.1	978947	d2ed18b9582a7799ac73fc893399f3c6c546df857b15735363710599d21b08dd249235ff699bece5216eaa01387ba61c86c673c32081513d502d68be31d3647c
System.Diagnostics.DiagnosticSource	6.0.1	384347	80a0f9bf3a7afdb28d9f00e1f301feeacb39c34fe4ac8f55a392377e2e018fb546fc3fc56e2fe4336dea222b7ab3f4bab58a0b8d86eb18c71951ef2e1c752789
System.Diagnostics.EventLog	8.0.1	538290	2c636b40ec9c85aada16e64e3cfc407e78ffdf3862c86c154c861a50cf547de7bc1cfc985fad32afd32dc465a80c4e1e0316c93834d700a9745b68ca856c36da
System.IdentityModel.Tokens.Jwt	8.16.0	391676	31c361e3b7e4e6db93072af6e5dcb0bdcab2ca934dfcd8c957dacc102afcc2821fdcb3699c0ba09309b2c04a3b1124e0caf4ac031a3435ee611b413cca3cd6cb
System.Runtime.CompilerServices.Unsafe	6.0.0	84343	d4057301be4ec4936f24b9ce003b5ec4d99681ab6d9b65d5393dd38d04cdec37784aaa12c1a8b50ac3767ed878dae425749490773fec01e734f93cf1045822b3
System.Security.Cryptography.Pkcs	8.0.2	1081001	6fb6cbf867b8cac6beb53bcc982178907e1d57d7074dc85652058258ec04a68523127d234be60eb0a7a5bebb5d4c47a617dc3aa8226d82c3e83459ed0644ac46
System.Security.Cryptography.ProtectedData	8.0.0	148572	86f71767f211f8a5f163d942f52da2cf0e7f7c6628383251dabf64412bece6ffc75009c146e61864f26b1f3693d02783449cc89bc04725bd59af01d0e7d8f7b9
System.Threading.RateLimiting	8.0.0	248864	8b1870cfc2509b59feeaa7fc5b36cc31f841013e752aad14ffbd581a14766c6c839c31117466e6405e80f070f0a64a7e9ed5627bcdf6622cfdc663eceb738f28
'@ | ConvertFrom-Csv -Delimiter "`t"

'Meta and Meta-BI offline source-build inventory (Windows x64)'
'Exact archive inventory for the SDK-based offline build with SqlClient 7.1.2'
'For a source build using the installed SDK compiler, run scripts\build-offline.ps1.'
if (Get-Command git -ErrorAction SilentlyContinue) {
    foreach ($checkout in @($MetaRoot, $biRoot)) {
        $revision = 'checkout not found'
        if (Test-Path -LiteralPath (Join-Path $checkout '.git')) {
            $revision = & git -C $checkout rev-parse --short HEAD
            if ($LASTEXITCODE -ne 0) { $revision = 'could not read revision' }
        }
        "$(Split-Path -Leaf $checkout): $revision"
    }
}

$roots = @($PackageDirectory)
if (${env:ProgramFiles(x86)}) {
    $roots += Join-Path ${env:ProgramFiles(x86)} 'Microsoft SDKs\NuGetPackages'
}
$dotnet = Get-Command dotnet.exe -ErrorAction SilentlyContinue
if ($dotnet) {
    'Installed SDKs:'
    & $dotnet.Source --list-sdks
    'Installed runtimes:'
    & $dotnet.Source --list-runtimes
    $packs = Join-Path (Split-Path -Parent $dotnet.Source) 'packs'
    foreach ($pack in @('Microsoft.NETCore.App.Ref', 'Microsoft.AspNetCore.App.Ref', 'Microsoft.NETCore.App.Host.win-x64')) {
        $versions = @(Get-ChildItem -LiteralPath (Join-Path $packs $pack) -Directory -Filter '8.*' -ErrorAction SilentlyContinue)
        if ($versions) { "$pack : $($versions.Name -join ', ')" } else { "$pack : no 8.x pack found" }
    }
    $info = & $dotnet.Source nuget locals global-packages --list --force-english-output
    if ($LASTEXITCODE -eq 0 -and (($info -join "`n") -match '(?m)^global-packages:\s*(.+)$')) {
        $roots += $Matches[1].Trim()
    } else { 'Could not query the configured global NuGet cache.' }
} else { 'dotnet.exe absent from PATH.' }
if ($env:NUGET_PACKAGES) { $roots += $env:NUGET_PACKAGES }
elseif ($env:USERPROFILE) { $roots += Join-Path $env:USERPROFILE '.nuget\packages' }
$roots = @($roots | Where-Object { Test-Path -LiteralPath $_ -PathType Container } | Select-Object -Unique)

$missing = @(foreach ($package in $manifest) {
    $id = $package.Package.ToLowerInvariant()
    $file = "$id.$($package.Version).nupkg"
    $found = $false
    foreach ($root in $roots) {
        foreach ($relative in @($file, "$id\$($package.Version)\$file")) {
            $path = Join-Path $root $relative
            if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { continue }
            if ((Get-FileHash -LiteralPath $path -Algorithm SHA512).Hash -eq $package.SHA512) {
                $found = $true
                break
            }
            Write-Warning "SHA-512 mismatch: $path"
        }
        if ($found) { break }
    }
    if (-not $found) { $package }
})
$bytes = ($missing | Measure-Object -Property Bytes -Sum).Sum
'Exact baseline archives: {0} verified locally, {1} unmatched ({2:N1} MiB).' -f ($manifest.Count - $missing.Count), $missing.Count, ($bytes / 1MB)
foreach ($package in $missing) { "Missing: $($package.Package) $($package.Version)" }
