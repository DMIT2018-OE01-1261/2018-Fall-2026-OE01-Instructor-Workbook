using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace OLTPWebApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    //Added for DMIT2018
    // Seeding runs when the database is created or updated
    //  (dotnet ef database update, or Update-Database in the Package Manager Console).
    //  Each user is only added if it is not there yet, so running it again is safe.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    => optionsBuilder
        .UseSeeding((context, _) =>
        {
            var roleManager = context.GetService<RoleManager<IdentityRole>>();
            var userManager = context.GetService<UserManager<ApplicationUser>>();
            SeedRolesAsync(roleManager).Wait();
            SeedUsersAsync(userManager).Wait();
        });

    static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        var roleNames = new[] { "Sales Person", "Manager" };

        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }

    static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
    {
        // EmployeeID matches an employee in the OLTP Employee table
        await SeedUserAsync(userManager, "a1d4c7f0-1b2e-4c3d-9e8f-000000000001",
            "admin@oltp.com", "Admin@123", 1, "Nole", "Body", "Sales Person", "Manager");
        await SeedUserAsync(userManager, "a1d4c7f0-1b2e-4c3d-9e8f-000000000009",
            "sales@oltp.com", "Sales@123", 9, "Max", "Smart", "Sales Person");
        await SeedUserAsync(userManager, "a1d4c7f0-1b2e-4c3d-9e8f-000000000011",
            "manager@oltp.com", "Manager@123", 11, "Shirly", "Ujest", "Manager");
    }

    // Creates one user with its roles, and confirms its email so it can log in right away
    static async Task SeedUserAsync(UserManager<ApplicationUser> userManager, string id, string email,
        string password, int employeeID, string firstName, string lastName, params string[] roles)
    {
        if (await userManager.FindByIdAsync(id) != null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            Id = id,
            UserName = email,
            Email = email,
            EmployeeID = employeeID,
            FirstName = firstName,
            LastName = lastName
        };
        await userManager.CreateAsync(user, password);
        foreach (var role in roles)
        {
            await userManager.AddToRoleAsync(user, role);
        }
        await userManager.ConfirmEmailAsync(user, await userManager.GenerateEmailConfirmationTokenAsync(user));
    }
}
