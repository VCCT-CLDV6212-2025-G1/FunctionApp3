using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace FunctionApp3
{
    public class CustomerEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "CustomerData";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }

    public class StoreToTableFunction
    {
        [Function("StoreToTable")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req,
            FunctionContext context)
        {
            var logger = context.GetLogger("StoreToTable");
            var body = await req.ReadAsStringAsync();

            var customer = JsonSerializer.Deserialize<CustomerEntity>(body);
            string connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");

            var tableClient = new TableClient(connectionString, "customers");
            await tableClient.CreateIfNotExistsAsync();
            await tableClient.AddEntityAsync(customer);

            logger.LogInformation($"Stored customer: {customer.Name}");
            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteStringAsync("Customer stored successfully.");
            return response;
        }
    }
}