using Microsoft.AspNetCore.Mvc;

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
   }
}