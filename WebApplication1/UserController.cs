using Application;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly MasterDbContext _context;
        private readonly ITokenService _tokenService;

        public UserController(MasterDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            {
                return Unauthorized(new { message = "Credenciales inválidas" });
            }

            var tenants = await _context.OrgUsers
                .Where(ou => ou.UserId == user.UserId)
                .Include(ou => ou.Organization)
                .Select(ou => new TenantDTO { SlugTenant = ou.Organization.SlugTenant })
                .ToListAsync();

            var token = _tokenService.GenerateToken(user, tenants);

            return Ok(new
            {
                status = 200,
                statusText = "POST Request successful.",
                data = new
                {
                    accessToken = token,
                    tenants = tenants
                }
            });
        }
    }
}
