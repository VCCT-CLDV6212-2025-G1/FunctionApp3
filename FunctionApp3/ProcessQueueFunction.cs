using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FunctionApp3
{
    public class ProcessQueueFunction
    {
        [Function("ProcessQueue")]
        public void Run(
            [QueueTrigger("transactions-queue", Connection = "AzureWebJobsStorage")] string queueMessage,
            FunctionContext context)
        {
            var logger = context.GetLogger("ProcessQueue");
            logger.LogInformation($"Queue message received: {queueMessage}");
        }
    }
}