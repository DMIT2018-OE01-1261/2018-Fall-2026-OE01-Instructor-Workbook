using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace OLTPWebApp.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    // We can add additional User Fields that become required or not required when a user is created
    public int EmployeeID { get; set; }
    [Required]
    [StringLength(20)]
    public string FirstName { get; set; } = string.Empty;
    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;
}

