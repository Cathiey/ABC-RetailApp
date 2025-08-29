using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;


namespace ABC_RetailStorageApp.Services
{
    public class BlobStorageService
    {
        private readonly BlobContainerClient _container;
        public BlobStorageService(BlobContainerClient container) => _container = container;


        public async Task InitAsync()
        {
            await _container.CreateIfNotExistsAsync(PublicAccessType.None);
        }


        public async Task UploadAsync(string blobName, Stream content)
        {
            var blob = _container.GetBlobClient(blobName);
            await blob.UploadAsync(content, overwrite: true);
        }


        public async Task<List<string>> ListAsync()
        {
            var list = new List<string>();
            await foreach (var item in _container.GetBlobsAsync())
                list.Add(item.Name);
            return list;
        }


        public BlobClient GetBlobClient(string blobName) => _container.GetBlobClient(blobName);
    }
}
