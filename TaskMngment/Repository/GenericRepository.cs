using Dapper;
using FastMember;
using System.Data;
using System.Data.SqlClient;
using TaskMngment.Interface.RepositoryInterface;
using TaskMngment.Model;

namespace TaskMngment.Repository
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private const string TOTALCOUNT_OUTPUTPARAMNAME = "TotalCount";

        /// <summary>
        /// The connection
        /// </summary>
        protected readonly SqlConnection connection;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericRepository{TEntity}"/> class.
        /// </summary>
        public GenericRepository(SqlConnection connection)
        {
            this.connection = connection;
        }

        /// <summary>
        /// Gets the data asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        public async Task<IEnumerable<TEntity>> GetAsync(string query, object parameters = null)
        {
            try
            {
                IEnumerable<TEntity> entities = await connection.QueryAsync<TEntity>(query, parameters, commandType: CommandType.StoredProcedure);

                return entities;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Searches the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        public async Task<PageResult<TEntity>> SearchAsync(string query, object parameters = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // add as dynamic parameter if not null and has search keys to filter
            if (parameters != null)
            {
                dynamicParameters.AddDynamicParams(parameters);
            }

            dynamicParameters.Add(TOTALCOUNT_OUTPUTPARAMNAME, dbType: DbType.Int32, direction: ParameterDirection.Output);

            IEnumerable<TEntity> entities = await connection.QueryAsync<TEntity>(query, dynamicParameters, commandType: CommandType.StoredProcedure);

            int totalCount = dynamicParameters.Get<int>(TOTALCOUNT_OUTPUTPARAMNAME);

            return new PageResult<TEntity>(entities, totalCount);
        }

        /// <summary>
        /// Searches the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        public async Task<PageResult<TEntity>> SearchDataAsync(string query, object parameters = null)
        {
            //DynamicParameters dynamicParameters = new DynamicParameters();
            //dynamicParameters = parameters;
            // add as dynamic parameter if not null and has search keys to filter
            //if (parameters != null)
            //{
            //  dynamicParameters.AddDynamicParams(parameters);
            //}

            //dynamicParameters.Add(TOTALCOUNT_OUTPUTPARAMNAME, dbType: DbType.Int32, direction: ParameterDirection.Output);

            IEnumerable<TEntity> entities = await connection.QueryAsync<TEntity>(query, parameters, commandType: CommandType.StoredProcedure);

            //int totalCount = dynamicParameters.Get<int>(TOTALCOUNT_OUTPUTPARAMNAME);

            return new PageResult<TEntity>(entities, entities.ToList().Count);
        }


        /// <summary>
        /// Searches the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        public async Task<TEntity> GetUSerByAccountIdAsync(string query, object parameters = null)
        {
            IEnumerable<TEntity> entities = await connection.QueryAsync<TEntity>(query, parameters, commandType: CommandType.StoredProcedure);
            return entities.ToList().FirstOrDefault();
        }

        /// <summary>
        /// Searches the asynchronous.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        public async Task<PageResult<TEntity>> SearchWithParaAsync(string query, object parameters = null)
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();

                // add as dynamic parameter if not null and has search keys to filter
                if (parameters != null)
                {
                    dynamicParameters.AddDynamicParams(parameters);
                }

                //dynamicParameters.Add(TOTALCOUNT_OUTPUTPARAMNAME, dbType: DbType.Int32, direction: ParameterDirection.Output);

                IEnumerable<TEntity> entities = await connection.QueryAsync<TEntity>(query, dynamicParameters, commandType: CommandType.StoredProcedure);

                //int totalCount = dynamicParameters.Get<int>(TOTALCOUNT_OUTPUTPARAMNAME);

                return new PageResult<TEntity>(entities, entities.ToList().Count);
            }
            catch (Exception ex)
            {

                throw;
            }

        }


        /// <summary>
        /// Add/Update entity.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="entity">The entity.</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task<TEntity> UpsertAsync(string query, TEntity entity, object parameters = null)
        {
            IEnumerable<TEntity> entities = await this.UpsertAsync(query, new[] { entity }, parameters);

            return entities?.FirstOrDefault();
        }

        /// <summary>
        /// Add/Update entities.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="entities">The entities.</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task<IEnumerable<TEntity>> UpsertAsync(string query, IEnumerable<TEntity> entities, object parameters = null)
        {
            DataTable table = GetDataTableAsync(entities);

            DynamicParameters dynamicParameters = new DynamicParameters();

            // add as dynamic parameter if not null and has search keys to filter
            if (parameters != null)
            {
                dynamicParameters.AddDynamicParams(parameters);
            }

            object tableParameter = new { Values = table };

            dynamicParameters.AddDynamicParams(tableParameter);

            return await connection.QueryAsync<TEntity>(query, dynamicParameters, commandType: CommandType.StoredProcedure);
        }


        /// <summary>
        /// Add/Update entity.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="entity">The entity.</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task<TEntity> UpsertWithParaAsync(string query, TEntity entity, object parameters = null)
        {
            IEnumerable<TEntity> entities = await this.UpsertWithParaAsync(query, parameters);

            return entities?.FirstOrDefault();
        }

        /// <summary>
        /// Add/Update entities.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="entities">The entities.</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task<IEnumerable<TEntity>> UpsertWithParaAsync(string query, object parameters = null)
        {
            //DataTable table = GetDataTableAsync(entities);

            DynamicParameters dynamicParameters = new DynamicParameters();

            // add as dynamic parameter if not null and has search keys to filter
            if (parameters != null)
            {
                dynamicParameters.AddDynamicParams(parameters);
            }

            //object tableParameter = new { Values = table };

            //dynamicParameters.AddDynamicParams(tableParameter);

            return await connection.QueryAsync<TEntity>(query, dynamicParameters, commandType: CommandType.StoredProcedure);
        }

        /// <summary>
        /// Removes the asynchronous.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public Task RemoveAsync(object key)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <exception cref="System.NotImplementedException"></exception>
        public void Dispose()
        {
            if (this.connection?.State != ConnectionState.Closed)
            {
                this.connection.Close();
            }

            this.connection?.Dispose();
        }

        private DataTable GetDataTableAsync(IEnumerable<TEntity> entities)
        {
            DataTable dataTable = this.GetDataTableAsync();

            using ObjectReader reader = ObjectReader.Create(entities);
            dataTable.Load(reader);

            return dataTable;
        }

        private DataTable GetDataTableAsync()
        {
            string entityType = typeof(TEntity).Name;
            string query = $"DECLARE @value [dbo].[ud_{entityType}TableType]; SELECT * FROM @value";
            DataTable table = new DataTable();

            using SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            adapter.Fill(table);

            return table;
        }
    }
}
