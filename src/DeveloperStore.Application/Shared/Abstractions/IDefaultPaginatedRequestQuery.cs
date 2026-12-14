namespace DeveloperStore.Application.Shared.Abstractions;

public interface IDefaultPaginatedRequestQuery
{
    int Page { get; }
    int PageSize { get; }
    string Order { get; }
}