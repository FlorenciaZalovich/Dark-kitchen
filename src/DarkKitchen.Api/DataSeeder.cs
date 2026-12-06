using System;
﻿using DarkKitchen.DataAccess;
using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Api;

public static class DataSeeder
{
    public static void SeedAdmin(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DarkKitchenContext>();
        if(!context.Users.Any(u => u.Role == UserRole.Admin))
        {
            context.Users.Add(new User
            {
                Name = "Admin",
                Surname = "Admin",
                Email = "admin@darkkitchen.com",
                Phone = "+59894000000",
                Password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? "CAMBIAR_PASSWORD_ADMIN_1A!",
                CountryCode = "UY",
                Role = UserRole.Admin
            });
            context.SaveChanges();
        }
    }
}
