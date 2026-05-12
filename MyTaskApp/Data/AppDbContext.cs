using Microsoft.EntityFrameworkCore;
using MyTaskApp.Models;

namespace MyTaskApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {}

        public DbSet<User> Users{ get; set; }

        public DbSet<TaskItem> Tasks { get; set; }

        // Table ki extra rules 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<User>(entity =>
            {
                // User Tabke ki Rules

                entity.HasIndex(u => u.Email).IsUnique(); // Unique Email hona chahiye

                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100); // No-Null, Max-100 characters

                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);

                entity.Property(u => u.PasswordHash).IsRequired();
            });

            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.Property(t => t.Title).IsRequired().HasMaxLength(200);

                // Description optional hai - Null ho sakta hai
                entity.Property(t => t.Description).HasMaxLength(200);


                // ----------------------------
                // RelationShip - One To Many

                //Ek user ke Many Task ho sakte hain
                //  User Table        Tasks Table
                //  __________        ____________
                //  Id:1        -->    UserId : 1 (Task 1)
                //  Divyansh    -->    UserId : 1 (Task 2)
                //                     UserId : 1 (Task 3)
                //------------------------------

                entity.HasOne(t => t.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
                //
                // User Delete hoga toh -> uske Tasks bhi delete honge


            });
        }
    }
}
