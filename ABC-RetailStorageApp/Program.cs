using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;
using ABC_RetailStorageApp.Models;
using ABC_RetailStorageApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Bind strongly-typed options
var storageSection = builder.Configuration.GetSection("Storage");

// Load connection string from environment variable (preferred)
var connStr = Environment.GetEnvironmentVariable("StorageConnectionString");

// Fallback to appsettings.json only if env var is missing (for dev)
if (string.IsNullOrEmpty(connStr))
{
    connStr = storageSection.GetValue<string>("ConnectionString");
}

var blobContainer = storageSection["BlobContainer"];
var customersTable = storageSection["CustomersTable"];
var productsTable = storageSection["ProductsTable"];
var ordersQueue = storageSection["OrdersQueue"];
var inventoryQueue = storageSection["InventoryQueue"];
var logShare = storageSection["LogShare"];

// Core clients
builder.Services.AddSingleton(new TableServiceClient(connStr));
builder.Services.AddSingleton(new BlobServiceClient(connStr));
builder.Services.AddSingleton(new QueueServiceClient(connStr));
builder.Services.AddSingleton(new ShareServiceClient(connStr));

// Typed TableClients
builder.Services.AddSingleton<ICustomersTableClient>(sp =>
    new CustomersTableClient(sp.GetRequiredService<TableServiceClient>().GetTableClient(customersTable)));

builder.Services.AddSingleton<IProductsTableClient>(sp =>
    new ProductsTableClient(sp.GetRequiredService<TableServiceClient>().GetTableClient(productsTable)));

// Typed QueueClients
builder.Services.AddSingleton<IOrdersQueueClient>(sp =>
    new OrdersQueueClient(sp.GetRequiredService<QueueServiceClient>().GetQueueClient(ordersQueue)));

builder.Services.AddSingleton<IInventoryQueueClient>(sp =>
    new InventoryQueueClient(sp.GetRequiredService<QueueServiceClient>().GetQueueClient(inventoryQueue)));

// Blob container
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<BlobServiceClient>().GetBlobContainerClient(blobContainer));

// File share logs
builder.Services.AddSingleton<FileShareLogService>(sp =>
    new FileShareLogService(sp.GetRequiredService<ShareServiceClient>().GetShareClient(logShare)));

// Razor Pages
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

// Serve blob images
app.MapGet("/blob/{name}", async (string name, BlobServiceClient blobSvc, IConfiguration cfg) =>
{
    var container = blobSvc.GetBlobContainerClient(cfg["Storage:BlobContainer"]!);
    var blob = container.GetBlobClient(name);
    if (!await blob.ExistsAsync()) return Results.NotFound();

    var props = await blob.GetPropertiesAsync();
    var stream = await blob.OpenReadAsync();
    var contentType = props.Value.ContentType ?? "application/octet-stream";
    return Results.File(stream, contentType: contentType);
});

app.Run();

#region Marker interfaces for typed DI
public interface ICustomersTableClient { TableClient Client { get; } }
public interface IProductsTableClient { TableClient Client { get; } }
public interface IOrdersQueueClient { QueueClient Client { get; } }
public interface IInventoryQueueClient { QueueClient Client { get; } }
#endregion

#region Typed wrapper classes
public class CustomersTableClient : ICustomersTableClient
{
    public TableClient Client { get; }
    public CustomersTableClient(TableClient client) => Client = client;
}

public class ProductsTableClient : IProductsTableClient
{
    public TableClient Client { get; }
    public ProductsTableClient(TableClient client) => Client = client;
}

public class OrdersQueueClient : IOrdersQueueClient
{
    public QueueClient Client { get; }
    public OrdersQueueClient(QueueClient client) => Client = client;
}

public class InventoryQueueClient : IInventoryQueueClient
{
    public QueueClient Client { get; }
    public InventoryQueueClient(QueueClient client) => Client = client;
}
#endregion
