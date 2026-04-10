using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api_RateLimiting.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {

        [HttpPost("login")]
        [EnableRateLimiting("loginPolicy")]
        public IActionResult Login()
        {
            return Ok(new
            {
                Message = "Login Successful",
                Time = DateTime.Now
            });
        }

    }
}
