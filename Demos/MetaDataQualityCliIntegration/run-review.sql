SET NOCOUNT ON;

DECLARE @RunId bigint, @SourceDatabaseName sysname=DB_NAME();
EXEC [MetaDQ].dbo.Run @SourceDatabaseName=@SourceDatabaseName, @RunId = @RunId OUTPUT;

IF NOT EXISTS (SELECT 1 FROM MetaDQ.dbo.RunLog WHERE RunId = @RunId AND Status = N'Completed')
    THROW 51000, N'The demo review did not complete every check.', 1;
