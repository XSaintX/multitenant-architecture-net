using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Org_Users
    {
        public int Id { get; set; }

        // Foreign key property
        public int UserId { get; set; }

        // Navigation property
        public User User { get; set; }

        // Foreign key property
        public int OrganizationId { get; set; }

        // Navigation property
        public Organization Organization { get; set; }
    }
}
