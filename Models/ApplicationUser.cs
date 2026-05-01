using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    public int TrustScore { get; set; } = 0;
}
