using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public interface ICurrentTenantService
    {
        string SlugTenant { get; set; }
        int? OrganizationId { get; set; }
        string ConnectionString { get; set; }
    }
}
