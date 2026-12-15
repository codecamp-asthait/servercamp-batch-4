using learning_validation_mediatr.Dtos;
using learning_validation_mediatr.Features.Products.Commands;
using learning_validation_mediatr.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace learning_validation_mediatr.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // [HttpGet]
    // public ActionResult<IEnumerable<ProductResponse>> GetAll()
    // {
    //     var products = _productService.GetAll();
    //     return Ok(products);
    // }

    [HttpGet("{id:int}")]
    public ActionResult<ProductResponse> GetById(int id)
    {
        // var product = _productService.GetById(id);
        // if (product is null)
        // {
        //     return NotFound();
        // }

        return Ok();
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(CreateProductCommand command)
    {
        var created = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
