using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;

namespace TwitterClone.Api.Controllers;

public class AuthController
{
   [Route("api/[controller]")]
   [ApiController]

   public class AuthController : ControllerBase
   {
      //private readonly IUserService _userService; 
      public AuthController(IUserService authService)
      {
         //_userService = userService;
         _authService  = authService; 
         
      }
      
      // payload recently get eu pathano jai ,,sob somoy past method lage na 
      [HttpGet()]

      public IActionResult Login([FromBody] LoginDto loginDto)
      {
         var authResponse = _authService.Login(loginDto);

         if (authResponse is null)
         {
            return Unauthorized();
         }
         return Ok(authResponse);
      }
   }
}