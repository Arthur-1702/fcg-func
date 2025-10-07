using Azure.Storage.Queues.Models;
using fcg_func_payments;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;

namespace fcg_func_notifications;

public class NotificationsFunction
{
    private readonly ILogger<NotificationsFunction> _logger;

    public NotificationsFunction(ILogger<NotificationsFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(NotificationsFunction))]
    public async Task Run([QueueTrigger("notifications", Connection = "AzureStorage")] QueueMessage message)
    {
        try
        {
            _logger.LogInformation("Processing payment message: {MessageId}", message.MessageId);

            var data = message.MessageText;

            // Simulate notification sending email

            _logger.LogInformation("Notification sent for order {OrderId}", data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message: {MessageId}", message.MessageId);
        }
    }
}

public class NotificationMessage
{
    public string Email { get; set; }
    public int OrderId { get; set; }
}