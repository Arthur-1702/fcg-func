using System;
using Microsoft.Data.SqlClient;
using System.Text.Json;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace fcg_func_payments;

public class PaymentsFunction
{
    private readonly ILogger<PaymentsFunction> _logger;
    private readonly string _connectionString = "Server=tcp:fcg-microservices.database.windows.net,1433;Initial Catalog=fcg-orders;Persist Security Info=False;User ID=fiapcloudgames;Password=senha123!;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
    public PaymentsFunction(ILogger<PaymentsFunction> logger, QueueServiceClient queueServiceClient)
    {
        _logger = logger;
    }

    [Function(nameof(PaymentsFunction))]
    public async Task Run([QueueTrigger("payments", Connection = "AzureStorage")] QueueMessage message)
    {
        try
        {
            _logger.LogInformation("Processing payment message: {MessageId}", message.MessageId);

            var data = message.MessageText;

            // Assuming the message text is just the orderId as an integer
            if (!int.TryParse(data, out int orderId))
            {
                _logger.LogError("Invalid orderId in message: {MessageText}", data);
                return;
            }
            
            orderId = int.Parse(data);

            // Simulate payment processing logic here

            // Update order Status = 2 (Paid) where orderId received in database
            await UpdateOrderStatusAsync(orderId);

            // Send message to service bus

            _logger.LogInformation("Payment confirmed for order {OrderId}", data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment message: {MessageId}", message.MessageId);
            throw;
        }
    }

    private async Task UpdateOrderStatusAsync(int orderId)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string updateQuery = "UPDATE [dbo].[Order] SET Status = 2 WHERE OrderId = @OrderId";
            
            using var command = new SqlCommand(updateQuery, connection);
            command.Parameters.AddWithValue("@OrderId", orderId);
            
            var rowsAffected = await command.ExecuteNonQueryAsync();
            
            if (rowsAffected > 0)
            {
                _logger.LogInformation("Order {OrderId} status updated to Paid", orderId);
            }
            else
            {
                _logger.LogWarning("No order found with OrderId {OrderId}", orderId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order status for OrderId {OrderId}", orderId);
            throw;
        }
    }
}