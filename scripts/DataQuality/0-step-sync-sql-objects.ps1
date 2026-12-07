param(
    [string]$Root = $PSScriptRoot,
    [ValidateRange(0, 2147483647)][int]$TimeoutSeconds = 120,
    [switch]$IncludeDataQualityViews,
    [hashtable]$SqlConnections
)

. (Join-Path $PSScriptRoot "0-data-quality-common.ps1")

$rootFull = [System.IO.Path]::GetFullPath($Root)
if (-not (Test-Path -LiteralPath $rootFull -PathType Container)) {
    throw "Root folder not found: $rootFull"
}
$settings = Get-DataQualitySettings -RootFull $rootFull
if ($null -eq $SqlConnections) {
    $SqlConnections = $settings.SqlConnections
}
$rawInputs = Get-DataQualityRawInputs
$databases = @(Get-DataQualityTransformDatabases)

# Windows PowerShell ships System.Data.SqlClient; no SMO, SQLPS or internet
# dependency is needed. This is a catalog-only read, never a deployment.
Add-Type -AssemblyName System.Data
$query = @'
SELECT
    s.name AS SchemaName,
    o.name AS ObjectName,
    o.type AS ObjectType,
    m.definition,
    m.uses_ansi_nulls,
    m.uses_quoted_identifier
FROM sys.objects AS o
INNER JOIN sys.schemas AS s ON s.schema_id = o.schema_id
LEFT JOIN sys.sql_modules AS m ON m.object_id = o.object_id
WHERE o.is_ms_shipped = 0
  AND o.type IN ('V', 'FN', 'IF', 'TF')
  AND (@IncludeDq = 1 OR s.name <> N'dq')
ORDER BY s.name, o.name, o.object_id;
'@

function ConvertTo-DataQualityModuleDefinition {
    param([string]$Definition, [string]$SchemaName, [string]$ObjectName, [string]$ObjectType)

    # SQL Server retains the old name in sys.sql_modules after sp_rename.
    # Use the current catalog identity and a CREATE header, retaining the body.
    $token = '(?:\[(?:[^\]]|\]\])+\]|"[^"]*(?:""[^"]*)*"|[\p{L}_#@][\p{L}\p{N}_@$#]*)'
    $pattern = '(?is)\A(?<prefix>(?:\s+|--[^\r\n]*(?:\r?\n|$)|/\*.*?\*/)*)' +
        '(?:CREATE\s+(?:OR\s+ALTER\s+)?|ALTER\s+)(?<kind>VIEW|FUNCTION)\s+' +
        $token + '(?:\s*\.\s*' + $token + '){0,2}'
    $match = [regex]::Match($Definition, $pattern)
    $kind = if ($ObjectType -eq "V") { "VIEW" } else { "FUNCTION" }
    if (-not $match.Success -or $match.Groups["kind"].Value -ne $kind) {
        throw "Cannot recognize SQL module header for [$SchemaName].[$ObjectName]."
    }
    # The existing text splitter interprets standalone GO as a batch separator,
    # even inside a multiline string/comment. Refuse ambiguous exports.
    if ($Definition -match '(?im)^\s*GO\s*$') {
        throw "Standalone GO inside module [$SchemaName].[$ObjectName]; export cannot be split safely."
    }
    $qualified = '[' + $SchemaName.Replace(']', ']]') + '].[' + $ObjectName.Replace(']', ']]') + ']'
    return $match.Groups["prefix"].Value + "CREATE $kind $qualified" + $Definition.Substring($match.Length)
}

