#requires -Version 5.1
<#
.SYNOPSIS
    Inventory a Windows x64 machine for building Meta and Meta-BI from source.
.DESCRIPTION
    Prints a plain-text report. Reads local files only. The package list is the
    external restore closure of the Release product builds at the two revisions
    below. Tests, demos, installers and self-contained publish are outside it.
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
Azure.Core	1.38.0	949417	83afde6a5ead30ade441297f981ccc46be6ffea39ee46b2b4e985844279a4573c55ecb375a1c923e8c7a3e2e0439a5ca2a2009a46ddbf8c21b41c657662017ce
Azure.Identity	1.11.4	208250	6295bcd6036ec5d35bf0643b20ead56e9063eeec410f8a909e3948ce9c4fc7ce957a77b0d486511c04da7a67cd7d650e9e5e8d3f5c49ade161577065fa8398e8
Markdig	1.3.2	1258064	766268522e640dffd03c377344b229ccc03755c432b3d3962d5f7b4a09205f701680b47cb055e0facdc2eda107c050abfc775761be02ca10d624a6587c1f29a9
Microsoft.AnalysisServices.NetCore.retail.amd64	19.84.1	6463911	c16f4bd11ac84930393f4a5629f077a0b352d1705fc6deb7d817a8f70d51a4df987e58af3146acad3f2299389371d2f716e212e1b397b58fa6ef0765c1545d3b
Microsoft.Bcl.AsyncInterfaces	1.1.1	93574	4cce7ecad99baae70b1f815cd047431f284a466342e4456f929bef24891f45d600d90037f0d45ca97b1b8a453b51145dc215b9807ac1ce8b2b8cf45630334204
Microsoft.CodeAnalysis.Analyzers	3.3.4	1461577	23e462c3affa5a33480b276888da438cdfc618feeee17b0be95b08f651bf3a316e7c7ddf96f484cbf7f1361183546c195b0abfe41967a97f8b1f676685e68f7e
Microsoft.CodeAnalysis.Common	4.11.0	7082945	2117173565f5886ac65312ba1d804fa633e684c296d2922ca764ca52dadb06389c6da632077c775ec878db642a9e6f6117851a6122af03254854137db81b52f1
Microsoft.CodeAnalysis.CSharp	4.11.0	16919271	23ba156592e8ca19ca6d286c11183883eb8967393a3e8d51ec959cd7e06f7b4081c768d44e0921da4e3016289b9a8408871e6d2f1f305e3fafde13e748e850f3
Microsoft.CSharp	4.5.0	627579	c9659e4db182cc13a544f583088c624d95b579c66231b6a8d194fdeca28459d061acbbd4a94f11773921cee091433be8c73c6547bbf2b4ee3738e805764c6fea
Microsoft.Data.SqlClient.SNI.runtime	5.2.0	884706	abfb8ec4250074839ff8633198c4ee25e986a49ffcd2e7def016c870abd563fccd7735b6843d9dee29b09ac176ff1a54beca8c04726dce9c1f5dd5b8155a4a45
Microsoft.Data.SqlClient	5.2.2	13160308	d7b2009ae70b03368b659460d01278f23ae0fd8d1357aead81a80d6d4f6bf45564ec269bc7f8576771937724e7ccec5e96c5d5488fb5c33bdbb1149018a945c1
Microsoft.Identity.Client.Extensions.Msal	4.61.3	103864	dd2b40a501281d5ba9452cc72f3d5881a2b4dfe2f44053cc7838fa1494dacdfb88b21a20ef8b1883ea40510456c48389a45548d9f30238e86587198470f39bd0
Microsoft.Identity.Client	4.61.3	3304870	80b625744cde675b39f36ead1171d9ee6fe27e636e429127b08c32f53ac52eff5b2b81954424bbc09c1f93887748aa52b40530485f35094c674057201785fb1d
Microsoft.IdentityModel.Abstractions	6.35.0	108821	5549d4e6c222a47761c18243215161ae7be31efcbb26179a1e1a69e65c60bdeb61755515f0485f2e89a320c368b8a92e9f66a3d7e5d21df188486232c4d9e102
Microsoft.IdentityModel.JsonWebTokens	6.35.0	331355	77d49bed0ff86cacedf56538b9ede22bdf782144123b8e60ebed342e36936882f1e72d9ef8cd224423453ad8d2daf136b66fe4a70e37121e7dcaaad1eb91c397
Microsoft.IdentityModel.Logging	6.35.0	169407	8c88c8bacae3c896f21e175126c206b04b13f37b030f5defa40969f16739c2d040e01e4c4708c00c31e6cbd555d4e6798e41c2c6a3d6becf0ca605d03f63bcd0
Microsoft.IdentityModel.Protocols.OpenIdConnect	6.35.0	257878	6d66de24cf3c3f537c8abb77eb62a12047dae6da289ea51ac2284be7d177912d442f4794f6c12929ab793a0fda20ba9326166d320c8759989104427fda558cb4
Microsoft.IdentityModel.Protocols	6.35.0	170259	030105d43a8a0bc8b236676ed5e23004b59abd6b26dd250b532e7ad09265a457af49e438bd48b603235b1c4b9f841b4d3db29a792b1df44c5da65806f394fed8
Microsoft.IdentityModel.Tokens	6.35.0	2627820	3e62f4c510226f2a4f7ac95f75e2e8c8ebd631d0cfe484395f54549c32d2a4f5d19d355c64a82a3698857b132ac39306145b808012dbaaf93bdb2ade2bed6fe1
Microsoft.NETCore.Platforms	1.1.0	17960	6bf892c274596fe2c7164e3d8503b24e187f64d0b7bec6d9b05eb95f04086fceb7a85ea6b2685d42dc465c52f6f0e6f636c0b3fddac48f6f0125dfd83e92d106
Microsoft.NETCore.Targets	1.1.0	18162	1ef033a68688aab9997ec1c0378acb1638b4afb618e533fcaf749d93389737ba94f4a0a94481becdf701c7e988ae2fe390136a8eae225887ee60db45063490fe
Microsoft.SqlServer.Server	1.0.0	68652	1bd90b08c94fadf3bb6112c95f6d34a6e1251f4710823fa995cba2ecd657146a1e594de338edb6e18ad351e300052e824ec81ed02f48d3ff2d8585169a9a4260
System.ClientModel	1.0.0	73026	ce630494bd68fb28dd84727febb5093ca1f8e7e1fd40416a4d93ba21c3181f6c93c5de3eb2912f9a65177ac2e2237e45a1a0c6699b033e94ba423fd4a0e3cf6b
System.Collections.Immutable	8.0.0	787241	057a9591c22b8629afbde9baab60a15a4b96e976188abbdbe85961beec1a32806a05da5caf89de84904a3fae53c38d14a9c50cea80e8383b1e70cd328d9e8053
System.Configuration.ConfigurationManager	8.0.0	977652	58b9fb5b134c1acf3ea5ba288c7a6277c08988d85caf68fb900d20988f1f814e4b174246286a8785248773c596d21efbb2f4124b6f4a3be86bfb129eb92d89f4
System.Diagnostics.DiagnosticSource	6.0.1	384347	80a0f9bf3a7afdb28d9f00e1f301feeacb39c34fe4ac8f55a392377e2e018fb546fc3fc56e2fe4336dea222b7ab3f4bab58a0b8d86eb18c71951ef2e1c752789
System.Diagnostics.EventLog	8.0.0	535543	ba6e7f27323a92a50a768457e2ab48accaa5dfa0ba19082ca71da7b473b71cd3b6dd036e442e109fc15efbb4c267881a9844097ae4eddc3cb887152c8c9511a5
System.IdentityModel.Tokens.Jwt	6.35.0	296355	9eaa6112e3b4ea685b03c838f2ad7ed01d5eaf2da150097bd0c54eadcc430c9d214a596841a9a0f316c82787bf6ad2f82b160ed771c1cef9d4f61b0e4cc6b059
System.Memory.Data	1.0.2	56036	089ebd3f3d9bc6f3c24c8f081087a03ec5a655d4b914f4612633b7d45ed0f8ba8404978fd6ff1892aa45bf7fade0bd806dfff3a0c27f19500785262d333e3220
System.Memory	4.5.4	205467	8ece5491eb0fe332bc190f40cf76b3beee0c5f996325034861be221fdb0ff02fd59e4f7020b3c4a1f29a457f76ff76c4c95d46d38555e4f48c7a3bf172d87966
System.Numerics.Vectors	4.5.0	382792	9c04ec0530f608aaf801837a791b33857e2ca6d2265a6049c01fd4e972825967e709cad3070f174829b7400f608e9a641d3afc3a45d4636d4c47dd43dd0657b3
System.Reflection.Metadata	8.0.0	1307788	fbab0c76426379ed01ea79b702504197b710688d283e788bbef92b90586610dddfa3f84638d685770a4068ef8645395b65ee24459cc5c14ee4497416d11c89c6
System.Runtime.Caching	8.0.0	393136	b2fa22cd4a593d51285f1f35002c1172ef13c21887254696843ce572b44d9b726b5e6748a07efc45645d4a178d638373f35f344a7bf36a02cde58aba679f74a8
System.Runtime.CompilerServices.Unsafe	6.0.0	84343	d4057301be4ec4936f24b9ce003b5ec4d99681ab6d9b65d5393dd38d04cdec37784aaa12c1a8b50ac3767ed878dae425749490773fec01e734f93cf1045822b3
System.Runtime	4.3.0	7263712	92ab2249f08073cfafdc4cfbd7db36d651ad871b8d8ba961006982187de374bf4a30af93f15f73b05af343f7a70cbd484b04d646570587636ae72171eb0714fb
System.Security.Cryptography.Cng	4.5.0	650063	0ec1d266805e55ed9b0249cfc1dae09c242581df345d1712f15ddebfde76045f191388d48b68bbfad21a16d87a99df67bab7b54892f685f42de08823a4dc9bc5
System.Security.Cryptography.ProtectedData	8.0.0	148572	86f71767f211f8a5f163d942f52da2cf0e7f7c6628383251dabf64412bece6ffc75009c146e61864f26b1f3693d02783449cc89bc04725bd59af01d0e7d8f7b9
System.Text.Encoding	4.3.0	327281	6ff7feec7313a7121f795ec7d376e4b8728c17294219fafdfd4ea078f9df1455b4685f0b3962c3810098e95d68594a8392c0b799d36ec8284cd6fcbd4cfe2c67
System.Text.Encodings.Web	4.7.2	155238	c3acf16ffced4db6ac9e6677b29bd5cdd442de19a897a9e5e088156be7039df4c850f01ace18f61b7773c93edc9d9a3d9d11bb8f40d6ac24537bd5b4e024b423
System.Text.Json	4.7.2	402931	345d15c74a9ac6ddabeeba349b9ba027e48b423972984ff202ea74b5413dd502236817746a82485c840a0cfc818179b94548731db5f361b07a4d11bdda20f50f
System.Threading.Tasks.Extensions	4.5.4	89582	68052086e77d3c7198737a3da163d67740b7c44f93250c39659b3bf21b6547a9abf64cbf40481f5c78f24361af3aaf47d52d188b371554a0928a7f7665c1fc14
'@ | ConvertFrom-Csv -Delimiter "`t"

'Meta and Meta-BI offline source-build inventory (Windows x64)'
'Exact archive inventory for the package-based build: meta b357d69 / meta-bi 6bf796e'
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
