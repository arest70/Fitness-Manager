using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using fitness_manager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace fitness_manager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Trainer> Trainers => Set<Trainer>();
        public DbSet<TrainerSpecialty> TrainerSpecialties => Set<TrainerSpecialty>();
        public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();
        public DbSet<Achievement> Achievements => Set<Achievement>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // Subscription → Client
            mb.Entity<Subscription>()
              .HasOne(s => s.Client)
              .WithMany(c => c.Subscriptions)
              .HasForeignKey(s => s.ClientId)
              .OnDelete(DeleteBehavior.Restrict);

            // Subscription → Trainer
            mb.Entity<Subscription>()
              .HasOne(s => s.Trainer)
              .WithMany(t => t.Subscriptions)
              .HasForeignKey(s => s.TrainerId)
              .OnDelete(DeleteBehavior.Restrict);

            // Subscription → Plan
            mb.Entity<Subscription>()
              .HasOne(s => s.Plan)
              .WithMany(p => p.Subscriptions)
              .HasForeignKey(s => s.PlanId)
              .OnDelete(DeleteBehavior.Restrict);

            // Trainer → Specialty
            mb.Entity<Trainer>()
              .HasOne(t => t.Specialty)
              .WithMany(s => s.Trainers)
              .HasForeignKey(t => t.SpecialtyId)
              .OnDelete(DeleteBehavior.SetNull);

            // Achievement → Client
            mb.Entity<Achievement>()
              .HasOne(a => a.Client)
              .WithMany()
              .HasForeignKey(a => a.ClientId)
              .OnDelete(DeleteBehavior.Restrict);

            // Achievement → Trainer
            mb.Entity<Achievement>()
              .HasOne(a => a.Trainer)
              .WithMany()
              .HasForeignKey(a => a.TrainerId)
              .OnDelete(DeleteBehavior.Restrict);

            // Decimal precision
            mb.Entity<SubscriptionPlan>()
              .Property(p => p.Price)
              .HasColumnType("decimal(10,2)");
        }
    }

    // Design-time factory для міграцій
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var opt = new DbContextOptionsBuilder<AppDbContext>();
            opt.UseSqlServer(config.GetConnectionString("DefaultConnection"));
            return new AppDbContext(opt.Options);
        }
    }
}
