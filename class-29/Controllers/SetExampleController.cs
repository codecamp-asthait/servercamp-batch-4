using learning_redis.Dtos;
using StackExchange.Redis;
using Microsoft.AspNetCore.Mvc;

namespace learning_redis.Controllers;

[ApiController]
[Route("set-example")]
public class SetExampleController(IConnectionMultiplexer redis) : ControllerBase
{
    private readonly IDatabase _db = redis.GetDatabase();

    private static string TodayKey => $"unique-visitors:{DateTime.UtcNow:yyyy-MM-dd}";

    [HttpPost]
    public IActionResult AddVisitor(SetExampleRequest request)
    {
        var added = _db.SetAdd(TodayKey, request.Ip);

        return Ok(new
        {
            request.Ip,
            Added = added,
            UniqueCount = _db.SetLength(TodayKey)
        });
    }

    [HttpGet("unique-count")]
    public IActionResult GetUniqueCount()
    {
        return Ok(new
        {
            Date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            UniqueCount = _db.SetLength(TodayKey)
        });
    }
}
