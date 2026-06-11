using Microsoft.EntityFrameworkCore;
using ConnectFour.Core.Models;

namespace ConnectFour.Infrastructure.Data;

public class ApplicationDBContext: DbContext
{
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
        : base(options)
        { }

    public DbSet<User> Users { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<Move> Moves { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Game>()
            .HasOne(g => g.Player1)
            .WithMany(u => u.GamesAsPlayer1)
            .HasForeignKey(g => g.Player1Id)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Game>()
            .HasOne(g => g.Player2)
            .WithMany(u => u.GamesAsPlayer2)
            .HasForeignKey(g => g.Player2Id)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Move>()
           .HasOne(m => m.Player)
           .WithMany(u => u.Moves)
           .HasForeignKey(m => m.GameId);

        modelBuilder.Entity<Move>()
            .HasOne(m => m.Player)
            .WithMany(u => u.Moves)
            .HasForeignKey(m => m.PlayerId);

        modelBuilder.Entity<Game>()
            .HasIndex(g => g.Status);

        modelBuilder.Entity<Game>()
            .HasIndex(g => g.CurrentTurnPlayerId);
    }
}