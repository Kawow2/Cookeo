using Domain.Models;
using Domain.Models.Groups;
using Domain.Models.Meals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Infrastructure.Database
{
    public class MineDbContext : DbContext
    {
        public MineDbContext(DbContextOptions<MineDbContext> options) : base(options)
        {
        }


        public DbSet<User> Users { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<MealPreparationStep> MealPreparationSteps { get; set; }
        public DbSet<MealInDay> MealInDays { get; set; }
        public DbSet<Group> Groups { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MealInDay>(entity =>
            {
                entity.HasKey(e => e.Day);

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

                entity.HasOne(u => u.Group)
               .WithMany(g => g.MealInDays)
               .HasForeignKey(u => u.IdGroup)
               .OnDelete(DeleteBehavior.Cascade);

            });

            modelBuilder.Entity<Meal>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd();

                entity.HasMany(m => m.PreparationSteps)
                    .WithOne(p => p.Meal);

                entity.HasOne(u => u.Group)
                .WithMany(g => g.Meals)
                .HasForeignKey(u => u.IdGroup)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MealPreparationStep>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<User>()
                .HasOne(u => u.Group)
                .WithMany(g => g.Users)
                .HasForeignKey(u => u.IdGroup)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
