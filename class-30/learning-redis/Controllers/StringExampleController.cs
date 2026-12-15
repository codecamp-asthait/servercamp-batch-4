using System.Text.Json;
using learning_redis.Dtos;
using StackExchange.Redis;
using Microsoft.AspNetCore.Mvc;

namespace learning_redis.Controllers;

[ApiController]
[Route("string-example")]
public class StringExampleController(IConnectionMultiplexer redis) : ControllerBase
{

    [HttpPost]
    public IActionResult Set(StringExampleRequest request)
    {
        var db = redis.GetDatabase();
        var json = JsonSerializer.Serialize(request.Value);

        db.StringSet(
            request.Key,
            json,
            TimeSpan.FromSeconds(request.TtlSeconds));

        return CreatedAtAction(nameof(Get), new { key = request.Key }, new
        {
            request.Key,
            ExpiresInSeconds = request.TtlSeconds
        });
    }

    [HttpGet("{Key}")]
    public IActionResult Get([FromRoute] string key)
    {
        var db = redis.GetDatabase();

        var raw = db.StringGet(key);
        if (raw.IsNullOrEmpty)
        {
            return NotFound(new { message = "Key not found or expired." });
        }

        var value = JsonSerializer.Deserialize<JsonElement>((string)raw!);
        return Ok(new { key, value });
    }
}