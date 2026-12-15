using Dukaan.Application.Features.Products.Dtos;
using Dukaan.Application.Features.Products.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dukaan.Host.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(ProductCreationRequestDto request)
    {
        var response = await productService.CreateAsync(request);
        return Ok(response);
    }
}