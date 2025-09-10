using Microsoft.AspNetCore.Identity;

namespace WebToYen.Models
{
    public class AppUser : IdentityUser
    {
        public string RoleId { get; set; }
        public string Token { get; set; }

        // Thông tin địa chỉ
        public string StreetAddress { get; set; }
        public string Ward { get; set; }
        public string District { get; set; }
        public string City { get; set; }
    }
}
