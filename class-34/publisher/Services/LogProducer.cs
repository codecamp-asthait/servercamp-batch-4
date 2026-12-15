
using System.Text.Json;
using Confluent.Kafka;
using publisher.Models;

namespace publisher.Services;

public class LogProducer : IAsyncDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<LogProducer> _logger;
    private readonly string _topic;

    public LogProducer(IConfiguration configuration, ILogger<LogProducer> logger)
    {
        _topic = configuration["Kafka:Topic"] ?? "logs";
        _logger = logger;

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"],
            Acks = Acks.All,
            EnableIdempotence = true,
            ClientId = "log-producer"
        };


        _producer = new ProducerBuilder<string, string>(producerConfig).Build();
    }

    private static readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public async Task<LogEntryResponse> ProduceAsync(LogEntryRequest request)
    {
        var key = $"{request.Service}-{Guid.NewGuid()}";
        var value = JsonSerializer.Serialize(request, _jsonSerializerOptions);

        var headers = new Headers
        {
            { "producer", [.. "learning-kafka"u8] },
            { "sent-at", System.Text.Encoding.UTF8.GetBytes(DateTime.UtcNow.ToString("O")) }
        };

        var result = await _producer.ProduceAsync(_topic, new Message<string, string>
        {
            Key = key,
            Value = value,
            Headers = headers
        });

        _logger.LogInformation(
            "Produces messaage to topic {Topic}, partition {Partition}, offset {Offset}",
            result.Topic, result.Partition.Value, result.Offset.Value);

        return new LogEntryResponse(
            result.Topic,
            result.Partition.Value,
            result.Offset.Value,
            result.Timestamp.UtcDateTime
        );
    }

    public async ValueTask DisposeAsync()
    {
        _producer.Flush(TimeSpan.FromSeconds(10));
        _producer.Dispose();
    }
}