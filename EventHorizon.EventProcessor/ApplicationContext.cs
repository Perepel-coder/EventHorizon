using EventHorizon.Shared.Application.Interfaces;
using EventHorizon.Shared.Models;
using Microsoft.EntityFrameworkCore;
namespace EventHorizon.EventProcessor;

public class ApplicationContext : DbContext, IApplicationDbContext
{
    public DbSet<Event> Events { get; set; }
    public DbSet<Incident> Incidents { get; set; }

    public ApplicationContext() => Database.EnsureCreated();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string dbPath = Path.Combine(Environment.CurrentDirectory, "EventHorizonDB.db");

        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>()
            .HasMany(i => i.Incidents)
            .WithMany(i => i.Events);
    }
}
