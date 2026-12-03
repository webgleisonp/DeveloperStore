using DeveloperStore.Domain.Errors;
using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Domain.Entities;

public class Cart : AggregateRoot
{
    private Cart() { CartItems = []; }
    private Cart(Guid id) : base(id) { CartItems = []; }

    public Guid UserId { get; private set; }
    public DateTime CreateDate { get; private set; }
    public bool Active { get; private set; }
    public virtual User User { get; private set; } = null!;
    public virtual ICollection<CartItem> CartItems { get; private set; }

    public static Result<Cart> Create(Guid userId, DateTime createDate)
    {
        var dateResult = ValidateCreateDate(createDate);
        if (dateResult.IsFailure) return Result.Failure<Cart>(dateResult.Error);
        return Result.Success(new Cart(Guid.NewGuid()) { UserId = userId, CreateDate = createDate, Active = true });
    }

    public Result AddItem(CartItem? item)
    {
        if (item is null) return Result.Failure(CartErrors.ItemsRequired);
        item.AttachTo(this);
        CartItems.Add(item);
        return Result.Success();
    }

    public Result SetCreateDate(DateTime value)
    {
        var result = ValidateCreateDate(value);
        if (result.IsSuccess) CreateDate = value;
        return result;
    }

    public Result SetActive(bool value) { Active = value; return Result.Success(); }

    public static Result ValidateCreateDate(DateTime value) =>
        value == default ? Result.Failure(CartErrors.CreateDateRequired) : Result.Success();
}
