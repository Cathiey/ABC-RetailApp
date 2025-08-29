using ABC_RetailStorageApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ABC_RetailStorageApp.Pages.Storage
{
    public class OperationsModel : PageModel
    {
        private readonly QueueService _orders;
        private readonly QueueService _inventory;
        private readonly FileShareLogService _logs;

        public List<string> PeekOrders { get; set; } = new();
        public List<string> PeekInventory { get; set; } = new();
        public List<string> Logs { get; set; } = new();

        [BindProperty] public string OrderMessage { get; set; } = "Processing order #123";
        [BindProperty] public string InventoryMessage { get; set; } = "Inventory update: SKU-001";

        // Inject typed clients and log service
        public OperationsModel(
            IOrdersQueueClient ordersClient,
            IInventoryQueueClient inventoryClient,
            FileShareLogService logs)
        {
            _orders = new QueueService(ordersClient.Client);
            _inventory = new QueueService(inventoryClient.Client);
            _logs = logs;
        }

        public async Task OnGet()
        {
            await _orders.InitAsync();
            await _inventory.InitAsync();
            await _logs.InitAsync();

            PeekOrders = await _orders.PeekAsync();
            PeekInventory = await _inventory.PeekAsync();

            // Read logs using the updated method
            Logs = await _logs.ReadLogsAsync();
        }


        public async Task<IActionResult> OnPostSendOrderAsync()
        {
            await _orders.InitAsync();
            await _orders.SendAsync(OrderMessage);
            await _logs.WriteLogAsync($"Sent to orders queue: {OrderMessage}");
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSendInventoryAsync()
        {
            await _inventory.InitAsync();
            await _inventory.SendAsync(InventoryMessage);
            await _logs.WriteLogAsync($"Sent to inventory queue: {InventoryMessage}");
            return RedirectToPage();
        }
    }
}
