using Microsoft.EntityFrameworkCore;
using UserManagement.model;
using UserManagement.service;

namespace UserManagement.data;

public static class SeedData
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        if (!await db.roles.AnyAsync())
        {
            db.roles.Add(new Role { name = "ADMIN" });
            db.roles.Add(new Role { name = "USER" });
            await db.SaveChangesAsync();
        }

        var adminRole = await db.roles.FirstAsync(r => r.name == "ADMIN");
        var userRole  = await db.roles.FirstAsync(r => r.name == "USER");

        if (!await db.users.AnyAsync(u => u.username == "admin01"))
        {
            db.users.Add(new User
            {
                username = "admin01",
                password = hasher.Hash("123456"),
                active = true,
                roleId = adminRole.id
            });
        }

        // user01 (inactive)
        if (!await db.users.AnyAsync(u => u.username == "user01"))
        {
            db.users.Add(new User
            {
                username = "user01",
                password = hasher.Hash("123456"),
                active = false,
                roleId = userRole.id
            });
        }

        await db.SaveChangesAsync();
    }
}
