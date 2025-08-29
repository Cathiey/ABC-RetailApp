using Azure;
using Azure.Data.Tables;


namespace ABC_RetailStorageApp.Models
{
    public class ProductEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "PRODUCT"; // simple single partition
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageBlobName { get; set; } = string.Empty; // link to Blob
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
