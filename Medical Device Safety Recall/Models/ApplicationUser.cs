using Microsoft.AspNetCore.Identity;

namespace Medical_Device_Safety_Recall.Models
{
    // A user of the system. We extend the built-in IdentityUser (which already has
    // Email, Password hash, UserName ...) with two extra columns.
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Company { get; set; }
    }
}
