using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.IO;

namespace FunctionApp3
{
    public class BlobTriggerFunction
    {
        [Function("BlobTrigger")]
        public void Run(
            [BlobTrigger("customer-files/{name}", Connection = "AzureWebJobsStorage")] Stream blobStream,
            string name,
            FunctionContext context)
        {
            var logger = context.GetLogger("BlobTrigger");
            logger.LogInformation($"Blob processed: {name}");
        }
    }
}