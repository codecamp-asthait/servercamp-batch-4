using learning_redis.Dtos;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace learning_redis.Controllers;


[ApiController]
[Route("list-example")]
public class ListExampleController(IConnectionMultiplexer redis) : ControllerBase
{
    private readonly IDatabase _db = redis.GetDatabase();

    [HttpPost]
    public IActionResult AddSearch([FromBody] ListExampleRequest request)
    {
        var key = $"search-history:{request.UserId}";
        _db.ListLeftPush(key, request.Term);
        _db.ListTrim(key, 0, 9);

        return Ok("Ack");
    }

    [HttpGet("search/history")]
    public IActionResult GetHistory([FromQuery] string userId)
    {
        var key = $"search-history:{userId}";
        var items = _db.ListRange(key, 0, -1);

        return Ok(items.Select(item => item.ToString()));
    }
}