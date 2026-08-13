using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Domain
{
    public class Organization
    {
        public int OrganizationId { get; set; }
        public string Name { get; set; }
        public string SlugTenant { get; set; }
        // Colección hacia la tabla puente
        public ICollection<Org_Users> OrgUsers { get; set; }
    }
}
