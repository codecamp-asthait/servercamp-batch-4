namespace publisher.Models;

public record LogEntryRequest(string Level, string Service, string Message);

public record LogEntryResponse(
    string Topic,
    int Partition,
    long Offset,
    DateTime Timestamp);