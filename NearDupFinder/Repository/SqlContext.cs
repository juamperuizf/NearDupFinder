using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class SqlContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Catalogue> Catalogues { get; set; }
    public DbSet<Item> Items { get; set; }


    public SqlContext(DbContextOptions<SqlContext> options) : base(options) {}

    //Configuraciones que quiéramos para la base de datos
    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Ignore<AuditLogEntry>();


    }
}