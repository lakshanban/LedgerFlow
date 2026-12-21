using LedgerFlow.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace LedgerFlow.API.Data;

public class LedgerFlowDbContext : DbContext
{
  public LedgerFlowDbContext(
    DbContextOptions<LedgerFlowDbContext> options)
    : base (options)
  {
    
  }

  public DbSet<User> Users => Set<User>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<User>(entity =>
    {
      entity.HasKey(user => user.Id);

      entity.Property(user => user.FirstName)
        .HasMaxLength(100)
        .IsRequired();

      entity.Property(user => user.LastName)
        .HasMaxLength(100)
        .IsRequired();

      entity.Property(user => user.Email)
        .HasMaxLength(256)
        .IsRequired();

      entity.HasIndex(user => user.Email)
        .IsUnique();

      entity.Property(user => user.PasswordHash)
        .IsRequired();

    });
  }
}
