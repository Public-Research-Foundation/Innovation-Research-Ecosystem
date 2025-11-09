using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.Data.Providers
{
    /// <summary>
    /// Supported database types
    /// </summary>
    public enum DatabaseType
    {
        SqlServer = 1,
        PostgreSQL = 2,
        AzureSql = 3,
        CosmosDb = 4,
        MySql = 5,
    }
}
