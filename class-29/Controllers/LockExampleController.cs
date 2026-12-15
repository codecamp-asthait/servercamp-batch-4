using learning_redis.Dtos;
using StackExchange.Redis;
using Microsoft.AspNetCore.Mvc;

namespace learning_redis.Controllers;

[ApiController]
[Route("lock-example")]
public class LockExampleController(IConnectionMultiplexer redis) : ControllerBase
{

    private readonly IDatabase _db = redis.GetDatabase();
    private const string StockKey = "inventory:stock";
    private const string LockKey = "lock:inventory";

    [HttpPost("inventory/seed")]
    public IActionResult Seed([FromBody] LockExampleSeedRequest request)
    {
        _db.StringSet(StockKey, request.Count);
        return Ok("Seeded");
    }

    [HttpGet("inventory")]
    public IActionResult GetInventory()
    {
        var raw = _db.StringGet(StockKey);
        var stock = raw.HasValue ? (int)raw : 0;
        return Ok(stock);
    }

    [HttpPost("inventory/decrement")]
    public IActionResult Decrement()
    {
        var token = Guid.NewGuid().ToString();

        bool acquired = _db.LockTake(LockKey, token, TimeSpan.FromSeconds(50));
        if (!acquired) return Conflict(new {message = "Could not acquire lock, Try again."});

        try
        {
            var raw = _db.StringGet(StockKey);
            var stock = raw.HasValue ? (int)raw : 0;

            if (stock <= 0)
            {
                return BadRequest(new { message = "Out of stock." });
            }

            _db.StringSet(StockKey, stock - 1);
        }
        finally
        {
            Thread.Sleep(40000);
            _db.LockRelease(LockKey, token);
        }

        return Ok();
    }
}


