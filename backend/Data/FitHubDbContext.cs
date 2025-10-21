using Microsoft.EntityFrameworkCore;
using backend.Data.Models;
using backend.Data.Models.Blog;
using backend.Data.Models.Communication;
using backend.Data.Models.Core;
using backend.Data.Models.Store;
using backend.Data.Models.Training;


namespace backend.Data
{
    public class FitHubDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<BlogPosts> BlogPosts { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Comments> Comments { get; set; }
        public DbSet<Reactions> Reactions { get; set; }

        public DbSet<Chats> Chats { get; set; }
        public DbSet<ChatsUsers> ChatsUsers { get; set; }
        public DbSet<Messages> Messages { get; set; }
        public DbSet<Notifications> Notifications { get; set; }

        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<FitnessCenters> FitnessCenters { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<UserBadges> UserBadges { get; set; }
        public DbSet<Users> Users { get; set; }

        public DbSet<CartItems> CartItems { get; set; }
        public DbSet<Carts> Carts { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Payments> Payments { get; set; }
        public DbSet<WishListItems> WishListItems { get; set; }
        public DbSet<WishLists> WishLists { get; set; }

        public DbSet<Enrollments> Enrollments { get; set; }
        public DbSet<Exercises> Exercises { get; set; }
        public DbSet<FitnessPlans> FitnessPlans { get; set; }
        public DbSet<FitnessPlanTypes> FitnessPlanTypes { get; set; }
        public DbSet<Ratings> Ratings { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        public DbSet<UsersFitnessPlanTypes> UsersFitnessPlanTypes { get; set; }
        public DbSet<Workouts> Workouts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserID)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.FitnessCenter)
                .WithMany()
                .HasForeignKey(a => a.CenterID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Carts>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserID)
            .OnDelete(DeleteBehavior.Restrict); 

             modelBuilder.Entity<Carts>()
             .HasOne(c => c.Center)
             .WithMany()
             .HasForeignKey(c => c.CenterID)
             .OnDelete(DeleteBehavior.Restrict); 

          
            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                             .SelectMany(e => e.GetForeignKeys()))
            {
                    relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

    }
}