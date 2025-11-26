using FitHub.Domain.Entities.Catalog;
using FitHub.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FitHub.Domain.Entities.Identity;
using FitHub.Domain.Entities.Training;
namespace FitHub.Infrastructure.Database.Seeders;

/// <summary>
/// Dynamic seeder koji se pokreće u runtime-u,
/// obično pri startu aplikacije (npr. u Program.cs).
/// Koristi se za unos demo/test podataka koji nisu dio migracije.
/// </summary>
public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        await context.Database.EnsureCreatedAsync();

        await SeedFitnessCentersAsync(context);
        await SeedFitnessPlanTypes(context);
        await SeedUserRoles(context);
       
        // await SeedProductCategoriesAsync(context);
        // await SeedUsersAsync(context);
    }

    private static async Task SeedFitnessPlanTypes(DatabaseContext context)
    {
        if (!await context.FitnessPlanTypes.AnyAsync())
        {
            context.FitnessPlanTypes.AddRange(
                new FitnessPlanTypes
                {
                    Title="Cardio Endurance"
                },
                new FitnessPlanTypes
                {
                    Title="Strength Training"
                },
                new FitnessPlanTypes
                {
                    Title = "Flexibility & Mobility"
                },
                new FitnessPlanTypes
                {
                    Title = "Weight Loss Program"
                },
                new FitnessPlanTypes
                {
                    Title = "Muscle Gain Program"
                }
                );

            context.FitnessPlanTypes.AddRange();
            await context.SaveChangesAsync();

            Console.WriteLine($"✅ Dynamic seed: fitness plan types added.");
        }
        else
        {
            Console.WriteLine("ℹ️ Dynamic seed: fitness plan types already present, skipping.");
        }
    }

    private static async Task SeedFitnessCentersAsync(DatabaseContext context)
    {
        if (!await context.FitnessCenters.AnyAsync())
        {
            context.FitnessCenters.AddRange(
                new FitnessCenters
                {
                    CenterID = 1,
                    Name = "Arena fitness centar",
                    Location = "Mostar, BH",
                    Capacity = 50,
                    IsDeleted =false
                },
                new FitnessCenters
                {
                    CenterID = 2,
                    Name = "Perfect Fit Gym & Fitness",
                    Location = "Mostar, BH",
                    Capacity = 100,
                    IsDeleted = false
                }
                );


            context.FitnessCenters.AddRange();
            await context.SaveChangesAsync();

            Console.WriteLine($"✅ Dynamic seed: fitness centers added.");
        }
        else
        {
            Console.WriteLine("ℹ️ Dynamic seed: fitness centers already present, skipping.");
        }
    }

    private static async Task SeedUserRoles(DatabaseContext context)
    {
        if (!await context.Roles.AnyAsync())
        {
            context.Roles.AddRange(
                new Roles
                {
                    Name="User"
                },
                new Roles
                {
                    Name = "Admin"
                },
                new Roles
                {
                    Name = "Coach"
                }
                );

            context.Roles.AddRange();
            await context.SaveChangesAsync();

            Console.WriteLine($"✅ Dynamic seed: Roles added.");
        }
        else
        {
            Console.WriteLine("ℹ️ Dynamic seed: Roles already present, skipping.");
        }
    }


    /// <summary>
    /// Kreira demo korisnike ako ih još nema u bazi.
    /// Note: this method previously used MarketUserEntity and the password hasher for that type.
    /// If you want to seed application users (domain `Users`) instead, implement separate seeding
    /// that ensures Roles and FitnessPlanTypes exist first and then create Users referencing those values.
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        // Keep original MarketUserEntity seeding if needed (commented out) or adapt to your domain Users.

        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        var admin = new MarketUserEntity
        {
            Email = "admin@market.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            IsAdmin = true,
            IsEnabled = true,
        };

        var user = new MarketUserEntity
        {
            Email = "manager@market.local",
            PasswordHash = hasher.HashPassword(null!, "User123!"),
            IsManager = true,
            IsEnabled = true,
        };

        var dummyForSwagger = new MarketUserEntity
        {
            Email = "string",
            PasswordHash = hasher.HashPassword(null!, "string"),
            IsEmployee = true,
            IsEnabled = true,
        };
        var dummyForTests = new MarketUserEntity
        {
            Email = "test",
            PasswordHash = hasher.HashPassword(null!, "test123"),
            IsEmployee = true,
            IsEnabled = true,
        };

        // Add MarketUserEntity instances to the model using the non-typed Set<> API to avoid confusion
        // with the domain `Users` type which is used elsewhere in the codebase.
        context.Set<MarketUserEntity>().AddRange(admin, user, dummyForSwagger, dummyForTests);
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: demo users added (MarketUserEntity).");
    }
}