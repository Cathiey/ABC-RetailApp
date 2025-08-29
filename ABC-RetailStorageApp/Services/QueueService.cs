using Azure.Storage.Queues;


namespace ABC_RetailStorageApp.Services
{
    public class QueueService
    {
        private readonly QueueClient _queue;
        public QueueService(QueueClient queue) => _queue = queue;


        public async Task InitAsync() => await _queue.CreateIfNotExistsAsync();


        public async Task SendAsync(string message) => await _queue.SendMessageAsync(message);


        public async Task<List<string>> PeekAsync(int max = 10)
        {
            var messages = await _queue.PeekMessagesAsync(max);
            return messages.Value.Select(m => m.MessageText).ToList();
        }
    }
}
