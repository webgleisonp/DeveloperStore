namespace DeveloperStore.Application.Abstractions;

public interface IPagedResultHandler<in T> where T : class
{
    object? GetPropertyValue(T value, string propertyName);
}
