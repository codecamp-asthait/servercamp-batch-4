using System.Text.Json;

namespace learning_redis.Dtos;

public record StringExampleRequest(
    string Key,
    JsonElement Value,
    int TtlSeconds
);