using Microsoft.AspNetCore.Identity;

namespace StudentPortal.Models;

// IdentityUser-ден мұралану: Email, PasswordHash, UserName т.б. дайын; біз тек қосымша өрістерді қосамыз
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
