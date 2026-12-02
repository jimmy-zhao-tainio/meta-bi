@{
    MetaBinPath = ""
    DqDeployTimeoutSeconds = 120

    # Keys are arbitrary local identifiers (safe folder/file names).
    # SystemName defaults to the key; specify the SQL system identity if different.
    Systems = [ordered]@{
        Reference = @{
            SystemName = "ReferenceDb"
            ConnectionEnv = "PROBE_REFERENCE_SQL"
            ImportTransforms = $false
        }
        Sales = @{
            SystemName = "SalesDb"
            ConnectionEnv = "PROBE_SALES_SQL"
            DefaultSchema = "dbo"

            # The executing system is always included as a source.
            SourceSystems = @("Reference")

            # Optional convention. Without a suffix, views are targetless.
            TargetViewSuffix = "_LoadView"
            IgnoreTargetColumnsIfPresent = @()

            AllowEmptyTransforms = $false
            GenerateDataQuality = $true
        }
    }
}
