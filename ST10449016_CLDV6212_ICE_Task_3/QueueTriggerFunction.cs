using Azure;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace ST10449016_CLDV6212_ICE_Task_3
{
    // Table entity class
    public class QueueMessageEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "QueueMessages";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public string MessageText { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ETag ETag { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
    }

    public class QueueTriggerFunction
    {
        private readonly ILogger _logger;

        public QueueTriggerFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<QueueTriggerFunction>();
        }

        [Function("QueueTriggerFunction")]
        public async Task Run([QueueTrigger("myqueue-items", Connection = "AzureWebJobsStorage")] string myQueueItem)
        {
            _logger.LogInformation($"Received queue message: {myQueueItem}");

            // Connect to local Azurite (storage emulator)
            string connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");

            // Create the TableServiceClient
            var serviceClient = new TableServiceClient(connectionString);
            var tableClient = serviceClient.GetTableClient("QueueMessages");

            // Create table if it doesn't exist
            await tableClient.CreateIfNotExistsAsync();

            // Create a new entity from the queue message
            var entity = new QueueMessageEntity
            {
                MessageText = myQueueItem
            };

            // Insert entity into the table
            await tableClient.AddEntityAsync(entity);

            _logger.LogInformation(" Message written to local Table Storage (Azurite)");
        }
    }
}
