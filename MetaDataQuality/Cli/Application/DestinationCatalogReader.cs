using MetaDataQuality.Core.Application;
using MetaDataQuality.SqlServer;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

internal static class DestinationCatalogReader
{
    public static DestinationCatalog Read(QualitySystem system)
    {
        try
        {
            return SqlSourceCatalog.ReadDestinations(SqlCheckSource.FromSystem(system));
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Could not read views and tables in {system.SystemName}. Check SQL Server access.", ex);
        }
    }
}
