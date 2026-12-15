using learning_redis.Dtos;
using StackExchange.Redis;
using Microsoft.AspNetCore.Mvc;

namespace learning_redis.Controllers;

[ApiController]
[Route("hash-example")]
public class HashExampleController(IConnectionMultiplexer redis) : ControllerBase
{

    private readonly IDatabase _db = redis.GetDatabase();

    [HttpPost]
    public async Task<IActionResult> Create(HashExampleRequest request)
    {
        var key = $"user:{request.Id}";

        _db.HashSet(key, [
            new HashEntry("name", request.Name),
            new HashEntry("email", request.Email),
            new HashEntry("lastLogin", DateTime.UtcNow.ToString())
        ]);

        await _db.KeyExpireAsync(key, TimeSpan.FromMinutes(30));

        return Ok("User is cached");
    }

    [HttpGet("{id}")]
    public IActionResult GetByKey(string id)
    {
        var key = $"user:{id}";

        var entries = _db.HashGetAll(key)
            .ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return Ok(entries);
    }
}


