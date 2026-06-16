using Microsoft.AspNetCore.Identity;

namespace VuongThiMyHoa_2380600688.Models
{
    public class User : IdentityUser
    {
        public string? Initials { get; set; }
    }
}
