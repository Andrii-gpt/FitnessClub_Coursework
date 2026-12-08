using FitnessClub.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Mvc.Data;

public class FitnessDbContext : DbContext
{
    public FitnessDbContext(DbContextOptions<FitnessDbContext> options) : base(options) { }

    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Workout>()
            .HasOne(w => w.Trainer)
            .WithMany(t => t.Workouts)
            .HasForeignKey(w => w.TrainerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Workout>().Ignore(w => w.EndTime);
        modelBuilder.Entity<Workout>().Ignore(w => w.FreePlaces);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Workout)
            .WithMany(w => w.Bookings)
            .HasForeignKey(b => b.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Member)
            .WithMany(m => m.Bookings)
            .HasForeignKey(b => b.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Booking>()
            .HasIndex(b => new { b.MemberId, b.WorkoutId })
            .IsUnique();

        modelBuilder.Entity<Member>()
            .HasIndex(m => m.Email)
            .IsUnique();
    }
}
