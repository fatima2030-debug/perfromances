using Microsoft.AspNetCore.Identity;

namespace Empolyee_PerformanceAPI.Models
{
    public class ApplicationUser
    {
        public class ApplicationUser : IdentityUser
        {
            public string FullName { get; set; }
            public Employee empolyee { get; set }
        }
    }
}
