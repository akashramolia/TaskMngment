using TaskMngment.Model;

namespace TaskMngment.Interface.RepositoryInterface
{
    public interface IGenericRepository<TEntity> : IDisposable where TEntity : class
    {
        /// <summary>
        /// Gets the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        Task<IEnumerable<TEntity>> GetAsync(string query, object parameters = null);

        /// <summary>
        /// Searches the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        Task<PageResult<TEntity>> SearchAsync(string query, object parameters = null);
        Task<PageResult<TEntity>> SearchDataAsync(string query, object parameters = null);

        /// <summary>
        /// Searches the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        Task<TEntity> GetUSerByAccountIdAsync(string query, object parameters = null);
        /// <summary>
        /// Searches the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        Task<PageResult<TEntity>> SearchWithParaAsync(string query, object parameters = null);

        /// <summary>
        /// Adds the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="entity">The entity.</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        Task<TEntity> UpsertAsync(string query, TEntity entity, object parameters = null);

        /// <summary>
        /// Add/Update entities.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="entities">The entities.</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        Task<IEnumerable<TEntity>> UpsertAsync(string query, IEnumerable<TEntity> entities, object parameters = null);
        /// <summary>
        /// Adds the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="entity">The entity.</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        Task<TEntity> UpsertWithParaAsync(string query, TEntity entity, object parameters = null);

        /// <summary>
        /// Add/Update entities.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="entities">The entities.</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        Task<IEnumerable<TEntity>> UpsertWithParaAsync(string query, object parameters = null);

        /// <summary>
        /// Removes the asynchronous.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        Task RemoveAsync(object key);
    }
}
