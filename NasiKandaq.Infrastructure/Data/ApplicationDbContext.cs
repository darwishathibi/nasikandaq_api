using NasiKandaq.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using NasiKandaq.Domain.EntityConfigurations;

namespace NasiKandaq.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<BlacklistedToken> BlacklistedTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Apply entity configurations
        modelBuilder.ApplyConfiguration(new AuthConfiguration());
        modelBuilder.ApplyConfiguration(new BlacklistedTokenConfiguration());
        
    }
}