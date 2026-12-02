@{
    # Optional. Leave blank when the meta-bi CLI folder is already on PATH.
    MetaBinPath = ""

    # Required for step 2 and later. These are the real system/database identities
    # used as corpus target prefixes and binding execute systems.
    ExtractSystem = "ExtractDb"
    ExtractPersistentSystem = "ExtractPersistentDb"
    MgmtSystem = "MgmtDb"
    StagingSystem = "StagingDb"
    DataWarehouseSystem = "WarehouseDb"

    # Used by binding when transform scripts contain one-part source table names.
    # Change these if a database uses a non-dbo default schema.
    ExtractDefaultSchema = "dbo"
    ExtractPersistentDefaultSchema = "dbo"
    StagingDefaultSchema = "dbo"
    DataWarehouseDefaultSchema = "dbo"

    # Sparse platform-maintained target columns ignored during binding only
    # on target tables where they exist.
    PlatformTargetColumnsToIgnoreIfPresent = @("UpdateAudit_ID")

    # Step 6 uses this command timeout for each SQL batch while deploying the
    # generated DataQualityViews-*.sql scripts. Set to 0 for no timeout.
    DqDeployTimeoutSeconds = 120

    # Required for steps 0 and 3. StagingSql and DataWarehouseSql are also required
    # for step 6. These can also be supplied through matching environment
    # variables: EXTRACT_SQL, EXTRACT_PERSISTENT_SQL, MGMT_SQL, STAGING_SQL,
    # DATA_WAREHOUSE_SQL.
    ExtractSql = "Server=.;Database=ExtractDb;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
    ExtractPersistentSql = "Server=.;Database=ExtractPersistentDb;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
    MgmtSql = "Server=.;Database=MgmtDb;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
    StagingSql = "Server=.;Database=StagingDb;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
    DataWarehouseSql = "Server=.;Database=WarehouseDb;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
}
