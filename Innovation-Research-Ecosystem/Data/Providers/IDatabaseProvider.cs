using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.Data.Providers
{
    /// <summary>
    /// Database provider interface for multi-database support
    /// </summary>
    public interface IDatabaseProvider
    {
        DatabaseType DatabaseType { get; }
        DbConnection CreateConnection();
        DbCommand CreateCommand(string commandText, DbConnection connection);
        DbParameter CreateParameter(string name, object value);
        string BuildConnectionString(DatabaseConfig config);
        Task<bool> TestConnectionAsync();
    }
}
