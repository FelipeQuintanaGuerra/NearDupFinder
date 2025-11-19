using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repositories;

public class SqlContext : DbContext
{
    public DbSet<User> Users { get; set; }
    
    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
        if(!Database.IsInMemory()){ Database.Migrate();}
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }
}