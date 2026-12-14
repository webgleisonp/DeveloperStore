using DeveloperStore.Domain.Abstractions.Repositories;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DeveloperStore.Infra.Data.Repositories;

internal sealed class CartsRepository(DeveloperStoreDbContext dbContext) : ICartRepository
{
    public async Task CreateCartAsync(Cart cart, CancellationToken cancellationToken)
    {
        await dbContext.AddAsync(cart, cancellationToken);
    }

    public Task UpdateCartAsync(Cart cart, CancellationToken cancellationToken)
    {
        dbContext.Carts.Update(cart);
        
        return Task.CompletedTask;
    }

    public Task DeleteCartAsync(Cart cart, CancellationToken cancellationToken)
    {
        dbContext.Remove(cart);

        return Task.CompletedTask;
    }

    public async Task<Cart> GetCartByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var data = await dbContext.Carts.SingleOrDefaultAsync(c => c.CustomerId == customerId && c.Status == CartStatus.Active, cancellationToken);

        return data!;
    }

    public async Task<Cart> GetCartByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var data = await dbContext.Carts
            .Include(ci => ci.CartItems)
            .SingleOrDefaultAsync(c => c.Id == id, cancellationToken);

        return data!;
    }
}
