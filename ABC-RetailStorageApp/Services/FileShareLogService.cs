using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;

namespace ABC_RetailStorageApp.Services
{
    public class FileShareLogService
    {
        private readonly ShareClient _share;
        private ShareDirectoryClient _logDir;

        public FileShareLogService(ShareClient share) => _share = share;

        /// <summary>
        /// Ensure the share and "logs" subdirectory exist
        /// </summary>
        public async Task InitAsync()
        {
            await _share.CreateIfNotExistsAsync();
            var root = _share.GetRootDirectoryClient();
            _logDir = root.GetSubdirectoryClient("logs");
            await _logDir.CreateIfNotExistsAsync();
        }

        /// <summary>
        /// Write a log entry as a unique text file
        /// </summary>
        public async Task WriteLogAsync(string message)
        {
            if (_logDir == null) await InitAsync();

            var fileName = $"log-{DateTime.UtcNow:yyyyMMdd-HHmmssfff}.txt";
            var file = _logDir.GetFileClient(fileName);

            var bytes = System.Text.Encoding.UTF8.GetBytes($"{DateTime.UtcNow:o} - {message}\n");

            await file.CreateAsync(bytes.Length);
            using var ms = new MemoryStream(bytes);
            await file.UploadAsync(ms);
        }

        /// <summary>
        /// Read all log files as a list of strings
        /// </summary>
        public async Task<List<string>> ReadLogsAsync()
        {
            if (_logDir == null) await InitAsync();

            var logs = new List<string>();

            await foreach (var item in _logDir.GetFilesAndDirectoriesAsync())
            {
                if (item.IsDirectory) continue;

                var file = _logDir.GetFileClient(item.Name);
                try
                {
                    // Use DownloadAsync instead of DownloadToAsync
                    var downloadInfo = await file.DownloadAsync();
                    using var stream = downloadInfo.Value.Content;
                    using var reader = new StreamReader(stream);
                    logs.Add(await reader.ReadToEndAsync());
                }
                catch
                {
                    // Skip files that cannot be read
                }
            }

            return logs;
        }

    }
}
