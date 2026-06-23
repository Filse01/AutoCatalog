using System.Reflection;
using AutoCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoCatalog.Data;

public class AutoCatalogDbContext : DbContext
{
    public AutoCatalogDbContext(DbContextOptions<AutoCatalogDbContext> options)
        : base(options)
    {

    }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Body> Bodies { get; set; }
    public DbSet<Generation>  Generations { get; set; }
    public DbSet<Trim> Trims { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}