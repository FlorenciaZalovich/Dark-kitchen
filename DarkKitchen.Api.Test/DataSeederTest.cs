using DarkKitchen.DataAccess;
using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DarkKitchen.Api.Test;

[TestClass]
public class DataSeederTest
{
    private IServiceProvider BuildServiceProvider(string dbName)
    {
        var services = new ServiceCollection();
        services.AddDbContext<DarkKitchenContext>(options =>
            options.UseInMemoryDatabase(dbName));
        return services.BuildServiceProvider();
    }

    [TestMethod]
    public void SeedAdmin_WhenNoAdminExists_CreatesAdminUser()
    {
        var provider = BuildServiceProvider("SeedAdmin_CreatesAdmin");
        DataSeeder.SeedAdmin(provider);
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
        var admins = context.Users.Where(u => u.Role == UserRole.Admin).ToList();

        Assert.AreEqual(1, admins.Count);
    }

    [TestMethod]
    public void SeedAdmin_WhenNoAdminExists_AdminHasCorrectEmail()
    {
        var provider = BuildServiceProvider("SeedAdmin_CorrectEmail");
        DataSeeder.SeedAdmin(provider);
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
        var admin = context.Users.Single(u => u.Role == UserRole.Admin);

        Assert.AreEqual("admin@darkkitchen.com", admin.Email);
    }

    [TestMethod]
    public void SeedAdmin_WhenNoAdminExists_AdminHasCorrectRole()
    {
        var provider = BuildServiceProvider("SeedAdmin_CorrectRole");
        DataSeeder.SeedAdmin(provider);

        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
        var admin = context.Users.Single(u => u.Email == "admin@darkkitchen.com");

        Assert.AreEqual(UserRole.Admin, admin.Role);
    }

    [TestMethod]
    public void SeedAdmin_WhenAdminAlreadyExists_DoesNotCreateDuplicate()
    {
        var provider = BuildServiceProvider("SeedAdmin_NoDuplicate");

        using(var scope = provider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
            context.Users.Add(new User
            {
                Name = "ExistingAdmin",
                Surname = "Adm",
                Email = "existing@darkkitchen.com",
                Phone = "+59894111111",
                Password = "Existing@19283746A!",
                CountryCode = "UY",
                Role = UserRole.Admin
            });
            context.SaveChanges();
        }

        DataSeeder.SeedAdmin(provider);
        using var verifyScope = provider.CreateScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
        var adminCount = verifyContext.Users.Count(u => u.Role == UserRole.Admin);

        Assert.AreEqual(1, adminCount);
    }

    [TestMethod]
    public void SeedAdmin_CalledTwice_DoesNotCreateDuplicate()
    {
        var provider = BuildServiceProvider("SeedAdmin_CalledTwice");
        DataSeeder.SeedAdmin(provider);
        DataSeeder.SeedAdmin(provider);
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
        var adminCount = context.Users.Count(u => u.Role == UserRole.Admin);

        Assert.AreEqual(1, adminCount);
    }

    [TestMethod]
    public void SeedAdmin_WhenNoAdminExists_AdminHasCorrectName()
    {
        var provider = BuildServiceProvider("SeedAdmin_CorrectName");

        DataSeeder.SeedAdmin(provider);
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
        var admin = context.Users.Single(u => u.Role == UserRole.Admin);

        Assert.AreEqual("Admin", admin.Name);
        Assert.AreEqual("Admin", admin.Surname);
    }

    [TestMethod]
    public void SeedAdmin_WhenNoAdminExists_AdminHasCorrectCountryCode()
    {
        var provider = BuildServiceProvider("SeedAdmin_CorrectCountry");

        DataSeeder.SeedAdmin(provider);
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
        var admin = context.Users.Single(u => u.Role == UserRole.Admin);

        Assert.AreEqual("UY", admin.CountryCode);
    }

    [TestMethod]
    public void SeedAdmin_WhenOtherUsersExist_OnlyCreatesOneAdmin()
    {
        var provider = BuildServiceProvider("SeedAdmin_WithOtherUsers");

        using(var scope = provider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
            context.Users.AddRange(
                new User
                {
                    Name = "Juan",
                    Surname = "Perez",
                    Email = "juan@mail.com",
                    Phone = "+59894222222",
                    Password = "Pass@19283746B!",
                    CountryCode = "UY",
                    Role = UserRole.Client
                },
                new User
                {
                    Name = "Maria",
                    Surname = "Gomez",
                    Email = "maria@mail.com",
                    Phone = "+59894333333",
                    Password = "Pass@19283746C!",
                    CountryCode = "UY",
                    Role = UserRole.Dispatcher
                });
            context.SaveChanges();
        }

        DataSeeder.SeedAdmin(provider);
        using var verifyScope = provider.CreateScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<DarkKitchenContext>();

        Assert.AreEqual(3, verifyContext.Users.Count());
        Assert.AreEqual(1, verifyContext.Users.Count(u => u.Role == UserRole.Admin));
    }
}
