using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TestController : ControllerBase
    {
        private readonly MasterDbContext _context;
        private readonly TenantDbContext _tenantContext;


        public TestController(MasterDbContext context, TenantDbContext tenantContext)
        {
            _context = context;
            _tenantContext = tenantContext;
        }

        [HttpGet("Organizations")]
        public async Task<IActionResult> ListOrganizations()
        {
            var orgs = await _context.Organizations.ToListAsync();
            return Ok(orgs);
        }

        [HttpGet("Projects")]
        public async Task<IActionResult> ListProjects()
        {
            var projects = await _tenantContext.Projects.ToListAsync();
            return Ok(projects);
        }

    }
}
