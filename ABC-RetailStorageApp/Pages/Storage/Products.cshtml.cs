using ABC_RetailStorageApp.Models;
using ABC_RetailStorageApp.Services;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ABC_RetailStorageApp.Pages.Storage
{
    public class ProductsModel : PageModel
    {
        private readonly TableStorageService<ProductEntity> _tableSvc;
        private readonly BlobStorageService _blobSvc;

        public List<ProductEntity> Products { get; set; } = new();

        [BindProperty] public string Name { get; set; } = string.Empty;
        [BindProperty] public string Sku { get; set; } = string.Empty;
        [BindProperty] public decimal Price { get; set; }
        [BindProperty] public IFormFile? Image { get; set; }

        // Use the typed wrapper instead of raw TableClient
        public ProductsModel(IProductsTableClient wrapper, BlobContainerClient container)
        {
            _tableSvc = new TableStorageService<ProductEntity>(wrapper.Client);
            _blobSvc = new BlobStorageService(container);
        }

        public async Task OnGet()
        {
            await _tableSvc.InitAsync();
            await _blobSvc.InitAsync();
            Products = await _tableSvc.ListAsync();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            await _tableSvc.InitAsync();
            await _blobSvc.InitAsync();

            string blobName = string.Empty;
            if (Image != null && Image.Length > 0)
            {
                blobName = $"{Guid.NewGuid()}-{Image.FileName}";
                using var s = Image.OpenReadStream();
                await _blobSvc.UploadAsync(blobName, s);
            }



            var p = new ProductEntity
            {
                Name = Name,
                Sku = Sku,
                Price = Price,
                ImageBlobName = blobName
            };

            await _tableSvc.AddAsync(p);
            return RedirectToPage();
        }
    }
}
