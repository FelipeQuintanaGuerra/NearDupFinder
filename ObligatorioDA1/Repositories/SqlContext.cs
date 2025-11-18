using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;

namespace Repositories;

public class SqlContext : DbContext
{
    public DbSet<Catalog> Catalogs { get; set; }
    public DbSet<Item>  Items { get; set; } 
    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
        if(!Database.IsInMemory()){ Database.Migrate();}
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }
}