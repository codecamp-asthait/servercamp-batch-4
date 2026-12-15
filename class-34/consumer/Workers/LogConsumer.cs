using System.Text.Json;
using Confluent.Kafka;
using consumer.Models;

namespace consumer.Workers;

public class LogConsumer : BackgroundService
{

    private readonly IConsumer<string, string> _consumer;
    private readonly ILogger<LogConsumer> _logger;
    private readonly string _topic;

    public LogConsumer(IConfiguration configuration, ILogger<LogConsumer> logger)
    {
        _topic = configuration["Kafka:Topic"] ?? "logs";
        _logger = logger;

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
            GroupId = configuration["Kafka:ConsumerGroup"] ?? "log-consumer-group",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            ClientId = $"log-consumer-{Environment.MachineName}"
        };

        _consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_topic);
        _logger.LogInformation("Consumer started, subscribed to topic: {Topic}", _topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = _consumer.Consume(stoppingToken);

                    var json = JsonDocument.Parse(result.Message.Value);

                    var level = TryGetString(json.RootElement, "level");
                    var service = TryGetString(json.RootElement, "service");
                    var message = TryGetString(json.RootElement, "message");

                    var logEntry = new LogEntry(
                        result.Message.Timestamp.UtcDateTime,
                        level,
                        service,
                        message,
                        result.Partition.Value,
                        result.Offset.Value
                    );

                    var color = logEntry.Level?.ToLower() switch
                    {
                        "INFO" => ConsoleColor.Green,
                        "WARN" => ConsoleColor.Yellow,
                        "ERROR" => ConsoleColor.Red,
                        "DEBUG" => ConsoleColor.Gray,
                        _ => ConsoleColor.White
                    };

                    Console.ForegroundColor = color;
                    Console.WriteLine(
                        "[{0:HH:mm:ss.fff}] [{1,-5}] [{2,-15}] Partition:{3} Offset:{4} | {5}",
                        logEntry.Timestamp,
                        logEntry.Level,
                        logEntry.Service,
                        logEntry.Partition,
                        logEntry.Offset,
                        logEntry.Message
                    );
                    Console.ResetColor();

                    _consumer.Commit(result);
                    _logger.LogInformation(
                        "Committed offset: {Offset} for partition: {Partition}",
                        result.Offset.Value, result.Partition.Value);
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Kafka consumer error: {Error}", ex.Error.Reason);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Kafka JSON parsing error: {Error}", ex.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Kafka unexpected error: {Error}", ex.Message);
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Consumer is stopping due to cancellation.");
        }
        finally
        {
            _consumer.Close();
            _logger.LogInformation("Consumer closed.");
        }
    }


    private string TryGetString(JsonElement element, string propertyName)
    {
        foreach (var prop in element.EnumerateObject())
        {
            if (string.Equals(prop.Name, propertyName, StringComparison.OrdinalIgnoreCase))
            {
                return prop.Value.GetString() ?? string.Empty;
            }
        }

        return null;
    }

    public override void Dispose()
    {
        _consumer?.Dispose();
        base.Dispose();
    }
}