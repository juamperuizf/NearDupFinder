using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Repository;

public class SqlContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Catalogue> Catalogues { get; set; }
    public DbSet<Item> Items { get; set; } //No usado
    
    public DbSet<Notification> Notifications { get; set; }
    
    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
        if (!Database.IsInMemory() && Database.GetPendingMigrations().Any())
        {
            Database.Migrate();
        }
    }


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
        
        
        var rolesConverter = new ValueConverter<HashSet<string>, string>(
            v => string.Join(";", v),
            v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToHashSet()
        );

        var rolesComparer = new ValueComparer<HashSet<string>>(
            (c1, c2) => c1.SetEquals(c2),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => new HashSet<string>(c)
        );

        modelBuilder.Entity<User>()
            .Property(u => u.Roles)
            .HasConversion(rolesConverter)
            .Metadata.SetValueComparer(rolesComparer);

        
        modelBuilder.Entity<Notification>(b =>
        {
            b.ToTable("Notifications");
            b.HasKey(n => n.Id);

            b.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

    }
}