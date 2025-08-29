using Azure;
using Azure.Data.Tables;


namespace ABC_RetailStorageApp.Services
{
    public class TableStorageService<T> where T : class, ITableEntity, new()
    {
        private readonly TableClient _table;
        public TableStorageService(TableClient table) => _table = table;


        public async Task InitAsync()
        {
            await _table.CreateIfNotExistsAsync();
        }


        public async Task AddAsync(T entity) => await _table.AddEntityAsync(entity);


        public async Task<List<T>> ListAsync()
        {
            var list = new List<T>();
            await foreach (var e in _table.QueryAsync<T>())
                list.Add(e);
            return list;
        }


        public async Task DeleteAsync(string partitionKey, string rowKey) =>
        await _table.DeleteEntityAsync(partitionKey, rowKey, ETag.All);
    }
}
