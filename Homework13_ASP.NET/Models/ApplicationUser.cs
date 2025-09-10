using Microsoft.AspNetCore.Identity;

namespace MyAuthApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
