using Application;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Middlewares
{
    public class TenantResolutionMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantResolutionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, MasterDbContext masterContext, ICurrentTenantService tenantService, IConfiguration configuration)
        {
            var path = context.Request.Path.Value ?? string.Empty;

            // Rutas que NO deben pasar por la resolución de tenant
            var excludedPrefixes = new[] { "/api", "/swagger", "/Users", "/favicon.ico" };

            if (excludedPrefixes.Any(prefix => path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            {
                await _next(context);
                return;
            }

            var segments = path?.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (segments == null || segments.Length == 0)
            {
                await _next(context);
                return;
            }

            var slug = segments[0];

            var organization = await masterContext.Organizations
                .FirstOrDefaultAsync(o => o.SlugTenant == slug);

            if (organization == null)
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsJsonAsync(new { message = "Organización no encontrada" });
                return;
            }

            tenantService.SlugTenant = organization.SlugTenant;
            tenantService.OrganizationId = organization.OrganizationId;

            // Construir el connection string dinámicamente
            var baseConnectionString = configuration.GetConnectionString("TenantDbBase");
            tenantService.ConnectionString = baseConnectionString.Replace("{DatabaseName}", $"Tenant_{organization.SlugTenant}");

            await _next(context);
        }
    }
}
