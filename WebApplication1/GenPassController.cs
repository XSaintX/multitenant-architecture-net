using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenPassController : ControllerBase
    {

        [HttpGet("hash")]
        public IActionResult CreateEncryptedPass(string password)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            return Ok(new { password, hash });
        }
    }
}
