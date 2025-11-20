using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repositories;

public class SqlContext : DbContext
{
    public DbSet<Catalog> Catalogs { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Duplicate> Duplicates { get; set; }
    public DbSet<Cluster> Clusters { get; set; }

    

    
    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
        if(!Database.IsInMemory()){ Database.Migrate();}
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }
}