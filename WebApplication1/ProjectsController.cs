using Application;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1
{
    [ApiController]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly TenantDbContext _tenantContext;

        public ProjectsController(TenantDbContext tenantContext)
        {
            _tenantContext = tenantContext;
        }

        [HttpGet("{slugTenant}/Projects")]
        public async Task<IActionResult> GetProjects(string slugTenant)
        {
            var projects = await _tenantContext.Projects
                .Select(p => new ProjectDTO
                {
                    Id = p.ProjectId,
                    Name = p.Name,
                    Description = p.Description,
                    Duration = p.Duration
                })
                .ToListAsync();

            return Ok(projects);
        }
    }
}