using System.Data;
using System.Reflection;
using Dapper;
using Dapper.Contrib.Extensions;

namespace Common.Repositories
{
    public class SimpleCrudRepository<T, ID> where T : class
    {
        protected readonly IDbConnection _connection;
        protected readonly string _dbTableName;

        public SimpleCrudRepository(IDbConnection connection)
        {
            _connection = connection;
            _dbTableName = typeof(T).GetCustomAttribute<TableAttribute>()?.Name ?? typeof(T).Name;
        }

        public async Task<T> CreateAsync(T entity)
        {
            await _connection.InsertAsync(entity);
            return entity;
        }

        public async Task<int> DeleteAsync(ID id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null)
                return 0;
            var deleted = await _connection.DeleteAsync(entity);
            return deleted ? 1 : 0;
        }

        public async Task<IEnumerable<T>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _connection.QueryAsync<T>(
                $"SELECT * FROM {_dbTableName} LIMIT @PageSize OFFSET @Offset",
                new { PageSize = pageSize, Offset = (page - 1) * pageSize });
        }

        public async Task<T?> GetByIdAsync(ID id)
        {
            return await _connection.QuerySingleOrDefaultAsync<T>(
                $"SELECT * FROM {_dbTableName} WHERE Id = @Id",
                new { Id = id });
        }

        public async Task<IEnumerable<T>> GetListByCondition(string sql, object? param = null, object? paging = null, object? sorting = null)
        {
            var query = sql;
            var dp = new DynamicParameters();
            if (param != null) dp.AddDynamicParams(param);

            if (sorting != null)
            {
                var sortColumn = sorting.GetType().GetProperty("SortColumn")?.GetValue(sorting)?.ToString();
                var sortDirection = sorting.GetType().GetProperty("SortDirection")?.GetValue(sorting)?.ToString() ?? "ASC";
                if (!string.IsNullOrWhiteSpace(sortColumn))
                    query += $" ORDER BY {sortColumn} {sortDirection}";
            }

            if (paging != null)
            {
                var page = Convert.ToInt32(paging.GetType().GetProperty("Page")?.GetValue(paging) ?? 1);
                var pageSize = Convert.ToInt32(paging.GetType().GetProperty("PageSize")?.GetValue(paging) ?? 10);
                query += $" LIMIT @PageSize OFFSET @Offset";
                dp.Add("PageSize", pageSize);
                dp.Add("Offset", (page - 1) * pageSize);
            }

            return await _connection.QueryAsync<T>(query, dp);
        }

        public async Task<TResult?> GetOneByConditionAsync<TResult>(string query, object? param = null)
        {
            return await _connection.QueryFirstOrDefaultAsync<TResult>(query, param);
        }

        public async Task<T> UpdateAsync(T entity)
        {
            await _connection.UpdateAsync(entity);
            return entity;
        }

        public async Task<int> ExecuteAsync(string query, object? param = null)
        {
            return await _connection.ExecuteAsync(query, param);
        }
    }
}