$stage = Join-Path $rootFull (".sync-" + [Guid]::NewGuid().ToString("N"))
$encoding = New-Object System.Text.UTF8Encoding -ArgumentList $true
New-Item -ItemType Directory -Path $stage | Out-Null
try {
    foreach ($database in $databases) {
        $connectionString = $SqlConnections[$database]
        if ([string]::IsNullOrWhiteSpace($connectionString)) {
            throw "Missing SQL connection for $database. Configure data-quality-settings.ps1."
        }
        $builder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder -ArgumentList $connectionString
        if ([string]::IsNullOrWhiteSpace($builder.InitialCatalog)) {
            throw "Specify Database/Initial Catalog in the $database connection string."
        }
        $builder.PersistSecurityInfo = $false
        $connection = New-Object System.Data.SqlClient.SqlConnection -ArgumentList $builder.ConnectionString
        $writer = $null
        $command = $null
        $reader = $null
        try {
            $connection.Open()
            if ($connection.Database -ne $builder.InitialCatalog) {
                throw "Connected database does not match configured database for $database."
            }
            $command = $connection.CreateCommand()
            $command.CommandTimeout = $TimeoutSeconds
            $command.CommandText = "SELECT HAS_PERMS_BY_NAME(DB_NAME(), 'DATABASE', 'VIEW DEFINITION');"
            if ($command.ExecuteScalar() -ne 1) {
                throw "Database-level VIEW DEFINITION is required for a complete $database export."
            }
            $command.CommandText = $query
            $null = $command.Parameters.Add("@IncludeDq", [System.Data.SqlDbType]::Bit)
            $command.Parameters["@IncludeDq"].Value = [bool]$IncludeDataQualityViews
            $reader = $command.ExecuteReader()
            $file = Join-Path $stage $rawInputs[$database]
            $writer = New-Object System.IO.StreamWriter -ArgumentList $file, $false, $encoding
            # A blank export is valid for the optional persistent-extract lane.
            $writer.WriteLine("")
            $counts = @{ V = 0; FN = 0; IF = 0; TF = 0 }
            while ($reader.Read()) {
                $schema = $reader.GetString(0)
                $name = $reader.GetString(1)
                $kind = $reader.GetString(2).Trim()
                if ($reader.IsDBNull(3)) {
                    throw "Definition unavailable for $database [$schema].[$name] (encrypted or inaccessible)."
                }
                $definition = ConvertTo-DataQualityModuleDefinition -Definition ($reader.GetString(3)) -SchemaName $schema -ObjectName $name -ObjectType $kind
                $ansi = if ($reader.GetBoolean(4)) { "ON" } else { "OFF" }
                $quoted = if ($reader.GetBoolean(5)) { "ON" } else { "OFF" }
                $writer.WriteLine("SET ANSI_NULLS $ansi")
                $writer.WriteLine("GO")
                $writer.WriteLine("SET QUOTED_IDENTIFIER $quoted")
                $writer.WriteLine("GO")
                $writer.WriteLine($definition)
                $writer.WriteLine("GO")
                $writer.WriteLine()
                $counts[$kind]++
            }
            $total = $counts.V + $counts.FN + $counts.IF + $counts.TF
            if ($total -eq 0 -and -not (Test-DataQualityOptionalTransformDatabase -Database $database)) {
                throw "Required transform database $database contains no visible SQL views/functions. Existing exports were not replaced."
            }
            Write-DataQualityLine ("Sync {0}: {1} views, {2} inline TVFs, {3} scalar functions, {4} multistatement TVFs." -f $database, $counts.V, $counts.IF, $counts.FN, $counts.TF)
        } finally {
            if ($null -ne $reader) { $reader.Dispose() }
            if ($null -ne $writer) { $writer.Dispose() }
            if ($null -ne $command) { $command.Dispose() }
            $connection.Dispose()
        }
    }

    # Fetch and validate all four lanes before publishing any file. Each existing
    # file is replaced atomically on the same volume; the set is not a transaction.
    foreach ($database in $databases) {
        $source = Join-Path $stage $rawInputs[$database]
        $destination = Join-Path $rootFull $rawInputs[$database]
        if (Test-Path -LiteralPath $destination -PathType Leaf) {
            [System.IO.File]::Replace($source, $destination, (Join-Path $stage ($rawInputs[$database] + ".previous")))
        } else {
            [System.IO.File]::Move($source, $destination)
        }
    }
    Write-DataQualityLine "SQL object synchronization completed. Run step 1 to rebuild split files."
} finally {
    Remove-Item -LiteralPath $stage -Recurse -Force
}
