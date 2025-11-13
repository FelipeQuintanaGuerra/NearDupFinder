using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repositories;

public class SqlContext : DbContext
{
    public DbSet<Catalog> Catalogs { get; set; }
    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
}