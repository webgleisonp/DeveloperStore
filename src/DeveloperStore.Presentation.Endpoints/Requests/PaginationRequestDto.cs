using Microsoft.AspNetCore.Mvc;

namespace DeveloperStore.Presentation.Endpoints.Requests;

public sealed record PaginationRequestDto(
    [property: FromQuery(Name = "page")] int Page = 1,
    [property: FromQuery(Name = "pageSize")] int PageSize = 20);
