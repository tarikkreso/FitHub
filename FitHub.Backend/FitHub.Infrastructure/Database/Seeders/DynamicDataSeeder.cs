using FitHub.Application.Modules.Workout.FitnessPlans;
using FitHub.Domain.Entities.Admin;
using FitHub.Domain.Entities.Blog;
using FitHub.Domain.Entities.Catalog;
using FitHub.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FitHub.Domain.Entities.Identity;
using FitHub.Domain.Entities.Training;
namespace FitHub.Infrastructure.Database.Seeders;

/// <summary>
/// Dynamic seeder that runs at runtime,
/// usually during application startup (e.g., in Program.cs).
/// Used to insert demo/test data that is not part of a migration.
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
        await SeedFitnessPlanVariantsAsync(context);
        await SeedFitnessPlanSessionsAsync(context);
        await SeedReviewsAsync(context);
        await SeedWorkflowsAsync(context);
        await SeedBlogCategoriesAsync(context);
        await SeedBlogPostsAsync(context);
    }

    /// <summary>
    /// Blog categories are a hard requirement, not demo data: BlogPosts.CategoryID is a
    /// required foreign key, so with an empty Categories table no blog post can be created
    /// at all and the admin category pickers have nothing to offer.
    /// </summary>
    private static async Task SeedBlogCategoriesAsync(DatabaseContext context)
    {
        if (await context.Categories.AnyAsync())
            return;

        context.Categories.AddRange(
            NewCategory("Fitness", "Workouts, training splits and gym routines."),
            NewCategory("Nutrition", "Meal planning, macros and supplementation."),
            NewCategory("Wellness", "Recovery, sleep and mental health."),
            NewCategory("Motivation", "Goal setting, habits and success stories."),
            NewCategory("Training Tips", "Technique breakdowns and coaching advice.")
        );

        await context.SaveChangesAsync();
    }

    // CategoryID is an identity column, so it is left at its default and assigned by
    // the database; the property is only set because the entity declares it required.
    private static Categories NewCategory(string title, string description) => new()
    {
        CategoryID = 0,
        Title = title,
        Description = description,
        IsDeleted = false
    };

    private static async Task SeedBlogPostsAsync(DatabaseContext context)
    {
        if (await context.BlogPosts.AnyAsync())
            return;

        var author = await context.Users.FirstOrDefaultAsync(u => u.Email == "admin@fithub.com");
        if (author is null)
            return;

        var categories = await context.Categories
            .Where(c => !c.IsDeleted)
            .ToDictionaryAsync(c => c.Title, c => c);

        if (categories.Count == 0)
            return;

        // Spread the creation dates over the past few months so the admin list's
        // date-range filters have something meaningful to narrow down.
        var now = DateTime.UtcNow;

        var drafts = new (string Category, string Title, string Content, int DaysAgo)[]
        {
            ("Fitness", "Building Your First Training Split",
                "A four-day upper/lower split is the simplest way to cover every major muscle group twice a week without living in the gym. Start with compound lifts, keep the accessory work light, and add weight only once your form holds for every rep.", 90),
            ("Nutrition", "How Much Protein Do You Actually Need?",
                "For most people training three to five times a week, 1.6 to 2.2 grams of protein per kilogram of bodyweight covers recovery comfortably. Spread it across three or four meals rather than chasing a single large serving.", 74),
            ("Wellness", "Why Sleep Beats Any Supplement",
                "No pre-workout compensates for chronic short sleep. Seven to nine hours restores the hormonal balance that drives recovery, appetite regulation and training motivation.", 55),
            ("Training Tips", "Fixing the Three Most Common Squat Errors",
                "Knees caving in, heels lifting, and the chest dropping forward almost always trace back to ankle mobility or a bar position that does not match your build. Film a set from the side before you change anything.", 38),
            ("Motivation", "Consistency Beats Intensity Every Time",
                "Three moderate sessions a week for a year will outperform six brutal weeks followed by burnout. Pick a schedule you can keep during your busiest month, not your calmest one.", 21),
            ("Fitness", "Training Around a Minor Injury",
                "A tweaked shoulder does not mean a lost training block. Work the lower body, keep the injured joint moving through a pain-free range, and rebuild load gradually once symptoms settle.", 9)
        };

        foreach (var draft in drafts)
        {
            if (!categories.TryGetValue(draft.Category, out var category))
                continue;

            context.BlogPosts.Add(new BlogPosts
            {
                UserID = author.UserID,
                User = author,
                Title = draft.Title,
                Content = draft.Content,
                CreatedAtUTC = now.AddDays(-draft.DaysAgo),
                UpdatedAtUTC = null,
                CategoryID = category.CategoryID,
                Category = category,
                IsDeleted = false
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedWorkflowsAsync(DatabaseContext context)
    {
        if (await context.Workflows.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        context.Workflows.AddRange(
            new Workflow
            {
                Key = "welcome-email",
                Title = "New User Welcome Email",
                Subtitle = "Triggered on registration",
                Description = "Sends onboarding instructions to newly registered users.",
                Icon = "email",
                IsActive = true,
                TriggerKey = "email-queue",
                CreatedAtUtc = now
            },
            new Workflow
            {
                Key = "daily-backup",
                Title = "Daily Database Backup",
                Subtitle = "Scheduled every night at 03:00",
                Description = "Creates a database backup snapshot on disk.",
                Icon = "backup",
                IsActive = false,
                TriggerKey = "database-backup",
                CreatedAtUtc = now
            },
            new Workflow
            {
                Key = "report-refresh",
                Title = "Analytics Report Refresh",
                Subtitle = "Triggered before PDF export",
                Description = "Regenerates the reporting dataset used by dashboards and PDF reports.",
                Icon = "analytics",
                IsActive = true,
                TriggerKey = "report-generator",
                CreatedAtUtc = now
            },
            new Workflow
            {
                Key = "media-optimization",
                Title = "Media Library Optimization",
                Subtitle = "Runs after bulk uploads",
                Description = "Compresses uploaded images and refreshes media metadata.",
                Icon = "build",
                IsActive = true,
                TriggerKey = "media-optimizer",
                CreatedAtUtc = now
            });

        await context.SaveChangesAsync();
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

             
        }
        else
        {
             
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

             
        }
        else
        {
             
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
                    Name = "Manager"
                },
                new Roles
                {
                    Name = "Admin"
                }
                );

            context.Roles.AddRange();
            await context.SaveChangesAsync();

             
        }
        else
        {
             
        }
    }


    /// <summary>
    /// Seeds demo users with the active Users aggregate.
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        var hasher = new PasswordHasher<Users>();

        if (!await context.Users.AnyAsync(u => u.Email == "admin@fithub.com"))
        {
            var admin = new Users 
            { 
                Email = "admin@fithub.com", 
                PasswordHash = string.Empty, 
                Name = "Admin", 
                Surname = "User", 
                RoleID = 3, 
                CenterID = 1, 
                Gender = true, 
                IsDeleted = false, 
                Status = "Active" 
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");
            context.Users.Add(admin);
            await context.SaveChangesAsync();
        }

        if (await context.Users.AnyAsync())
            return;

        var users = new List<Users>
        {
            new Users { Email = "string@string.com", PasswordHash = string.Empty, Name="String", Surname="String", RoleID = 1, CenterID=1, Gender=true, IsDeleted=false, Status="Active" },
            new Users { Email = "marko@test.com", PasswordHash = string.Empty, Name="Marko", Surname="Marić", RoleID = 1, CenterID=1, Gender=true, IsDeleted=false, Status="Active" },
            new Users { Email = "ana@test.com", PasswordHash = string.Empty, Name="Ana", Surname="Anić", RoleID = 1, CenterID=2, Gender=false, IsDeleted=false, Status="Active" },
            new Users { Email = "ivan@test.com", PasswordHash = string.Empty, Name="Ivan", Surname="Ivanić", RoleID = 1, CenterID=1, Gender=true, IsDeleted=false, Status="Active" },
            new Users { Email = "jasmina@test.com", PasswordHash = string.Empty, Name="Jasmina", Surname="Jasić", RoleID = 1, CenterID=2, Gender=false, IsDeleted=false, Status="Active" }
        };

        foreach (var user in users)
        {
            var password = user.Email == "string@string.com" ? "@String123" : "Test1234!";
            user.PasswordHash = hasher.HashPassword(user, password);
        }

        context.Set<Users>().AddRange(users);
        await context.SaveChangesAsync();
    }

    private static async Task SeedReviewsAsync(DatabaseContext context)
    {
        if (await context.Reviews.AnyAsync())
        {
             
            return;
        }

        var users = await context.Users.Select(u => u.UserID).ToListAsync();

        var plans = await context.FitnessPlans
            .Select(p => new { p.PlanID, p.CenterID })
            .ToListAsync();

        if (!users.Any() || !plans.Any()) return;

        var reviews = new List<Reviews>();
        var random = new Random();

        foreach (var userId in users)
        {
            var userPlans = plans.OrderBy(x => random.Next()).Take(8).ToList();

            foreach (var plan in userPlans)
            {
                int rating = random.Next(3, 6);

                reviews.Add(new Reviews
                {
                    UserID = userId,
                    FitnessPlanID = plan.PlanID,
                    CenterID = plan.CenterID,
                    Rating = rating,
                    Comment = $"This is an automatically generated review with rating {rating}.",
                    CreatedAtUTC = DateTime.UtcNow,
                    IsDeleted = false
                });
            }
        }

        context.Reviews.AddRange(reviews);
        await context.SaveChangesAsync();

         
    }
    private static async Task SeedFitnessPlanSessionsAsync(DatabaseContext context)
    {
        var plansWithoutSessions = await context.FitnessPlans
            .Where(p => !p.Sessions.Any())
            .ToListAsync();

        foreach (var plan in plansWithoutSessions)
        {
            foreach (var session in FitnessPlanSessionDefaults.Create(plan.Title, plan.DurationInWeeks))
            {
                session.PlanID = plan.PlanID;
                context.FitnessPlanSessions.Add(session);
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedFitnessPlanVariantsAsync(DatabaseContext context)
    {
        var plansWithoutVariants = await context.FitnessPlans
            .Where(p => !p.Variants.Any())
            .ToListAsync();

        foreach (var plan in plansWithoutVariants)
        {
            foreach (var variant in FitnessPlanVariantDefaults.Create(plan.Price))
            {
                variant.PlanID = plan.PlanID;
                context.FitnessPlanVariants.Add(variant);
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedFitnessPlansAsync(DatabaseContext context)
    {
        if (!await context.FitnessPlans.AnyAsync())
        {
            var plans = new List<FitnessPlans>
        {
            // ==========================================================
            // CENTER 1: Arena fitness centar (CenterID = 1)
            // ==========================================================
            new FitnessPlans { Title = "Ultimate Fat Burner", Description = "High-intensity cardio program designed to maximize calorie burn.", Difficulty = "Intermediate", Price = 29.99f, DailyDurationInMinutes = 45, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 4, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Advanced Muscle Mass", Description = "Hypertrophy focused program for experienced lifters.", Difficulty = "Advanced", Price = 49.99f, DailyDurationInMinutes = 60, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 5, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Marathon Prep Protocol", Description = "Intensive long-distance running preparation.", Difficulty = "Advanced", Price = 39.99f, DailyDurationInMinutes = 60, DurationInWeeks = 12, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 1, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "HIIT Cardio Blast", Description = "Short but intense intervals to skyrocket your metabolism.", Difficulty = "Intermediate", Price = 19.99f, DailyDurationInMinutes = 20, DurationInWeeks = 6, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 1, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Powerlifting Basics", Description = "Learn the big three: Squat, Bench, and Deadlift.", Difficulty = "Beginner", Price = 34.99f, DailyDurationInMinutes = 90, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 2, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Core Crusher", Description = "Build a solid foundation and visible abs in just weeks.", Difficulty = "Intermediate", Price = 14.99f, DailyDurationInMinutes = 15, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 2, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Yoga for Lifters", Description = "Increase your mobility and prevent injuries with targeted yoga.", Difficulty = "Beginner", Price = 24.99f, DailyDurationInMinutes = 30, DurationInWeeks = 6, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 3, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "30-Day Shred", Description = "A daily challenge to shed maximum weight in one month.", Difficulty = "Advanced", Price = 44.99f, DailyDurationInMinutes = 40, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 4, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Bulking Season", Description = "Eat big, lift big. A complete guide to gaining size.", Difficulty = "Intermediate", Price = 39.99f, DailyDurationInMinutes = 75, DurationInWeeks = 12, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 5, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Swimming Endurance", Description = "Pool-based workouts to build lung capacity and stamina.", Difficulty = "Intermediate", Price = 19.99f, DailyDurationInMinutes = 45, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 1, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Calisthenics Mastery", Description = "Master your bodyweight with pullups, dips, and muscle-ups.", Difficulty = "Advanced", Price = 29.99f, DailyDurationInMinutes = 60, DurationInWeeks = 10, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 2, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Posture Correction", Description = "Fix rounded shoulders and anterior pelvic tilt.", Difficulty = "Beginner", Price = 15.00f, DailyDurationInMinutes = 20, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 3, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Kettlebell Inferno", Description = "Dynamic kettlebell flows for fat loss and power.", Difficulty = "Intermediate", Price = 24.99f, DailyDurationInMinutes = 35, DurationInWeeks = 6, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 4, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Glute Builder", Description = "Targeted exercises for lower body strength and aesthetics.", Difficulty = "Intermediate", Price = 29.99f, DailyDurationInMinutes = 50, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 5, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Couch to 5K", Description = "The ultimate beginner running program.", Difficulty = "Beginner", Price = 9.99f, DailyDurationInMinutes = 30, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 1, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Olympic Weightlifting", Description = "Snatch and Clean & Jerk techniques for athletes.", Difficulty = "Advanced", Price = 59.99f, DailyDurationInMinutes = 90, DurationInWeeks = 12, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 2, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Active Recovery", Description = "Light movements to perform on your rest days.", Difficulty = "Beginner", Price = 12.99f, DailyDurationInMinutes = 20, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 3, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Low Impact Fat Loss", Description = "Joint-friendly exercises for sustainable weight loss.", Difficulty = "Beginner", Price = 19.99f, DailyDurationInMinutes = 40, DurationInWeeks = 6, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 4, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Lean Muscle Protocol", Description = "Gain muscle without the extra fat.", Difficulty = "Intermediate", Price = 34.99f, DailyDurationInMinutes = 60, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 5, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Iron Man Training", Description = "Swim, bike, and run. Prepare for the ultimate triathlon.", Difficulty = "Advanced", Price = 69.99f, DailyDurationInMinutes = 120, DurationInWeeks = 16, ReviewsNumber = 0, AverageRating = 0f, CenterID = 1, FitnessPlanTypeID = 1, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },

            // ==========================================================
            // CENTER 2: Perfect Fit Gym & Fitness (CenterID = 2)
            // ==========================================================
            new FitnessPlans { Title = "Strength Foundations", Description = "Learn the basics of weightlifting and form.", Difficulty = "Beginner", Price = 19.99f, DailyDurationInMinutes = 30, DurationInWeeks = 6, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 2, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Morning Mobility & Yoga", Description = "Dynamic stretching and yoga flows for flexibility.", Difficulty = "Beginner", Price = 15.00f, DailyDurationInMinutes = 20, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 3, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Sprint Interval Training", Description = "Explosive sprints to build speed and stamina.", Difficulty = "Advanced", Price = 24.99f, DailyDurationInMinutes = 25, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 1, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Upper Body Sculpt", Description = "Focus on chest, back, and arms definition.", Difficulty = "Intermediate", Price = 22.99f, DailyDurationInMinutes = 45, DurationInWeeks = 6, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 2, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Pilates Reformer At Home", Description = "Core stability and control using just a mat.", Difficulty = "Intermediate", Price = 29.99f, DailyDurationInMinutes = 40, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 3, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Keto Weight Loss", Description = "Workout routines designed to pair with a ketogenic diet.", Difficulty = "Intermediate", Price = 34.99f, DailyDurationInMinutes = 50, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 4, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Dumbbell Only Gains", Description = "Build mass at home using only a pair of dumbbells.", Difficulty = "Intermediate", Price = 19.99f, DailyDurationInMinutes = 45, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 5, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Rowing Endurance", Description = "Ergometer workouts for full-body cardiovascular health.", Difficulty = "Intermediate", Price = 14.99f, DailyDurationInMinutes = 30, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 1, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Functional Fitness", Description = "Train your body for daily activities and overall wellness.", Difficulty = "Beginner", Price = 18.99f, DailyDurationInMinutes = 35, DurationInWeeks = 6, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 2, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Stretching for Desk Workers", Description = "Relieve tension from sitting all day.", Difficulty = "Beginner", Price = 9.99f, DailyDurationInMinutes = 15, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 3, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Summer Slimdown", Description = "Get beach-ready with this high-paced fat burning routine.", Difficulty = "Intermediate", Price = 29.99f, DailyDurationInMinutes = 45, DurationInWeeks = 6, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 4, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Bodybuilder Split", Description = "Classic Bro-Split (Chest/Back/Legs/Arms/Shoulders).", Difficulty = "Advanced", Price = 39.99f, DailyDurationInMinutes = 60, DurationInWeeks = 12, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 5, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Trail Running Prep", Description = "Prepare your ankles and lungs for off-road running.", Difficulty = "Intermediate", Price = 24.99f, DailyDurationInMinutes = 50, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 1, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Strongman Basics", Description = "Heavy carries, holds, and odd-object lifting.", Difficulty = "Advanced", Price = 44.99f, DailyDurationInMinutes = 75, DurationInWeeks = 8, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 2, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Gymnastics Rings", Description = "Build incredible core strength with ring exercises.", Difficulty = "Advanced", Price = 34.99f, DailyDurationInMinutes = 45, DurationInWeeks = 10, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 3, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Extreme Weight Cut", Description = "Short-term aggressive protocol for combat sports weigh-ins.", Difficulty = "Advanced", Price = 49.99f, DailyDurationInMinutes = 90, DurationInWeeks = 2, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 4, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Arm Size Builder", Description = "Specialized block to add inches to your biceps and triceps.", Difficulty = "Intermediate", Price = 19.99f, DailyDurationInMinutes = 40, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 5, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Jump Rope Mastery", Description = "Cardio conditioning utilizing only a jump rope.", Difficulty = "Beginner", Price = 12.99f, DailyDurationInMinutes = 20, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 1, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "TRX Suspension Training", Description = "Full body workouts using TRX straps.", Difficulty = "Intermediate", Price = 29.99f, DailyDurationInMinutes = 45, DurationInWeeks = 6, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 2, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow },
            new FitnessPlans { Title = "Deep Tissue Release", Description = "Foam rolling and myofascial release techniques.", Difficulty = "Beginner", Price = 14.99f, DailyDurationInMinutes = 20, DurationInWeeks = 4, ReviewsNumber = 0, AverageRating = 0f, CenterID = 2, FitnessPlanTypeID = 3, UserID = 1, IsDeleted = false, CreatedAtUtc = DateTime.UtcNow }
        };

            context.FitnessPlans.AddRange(plans);
            await context.SaveChangesAsync();

             
        }
        else
        {
             
        }
    }
}
