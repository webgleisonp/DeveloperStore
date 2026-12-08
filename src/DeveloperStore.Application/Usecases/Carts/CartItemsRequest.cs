namespace DeveloperStore.Application.Usecases.Carts;

public sealed record CartItemsRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal ItemPrice { get; set; }

    public bool IsValid()
    {
        return ProductId != Guid.Empty && Quantity > 0 && ItemPrice > 0;
    }

    public AddItemToCartCommand ToCommand(Guid id)
    {
        return new AddItemToCartCommand(id, ProductId, Quantity, ItemPrice);
    }
}