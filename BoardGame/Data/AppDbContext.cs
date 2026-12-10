using BoardGame.Models;
using Microsoft.EntityFrameworkCore;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<BoardGame.Models.BoardGame> BoardGames => Set<BoardGame.Models.BoardGame>();
    public DbSet<BoardGameCategory> BoardGameCategories => Set<BoardGameCategory>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BoardGameCategory>()
            .HasKey(a => new { a.BoardGameId, a.CategoryId });
        modelBuilder.Entity<OrderItem>()
            .HasKey(oi => new { oi.OrderId, oi.BoardGameId });
    }
}
