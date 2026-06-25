using GatherUp.API.Models;
using GatherUp.BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GatherUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IPersonService _personService;

        public AuthController(IPersonService personService)
        {
            _personService = personService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var person = _personService.Authenticate(request.Email, request.Password);
            if (person == null)
                return Unauthorized(new { message = "Invalid credentials" });

            return Ok(new
            {
                id = person.Id,
                name = person.Name,
                email = person.Email,
                role = person.Role,
                message = "Login successful"
            });
        }
    }
}
