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
        await SeedUsersAsync(context);
        await SeedFitnessPlansAsync(context);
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

        var defaultUser = new Users
        {
            Email = "string@string.com",
            PasswordHash = hasher.HashPassword(null!, "@String123"),
            Name="String",
            RoleID = 1,
            CenterID=1,
            Surname="String",
            Gender=true,
            IsDeleted=false,
            Status="Active"
        };

        /*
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
        */

        // Add MarketUserEntity instances to the model using the non-typed Set<> API to avoid confusion
        // with the domain `Users` type which is used elsewhere in the codebase.
        context.Set<Users>().AddRange(defaultUser);
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: demo users added (Users).");
    }

    private static async Task SeedFitnessPlansAsync(DatabaseContext context)
    {
        if (!await context.FitnessPlans.AnyAsync())
        {
            var plans = new List<FitnessPlans>
            {
                new FitnessPlans
                {
                    Title = "Ultimate Fat Burner",
                    Description = "High-intensity cardio program designed to maximize calorie burn and improve cardiovascular endurance. Great for quick weight loss.",
                    Difficulty = "Intermediate",
                    Price = 29.99f,
                    DailyDurationInMinutes = 45,
                    DurationInWeeks = 4,
                    ReviewsNumber = 0,
                    AverageRating = 0f,
                    CenterID = 1, // Veže se za "Arena fitness centar"
                    FitnessPlanTypeID = 4, // "Weight Loss Program"
                    UserID = 1, // Veže se za "String" usera kojeg si seedao
                    IsDeleted = false,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new FitnessPlans
                {
                    Title = "Strength Foundations",
                    Description = "Perfect for beginners. Learn the basics of weightlifting, form, and build a solid foundation of core and functional strength.",
                    Difficulty = "Beginner",
                    Price = 19.99f,
                    DailyDurationInMinutes = 30,
                    DurationInWeeks = 6,
                    ReviewsNumber = 0,
                    AverageRating = 0f,
                    CenterID = 2, // Veže se za "Perfect Fit Gym"
                    FitnessPlanTypeID = 2, // "Strength Training"
                    UserID = 1,
                    IsDeleted = false,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new FitnessPlans
                {
                    Title = "Advanced Muscle Mass",
                    Description = "Hypertrophy focused program for experienced lifters. Split routines targeting every muscle group for maximum muscle gain.",
                    Difficulty = "Advanced",
                    Price = 49.99f,
                    DailyDurationInMinutes = 60,
                    DurationInWeeks = 8,
                    ReviewsNumber = 0,
                    AverageRating = 0f,
                    CenterID = 1,
                    FitnessPlanTypeID = 5, // "Muscle Gain Program"
                    UserID = 1,
                    IsDeleted = false,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new FitnessPlans
                {
                    Title = "Morning Mobility & Yoga",
                    Description = "Start your day right. This program focuses on dynamic stretching, mobility work, and yoga flows to improve overall flexibility.",
                    Difficulty = "Beginner",
                    Price = 15.00f,
                    DailyDurationInMinutes = 20,
                    DurationInWeeks = 4,
                    ReviewsNumber = 0,
                    AverageRating = 0f,
                    CenterID = 2,
                    FitnessPlanTypeID = 3, // "Flexibility & Mobility"
                    UserID = 1,
                    IsDeleted = false,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new FitnessPlans
                {
                    Title = "Marathon Prep Protocol",
                    Description = "Intensive long-distance running preparation. Includes sprint intervals, tempo runs, and recovery techniques.",
                    Difficulty = "Advanced",
                    Price = 39.99f,
                    DailyDurationInMinutes = 60,
                    DurationInWeeks = 12,
                    ReviewsNumber = 0,
                    AverageRating = 0f,
                    CenterID = 1,
                    FitnessPlanTypeID = 1, // "Cardio Endurance"
                    UserID = 1,
                    IsDeleted = false,
                    CreatedAtUtc = DateTime.UtcNow
                }
            };

            context.FitnessPlans.AddRange(plans);
            await context.SaveChangesAsync();

            Console.WriteLine($"✅ Dynamic seed: {plans.Count} fitness plans added.");
        }
        else
        {
            Console.WriteLine("ℹ️ Dynamic seed: fitness plans already present, skipping.");
        }
    }
}