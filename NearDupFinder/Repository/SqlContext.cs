using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class SqlContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Catalogue> Catalogues { get; set; }
    public DbSet<Item> Items { get; set; }


    public SqlContext(DbContextOptions<SqlContext> options) : base(options) { }

    //Configuraciones que quiéramos para la base de datos
    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
        base.OnModelCreating(modelBuilder);
    
        modelBuilder.Ignore<AuditLogEntry>();
        
        modelBuilder.Entity<Catalogue>(catalogueBuilder =>
        {
            catalogueBuilder.Navigation(c => c.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_items");

            catalogueBuilder.HasMany(c => c.Items)
                .WithOne(i => i.Catalogue)
                .HasForeignKey(i => i.CatalogueId);
       
            catalogueBuilder.Navigation(c => c.Clusters)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_clusters");
    
            catalogueBuilder.Navigation(c => c.Pairs)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_pairs");

            
            catalogueBuilder.HasMany(c => c.Clusters)
                .WithOne()
                .HasForeignKey("CatalogueId"); 
            
            catalogueBuilder.HasMany(c => c.Pairs)
                .WithOne()
                .HasForeignKey("CatalogueId"); 
        });
       
        modelBuilder.Entity<Cluster>(clusterBuilder =>
        {
            clusterBuilder.Navigation(c => c.Canonical)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_canonical"); 
            
            clusterBuilder.HasOne(c => c.Canonical)
                .WithOne()                   
                .HasForeignKey<Cluster>("CanonicalItemId")
                .IsRequired(false);
        });
        
        modelBuilder.Entity<Item>().Ignore(i => i.DomainId); 
    }
}