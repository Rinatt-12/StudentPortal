using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Models;

namespace StudentPortal.Data;

public static class IdentitySeeder
{
    public static readonly string[] Roles = { "Admin", "Student" };

    public static async Task SeedAsync(IServiceProvider sp, IConfiguration config)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        // 1) Рөлдерді бір рет құру (бар болса, қайта құрмайды)
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles)
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        // 2) Admin пайдаланушысы: email/құпиясөз КОДТА ЖАЗЫЛМАЙДЫ, user-secrets немесе орта айнымалысынан оқылады
        var adminEmail = config["Admin:Email"];
        var adminPassword = config["Admin:Password"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
            if (await userManager.FindByEmailAsync(adminEmail) is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail, Email = adminEmail,
                    FirstName = "Admin", LastName = "User", EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, adminPassword);
                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        // 3) Демо студенттер тізімі
        if (!await db.Students.AnyAsync())
        {
            db.Students.AddRange(
                new Student { FullName = "Айдос Серіков", Group = "ИС-21" },
                new Student { FullName = "Дана Нұрланқызы", Group = "ИС-21" },
                new Student { FullName = "Ерлан Бекетов", Group = "ИС-22" });
            await db.SaveChangesAsync();
        }
    }
}
