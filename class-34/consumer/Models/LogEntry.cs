namespace consumer.Models;

public record LogEntry(
    DateTime Timestamp,
    string Level,
    string Service,
    string Message,
    int Partition,
    long Offset
);