using Dukaan.Application.Features.Auth.Dtos;
using Dukaan.Application.Features.Auth.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dukaan.Host.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> LoginWithJwt(LoginRequestDTO reqeust)
    {
        try
        {
            var response = await authService.LoginAsync(reqeust);
            return Ok(response);
        }
        catch(UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}