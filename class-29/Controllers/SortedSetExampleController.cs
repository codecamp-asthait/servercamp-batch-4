using learning_redis.Dtos;
using StackExchange.Redis;
using Microsoft.AspNetCore.Mvc;

namespace learning_redis.Controllers;

[ApiController]
[Route("sorted-set-example")]
public class SortedSetExampleController(IConnectionMultiplexer redis) : ControllerBase
{
    private readonly IDatabase _db = redis.GetDatabase();
    private const string Key = "product-views";

    [HttpPost]
    public async Task<IActionResult> RecordView(SortedSetExampleRequest request)
    {
        var newScore = _db.SortedSetIncrement(Key, request.ProductId, 1);
        return Ok($"Product score: {newScore}");
    }

    [HttpGet("top")]
    public IActionResult GetTop()
    {
        var top = _db.SortedSetRangeByRankWithScores(Key, 0, 4, Order.Descending);

        var leaderBoard = top.Select(e => new
        {
            ProductId = e.Element.ToString(), Score = (long)e.Score
        });

        return Ok(leaderBoard);
    }
}


