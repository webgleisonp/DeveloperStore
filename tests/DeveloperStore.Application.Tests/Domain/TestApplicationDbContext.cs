using DeveloperStore.Application.Shared.Abstractions;
using DeveloperStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeveloperStore.Application.Tests.Domain;

public sealed class TestApplicationDbContext(DbContextOptions<TestApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();
    public DbSet<CustomerContact> CustomerContacts => Set<CustomerContact>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Shipping> Shippings => Set<Shipping>();

    public new async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().Ignore(product => product.Rating);
        modelBuilder.Ignore<Cart>();
        modelBuilder.Ignore<CartItem>();
        modelBuilder.Ignore<Customer>();
        modelBuilder.Ignore<CustomerAddress>();
        modelBuilder.Ignore<CustomerContact>();
        modelBuilder.Ignore<Order>();
        modelBuilder.Ignore<OrderItem>();
        modelBuilder.Ignore<Payment>();
        modelBuilder.Ignore<Shipping>();
        modelBuilder.Ignore<DeveloperStore.Domain.ValueObjects.Address>();
        base.OnModelCreating(modelBuilder);
    }
}
