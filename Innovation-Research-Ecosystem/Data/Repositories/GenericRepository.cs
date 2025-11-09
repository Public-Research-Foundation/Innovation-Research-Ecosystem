using Innovation_Research_Ecosystem.Core.Entities;
using Innovation_Research_Ecosystem.Core.Interfaces;
using Innovation_Research_Ecosystem.Data.Providers;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.Data.Repositories
{
    /// <summary>
    /// Generic repository implementation supporting multiple databases
    /// </summary>
    public class GenericRepository<TEntity, TId> : IRepository<TEntity, TId>
        where TEntity : class, IEntity<TId>
    {
        private readonly IDatabaseProvider _databaseProvider;
        private readonly string _tableName;
        private readonly string _schema;

        public GenericRepository(IDatabaseProvider databaseProvider)
        {
            _databaseProvider = databaseProvider;
            _tableName = typeof(TEntity).Name + "s";
            _schema = "dbo";
        }

        public virtual async Task<TEntity> GetByIdAsync(TId id)
        {
            await using var connection = _databaseProvider.CreateConnection();
            await connection.OpenAsync();

            var query = $"SELECT * FROM [{_schema}].[{_tableName}] WHERE Id = @Id AND IsActive = 1";
            await using var command = _databaseProvider.CreateCommand(query, connection);
            command.Parameters.Add(_databaseProvider.CreateParameter("@Id", id));

            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToEntity(reader);
            }

            return null;
        }

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            var results = new List<TEntity>();
            await using var connection = _databaseProvider.CreateConnection();
            await connection.OpenAsync();

            var query = $"SELECT * FROM [{_schema}].[{_tableName}] WHERE IsActive = 1";
            await using var command = _databaseProvider.CreateCommand(query, connection);

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(MapToEntity(reader));
            }

            return results;
        }

        public virtual async Task<TEntity> AddAsync(TEntity entity)
        {
            await using var connection = _databaseProvider.CreateConnection();
            await connection.OpenAsync();

            var properties = typeof(TEntity).GetProperties()
                .Where(p => p.Name != "Id" && p.CanWrite)
                .ToList();

            var columnNames = string.Join(", ", properties.Select(p => $"[{p.Name}]"));
            var parameterNames = string.Join(", ", properties.Select(p => $"@{p.Name}"));

            var query = $@"
                INSERT INTO [{_schema}].[{_tableName}] ({columnNames})
                OUTPUT INSERTED.*
                VALUES ({parameterNames})";

            await using var command = _databaseProvider.CreateCommand(query, connection);

            foreach (var property in properties)
            {
                var value = property.GetValue(entity);
                command.Parameters.Add(_databaseProvider.CreateParameter($"@{property.Name}", value));
            }

            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToEntity(reader);
            }

            return null;
        }

        public virtual async Task<TEntity> UpdateAsync(TEntity entity)
        {
            await using var connection = _databaseProvider.CreateConnection();
            await connection.OpenAsync();

            var properties = typeof(TEntity).GetProperties()
                .Where(p => p.Name != "Id" && p.CanWrite)
                .ToList();

            var setClause = string.Join(", ", properties.Select(p => $"[{p.Name}] = @{p.Name}"));

            var query = $@"
                UPDATE [{_schema}].[{_tableName}]
                SET {setClause}, UpdatedAt = GETUTCDATE()
                OUTPUT INSERTED.*
                WHERE Id = @Id";

            await using var command = _databaseProvider.CreateCommand(query, connection);

            foreach (var property in properties)
            {
                var value = property.GetValue(entity);
                command.Parameters.Add(_databaseProvider.CreateParameter($"@{property.Name}", value));
            }
            command.Parameters.Add(_databaseProvider.CreateParameter("@Id", entity.Id));

            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToEntity(reader);
            }

            return null;
        }

        public virtual async Task<bool> DeleteAsync(TId id)
        {
            await using var connection = _databaseProvider.CreateConnection();
            await connection.OpenAsync();

            var query = $@"
                UPDATE [{_schema}].[{_tableName}]
                SET IsActive = 0, UpdatedAt = GETUTCDATE()
                WHERE Id = @Id";

            await using var command = _databaseProvider.CreateCommand(query, connection);
            command.Parameters.Add(_databaseProvider.CreateParameter("@Id", id));

            var result = await command.ExecuteNonQueryAsync();
            return result > 0;
        }

        protected virtual TEntity MapToEntity(DbDataReader reader)
        {
            var entity = Activator.CreateInstance<TEntity>();
            var properties = typeof(TEntity).GetProperties();

            foreach (var property in properties)
            {
                if (reader[property.Name] != DBNull.Value)
                {
                    var value = reader[property.Name];
                    property.SetValue(entity, value);
                }
            }

            return entity;
        }

        public virtual async Task<IEnumerable<TEntity>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var results = new List<TEntity>();
            await using var connection = _databaseProvider.CreateConnection();
            await connection.OpenAsync();

            var query = $@"
                SELECT * FROM [{_schema}].[{_tableName}]
                WHERE IsActive = 1
                ORDER BY Id
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            await using var command = _databaseProvider.CreateCommand(query, connection);
            command.Parameters.Add(_databaseProvider.CreateParameter("@Offset", (pageNumber - 1) * pageSize));
            command.Parameters.Add(_databaseProvider.CreateParameter("@PageSize", pageSize));

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(MapToEntity(reader));
            }

            return results;
        }

        public virtual async Task<bool> ExistsAsync(TId id)
        {
            await using var connection = _databaseProvider.CreateConnection();
            await connection.OpenAsync();

            var query = $"SELECT 1 FROM [{_schema}].[{_tableName}] WHERE Id = @Id AND IsActive = 1";
            await using var command = _databaseProvider.CreateCommand(query, connection);
            command.Parameters.Add(_databaseProvider.CreateParameter("@Id", id));

            var result = await command.ExecuteScalarAsync();
            return result != null;
        }

        public virtual async Task<int> CountAsync()
        {
            await using var connection = _databaseProvider.CreateConnection();
            await connection.OpenAsync();

            var query = $"SELECT COUNT(*) FROM [{_schema}].[{_tableName}] WHERE IsActive = 1";
            await using var command = _databaseProvider.CreateCommand(query, connection);

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public virtual async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate)
        {
            // This would require a more complex implementation with expression parsing
            // For now, we'll filter in memory for demonstration
            var allEntities = await GetAllAsync();
            return allEntities.AsQueryable().Where(predicate).ToList();
        }
    }
}
