using Microsoft.AspNetCore.Identity;

namespace Simulation_3.Models
{
    public class AppUser: IdentityUser
    {
        public string FullName { get; set; }
    }
}
