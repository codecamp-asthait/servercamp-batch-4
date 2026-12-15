

using Dukaan.Host.Dtos;
using Microsoft.AspNetCore.Mvc;
using Dukaan.Application.Features.Tenants.Services;
using Dukaan.Application.Features.Tenants.Dtos;

namespace Dukaan.Host.Controllers;

[ApiController]
[Route("[controller]")]
public class TenantsController(ITenantService tenantService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult> Register(RegisterRequest request)
    {
        try
        {
            var result = await tenantService.RegisterMerchantAsync(new RegisterDto(
                request.Email,
                request.PhoneNumber,
                request.Password,
                request.StoreName,
                request.Slug,
                request.Category,
                request.Country
            ));

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}