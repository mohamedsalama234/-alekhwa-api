using Microsoft.AspNetCore.Identity;

namespace elEkhwaAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
