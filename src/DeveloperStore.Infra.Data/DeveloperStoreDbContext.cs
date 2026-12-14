using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace DeveloperStore.Infra.Data;

public sealed class DeveloperStoreDbContext : DbContext, IApplicationDbContext
{
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerAddress> CustomerAddresses { get; set; }
    public DbSet<CustomerContact> CustomerContacts { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Shipping> Shippings { get; set; }

    public DeveloperStoreDbContext(DbContextOptions<DeveloperStoreDbContext> options) : base(options)
    {
    }

    async Task IApplicationDbContext.SaveChangesAsync(CancellationToken cancellationToken)
    {
        FillAuditableFieldsInterceptor();

        await base.SaveChangesAsync(cancellationToken);
    }

    private void FillAuditableFieldsInterceptor()
    {
        var entities = ChangeTracker.Entries()
            .Where(e => e.Entity is ICreatable || e.Entity is IUpdatable || e.Entity is IDeletable);

        foreach (var entityEntry in entities)
        {
            if (entityEntry.State == EntityState.Added && entityEntry.Entity is Entity creatableEntity)
            {
                creatableEntity.SetCreatedAt(DateTimeOffset.UtcNow);
                creatableEntity.SetCreatedBy(Guid.NewGuid()); // Replace with actual user ID if available
            }
            else if (entityEntry.State == EntityState.Modified && entityEntry.Entity is Entity updatableEntity)
            {
                updatableEntity.SetUpdatedAt(DateTimeOffset.UtcNow);
                updatableEntity.SetUpdatedBy(Guid.NewGuid()); // Replace with actual user ID if available
            }
            else if (entityEntry.State == EntityState.Deleted && entityEntry.Entity is Entity deletableEntity)
            {
                deletableEntity.SetDeletedAt(DateTimeOffset.UtcNow);
                deletableEntity.SetDeletedBy(Guid.NewGuid()); // Replace with actual user ID if available
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar todas as configurações de entidades do assembly atual
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeveloperStoreDbContext).Assembly);

        // Definir o schema padrão
        modelBuilder.HasDefaultSchema("public");
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Configurar convenções globais
        configurationBuilder
            .Properties<string>()
            .AreUnicode(false)
            .HaveMaxLength(255);
    }
}
