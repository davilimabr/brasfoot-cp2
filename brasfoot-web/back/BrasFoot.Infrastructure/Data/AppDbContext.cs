using BrasFoot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BrasFoot.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamStats> TeamStats => Set<TeamStats>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<PlayerSpec> PlayerSpecs => Set<PlayerSpec>();
    public DbSet<Match> Matches => Set<Match>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Team>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Nome).IsRequired().HasMaxLength(100);
            e.Property(t => t.NomeTecnico).HasMaxLength(100);
        });

        modelBuilder.Entity<TeamStats>(e =>
        {
            e.HasKey(ts => ts.Id);
            e.HasOne(ts => ts.Team)
             .WithOne(t => t.Stats)
             .HasForeignKey<TeamStats>(ts => ts.TeamId);
        });

        modelBuilder.Entity<Player>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Nome).IsRequired().HasMaxLength(100);
            e.HasOne(p => p.Team)
             .WithMany(t => t.Players)
             .HasForeignKey(p => p.TeamId);
        });

        modelBuilder.Entity<PlayerSpec>(e =>
        {
            e.HasKey(ps => ps.Id);
            e.HasOne(ps => ps.Player)
             .WithOne(p => p.Spec)
             .HasForeignKey<PlayerSpec>(ps => ps.PlayerId);
        });

        modelBuilder.Entity<Match>(e =>
        {
            e.HasKey(m => m.Id);
            e.HasOne(m => m.TimeCasa)
             .WithMany(t => t.HomeMatches)
             .HasForeignKey(m => m.TimeCasaId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.TimeFora)
             .WithMany(t => t.AwayMatches)
             .HasForeignKey(m => m.TimeForaId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
