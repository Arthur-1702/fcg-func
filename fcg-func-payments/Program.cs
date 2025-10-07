using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Azure;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        // Adicione esta seção para registrar os clientes do Azure SDK
        services.AddAzureClients(clientBuilder =>
        {
            // Pede para registrar o QueueServiceClient usando a connection string
            // que está nas suas configurações (local.settings.json ou App Settings no Azure)
            // com a chave "StorageConnection".
            clientBuilder.AddQueueServiceClient(Environment.GetEnvironmentVariable("AzureStorage"));
        });
    })
    .Build();

host.Run();