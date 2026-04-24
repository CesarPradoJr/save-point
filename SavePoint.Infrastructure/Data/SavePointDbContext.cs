using Microsoft.EntityFrameworkCore;
using SavePoint.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Infrastructure.Data;
public class SavePointDbContext : DbContext
{
    public SavePointDbContext(DbContextOptions<SavePointDbContext> options) : base(options) { }

    public DbSet<Game> Games { get; set; }
    public DbSet<UserGame> UserGames { get; set; }
    public DbSet<PlaySession> PlaySessions { get; set; }
    public DbSet<GamePlan> GamePlans { get; set; }
    public DbSet<GamePlanItem> GamePlanItems { get; set; }
    public DbSet<MonthlyPlan> MonthlyPlans { get; set; }
    public DbSet<MonthlyPlanItem> MonthlyPlanItems { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<UserGameTag> UserGameTags { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //Game
        modelBuilder.Entity<Game>()
            .HasIndex(g => g.ExternalID)
            .IsUnique();

        //UserGame
        modelBuilder.Entity<UserGame>()
            .HasOne(ug => ug.Game)
            .WithMany(g => g.UserGames)
            .HasForeignKey(ug => ug.GameId);

        //PlaySession
        modelBuilder.Entity<PlaySession>()
            .HasOne(ps => ps.UserGame)
            .WithMany(ug => ug.Sessions)
            .HasForeignKey(ps => ps.UserGameId);

        //GamePlanItem
        modelBuilder.Entity<GamePlanItem>()
            .HasOne(gp => gp.GamePlan)
            .WithMany(p => p.Games)
            .HasForeignKey(gp => gp.GamePlanId);

        modelBuilder.Entity<GamePlanItem>()
            .HasOne(gp => gp.Game)
            .WithMany()
            .HasForeignKey(gp => gp.GameId);

        //Tag
        modelBuilder.Entity<UserGameTag>()
        .HasKey(x => new { x.UserGameId, x.TagId });

        modelBuilder.Entity<UserGameTag>()
            .HasOne(x => x.UserGame)
            .WithMany(x => x.UserGameTags)
            .HasForeignKey(x => x.UserGameId);

        modelBuilder.Entity<UserGameTag>()
            .HasOne(x => x.Tag)
            .WithMany(x => x.UserGameTags)
            .HasForeignKey(x => x.TagId);

        modelBuilder.Entity<Tag>()
            .HasIndex(t => t.Name)
            .IsUnique();
    }

}
