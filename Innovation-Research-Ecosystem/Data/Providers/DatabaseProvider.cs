using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.Data.Providers
{
    /// <summary>
    /// Generic database provider implementation
    /// </summary>
    public abstract class DatabaseProvider : IDatabaseProvider
    {
        public abstract DatabaseType DatabaseType { get; }

        public abstract DbConnection CreateConnection();
        public abstract DbCommand CreateCommand(string commandText, DbConnection connection);
        public abstract DbParameter CreateParameter(string name, object value);
        public abstract string BuildConnectionString(DatabaseConfig config);

        public virtual async Task<bool> TestConnectionAsync()
        {
            await using var connection = CreateConnection();
            try
            {
                await connection.OpenAsync();
                return connection.State == ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }
    }

    /// <summary>
    /// SQL Server database provider
    /// </summary>
    public class SqlServerProvider : DatabaseProvider
    {
        public override DatabaseType DatabaseType => DatabaseType.SqlServer;

        public override DbConnection CreateConnection()
            => new SqlConnection();

        public override DbCommand CreateCommand(string commandText, DbConnection connection)
            => new SqlCommand(commandText, (SqlConnection)connection);

        public override DbParameter CreateParameter(string name, object value)
            => new SqlParameter(name, value ?? DBNull.Value);

        public override string BuildConnectionString(DatabaseConfig config)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = config.Server,
                InitialCatalog = config.Database,
                UserID = config.UserId,
                Password = config.Password,
                ConnectTimeout = config.Timeout,
                Encrypt = config.UseSSL
            };
            return builder.ConnectionString;
        }
    }

    /// <summary>
    /// PostgreSQL database provider
    /// </summary>
    public class PostgreSqlProvider : DatabaseProvider
    {
        public override DatabaseType DatabaseType => DatabaseType.PostgreSQL;

        public override DbConnection CreateConnection()
            => new NpgsqlConnection();

        public override DbCommand CreateCommand(string commandText, DbConnection connection)
            => new NpgsqlCommand(commandText, (NpgsqlConnection)connection);

        public override DbParameter CreateParameter(string name, object value)
            => new NpgsqlParameter(name, value ?? DBNull.Value);

        public override string BuildConnectionString(DatabaseConfig config)
        {
            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = config.Server,
                Database = config.Database,
                Username = config.UserId,
                Password = config.Password,
                Port = config.Port,
                Timeout = config.Timeout,
                SslMode = config.UseSSL ? SslMode.Require : SslMode.Disable
            };
            return builder.ConnectionString;
        }
    }
}
