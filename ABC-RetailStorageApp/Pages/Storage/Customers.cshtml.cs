using ABC_RetailStorageApp.Models;
using ABC_RetailStorageApp.Services;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ABC_RetailStorageApp.Pages.Storage
{
    public class CustomersModel : PageModel
    {
        private readonly TableStorageService<CustomerEntity> _svc;
        public List<CustomerEntity> Customers { get; set; } = new();

        [BindProperty] public string FirstName { get; set; } = string.Empty;
        [BindProperty] public string LastName { get; set; } = string.Empty;
        [BindProperty] public string Email { get; set; } = string.Empty;

        // Inject the typed Customers TableClient
        public CustomersModel(ICustomersTableClient customersTable)
        {
            _svc = new TableStorageService<CustomerEntity>(customersTable.Client);
        }

        public async Task OnGet()
        {
            await _svc.InitAsync();
            Customers = await _svc.ListAsync();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            await _svc.InitAsync();
            var entity = new CustomerEntity
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email
            };
            await _svc.AddAsync(entity);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string partitionKey, string rowKey)
        {
            await _svc.InitAsync();
            await _svc.DeleteAsync(partitionKey, rowKey);
            return RedirectToPage();
        }
    }
}
