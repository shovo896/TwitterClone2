using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public ActionResult<AuthResponseDto> Register(RegisterDto request) =>
        auth.Register(request) is { } result
            ? CreatedAtAction(nameof(Me), result)
            : Conflict("An account with that email already exists.");

    [AllowAnonymous]
    [HttpPost("login")]
    public ActionResult<AuthResponseDto> Login(LoginDto request) =>
        auth.Login(request) is { } result ? Ok(result) : Unauthorized();

    [Authorize]
    [HttpGet("me")]
    public ActionResult<UserDto> Me() =>
        Guid.TryParse(User.FindFirst("sub")?.Value, out var id) &&
        auth.GetUser(id) is { } user ? Ok(user) : Unauthorized();
}
