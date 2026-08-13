using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class User
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        // Colección hacia la tabla puente
        public ICollection<Org_Users> OrgUsers { get; set; }

    }
}
