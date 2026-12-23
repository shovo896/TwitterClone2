using Microsoft.AspNetCore.Mvc;
using TwitterClone.Coursework.Application.Dtos;
using TwitterClone.Coursework.Application.Interfaces;

namespace TwitterClone.Api.Controllers;

[ApiController]
[Route("api/v2/users")]
public sealed class CourseworkUsersController(IUserService users, IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public IActionResult GetUsers() => Ok(users.GetAll());
    [HttpPost]
    public ActionResult<UserDto> CreateUser(CreateUserRequest request) { var user = users.Create(request); return user is null ? Conflict("A user with this email already exists.") : CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user); }
    [HttpGet("{id:guid}")]
    public ActionResult<UserDto> GetUserById(Guid id) => users.GetById(id) is { } user ? Ok(user) : NotFound();
    [HttpPut("{id:guid}")]
    public ActionResult<UserDto> UpdateUser(Guid id, UpdateUserRequest request) => users.Update(id, request) is { } user ? Ok(user) : NotFound();
    [HttpDelete("{id:guid}")]
    public IActionResult DeleteUser(Guid id) => users.Delete(id) ? NoContent() : NotFound();
    [HttpGet("app-info")]
    public IActionResult GetAppInfo() => Ok(new { appName = configuration["AppName"], environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production" });
}
