using Innovation_Research_Ecosystem.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.Core.Interfaces
{
    /// <summary>
    /// Generic repository pattern for database-agnostic data access
    /// </summary>
    public interface IRepository<TEntity, TId> where TEntity : class, IEntity<TId>
    {
        Task<TEntity> GetByIdAsync(TId id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<IEnumerable<TEntity>> GetPagedAsync(int pageNumber, int pageSize);
        Task<TEntity> AddAsync(TEntity entity);
        Task<TEntity> UpdateAsync(TEntity entity);
        Task<bool> DeleteAsync(TId id);
        Task<bool> ExistsAsync(TId id);
        Task<int> CountAsync();
        Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);
    }

    /// <summary>
    /// Unit of Work pattern for transaction management
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IRepository<TEntity, TId> GetRepository<TEntity, TId>() where TEntity : class, IEntity<TId>;
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }

    /// <summary>
    /// Database provider factory for multiple database support
    /// </summary>
    public interface IDatabaseProviderFactory
    {
        IDatabaseProvider CreateProvider(DatabaseType dbType, string connectionString);
    }

    /// <summary>
    /// Protocol handler for different communication types
    /// </summary>
    public interface IProtocolHandler
    {
        ProtocolType SupportedProtocol { get; }
        Task StartAsync();
        Task StopAsync();
        Task<bool> IsHealthyAsync();
    }

    /// <summary>
    /// Generic request handler for processing incoming requests
    /// </summary>
    public interface IRequestHandler
    {
        Task<HandlerResult> HandleRequestAsync(RequestContext context);
    }
}
