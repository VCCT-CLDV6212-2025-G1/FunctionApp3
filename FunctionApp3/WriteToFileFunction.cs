using System.IO;
using System.Text;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace FunctionApp3
{
    public class WriteToFileFunction
    {
        private readonly ILogger _logger;

        public WriteToFileFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<WriteToFileFunction>();
        }

        [Function("WriteToFileFunction")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req,
            FunctionContext context)
        {
            _logger.LogInformation("Processing WriteToFileFunction request...");

            string connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("AzureWebJobsStorage not configured.");
                return response;
            }

            string containerName = "output-files";
            string blobName = "output.txt";

            try
            {
                var blobServiceClient = new BlobServiceClient(connectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                await containerClient.CreateIfNotExistsAsync();

                var blobClient = containerClient.GetBlobClient(blobName);
                using var stream = new MemoryStream(Encoding.UTF8.GetBytes("Welcome to Azure Functions!"));
                await blobClient.UploadAsync(stream, overwrite: true);

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("File written to blob storage!");
                return response;
            }
            catch (Exception ex)
            {
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteStringAsync($"Error: {ex.Message}");
                return response;
            }
        }
    }
}