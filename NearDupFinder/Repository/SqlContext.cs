using System.Text.Json;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Repository;

public class SqlContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Catalogue> Catalogues { get; set; }
    
    public DbSet<Item> Items { get; set; }
    
    public DbSet<Notification> Notifications { get; set; }
    
    public DbSet<AuditLogEntry> AuditLogs { get; set; }

    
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

        
        modelBuilder.Entity<AuditLogEntry>(AuditLogEntryBuilder =>
        {
            AuditLogEntryBuilder.ToTable("AuditLogEntries");

            AuditLogEntryBuilder.HasKey(a => a.Id);

            AuditLogEntryBuilder.Property(a => a.Id)
                .ValueGeneratedOnAdd();

            AuditLogEntryBuilder.Property(a => a.Timestamp)
                .IsRequired();

            AuditLogEntryBuilder.Property(a => a.UserEmail)
                .IsRequired()
                .HasMaxLength(200);

            AuditLogEntryBuilder.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(200);

            AuditLogEntryBuilder.Property(a => a.Details)
                .IsRequired(false);

            AuditLogEntryBuilder.Ignore(a => a.End);
            
        });
        
        modelBuilder.Entity<Catalogue>(catalogueBuilder =>
        {
            catalogueBuilder.Navigation(c => c.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_items");
       
            catalogueBuilder.Navigation(c => c.Clusters)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_clusters");
    
            catalogueBuilder.Navigation(c => c.Pairs)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_pairs");

            catalogueBuilder.HasMany(c => c.Items)
                .WithOne(i => i.Catalogue)
                .HasForeignKey(i => i.CatalogueId)
                .OnDelete(DeleteBehavior.Cascade);

            catalogueBuilder.HasMany(c => c.Clusters)
                .WithOne()
                .HasForeignKey("CatalogueId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            catalogueBuilder.HasMany(c => c.Pairs)
                .WithOne()
                .HasForeignKey("CatalogueId")
                .OnDelete(DeleteBehavior.Cascade);
            
            catalogueBuilder.HasIndex(c => c.Title).IsUnique();
        });
        
        modelBuilder.Entity<Cluster>(clusterBuilder =>
        {
            clusterBuilder.Ignore(c => c.Entry);
            clusterBuilder.Ignore("_entry");
            
            clusterBuilder.HasOne(c => c.Canonical)
                .WithOne()
                .HasForeignKey<Cluster>(c => c.CanonicalItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
            
        });

        
        modelBuilder.Entity<Item>(itemBuilder =>
        {
            itemBuilder.Ignore(i => i.DomainId);
            
        });
        
        modelBuilder.Entity<ClusterItem>(ciBuilder =>
        {
            ciBuilder.HasKey(ci => new { ci.ClusterId, ci.ItemId });

            ciBuilder.HasOne(ci => ci.Cluster)
                .WithMany(c => c.ClusterItems)
                .HasForeignKey(ci => ci.ClusterId)
                .OnDelete(DeleteBehavior.Cascade);

            ciBuilder.HasOne(ci => ci.Item)
                .WithMany(i => i.ClusterItems)
                .HasForeignKey(ci => ci.ItemId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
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
        
        var jsonOptions = new JsonSerializerOptions();

        var jsonListConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, jsonOptions),
            v => JsonSerializer.Deserialize<List<string>>(v, jsonOptions) ?? new List<string>()
        );
        
        var listComparer = new ValueComparer<List<string>>(
            (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
            c => c == null ? 0 : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c == null ? null : c.ToList()
        );
        
        modelBuilder.Entity<PairInfo>(builder =>
        {
            builder.Property(p => p.TokensTitleA)
                .HasConversion(jsonListConverter)
                .Metadata.SetValueComparer(listComparer);

            builder.Property(p => p.TokensTitleB)
                .HasConversion(jsonListConverter)
                .Metadata.SetValueComparer(listComparer);

            builder.Property(p => p.TokensTitleShared)
                .HasConversion(jsonListConverter)
                .Metadata.SetValueComparer(listComparer);

            builder.Property(p => p.TokensDescriptionA)
                .HasConversion(jsonListConverter)
                .Metadata.SetValueComparer(listComparer);

            builder.Property(p => p.TokensDescriptionB)
                .HasConversion(jsonListConverter)
                .Metadata.SetValueComparer(listComparer);

            builder.Property(p => p.TokensDescriptionShared)
                .HasConversion(jsonListConverter)
                .Metadata.SetValueComparer(listComparer);
        });
    }
}