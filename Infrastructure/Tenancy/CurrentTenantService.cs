using Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Tenancy
{
    public class CurrentTenantService : ICurrentTenantService
    {
        public string SlugTenant { get; set; }
        public int? OrganizationId { get; set; }
        public string ConnectionString { get; set; }
    }
}
