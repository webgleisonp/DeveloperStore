using DeveloperStore.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeveloperStore.Application.Shared;

public static class ApplicationErrors
{
    public static class Pagination
    {
        public static Error InvalidPageNumber => new("InvalidPageNumber", "The page number must be greater than 0.");

        public static Error InvalidPageSize => new("InvalidPageSize", "The page size must be greater than 0.");

        public static Error PageExceedsLimit(int currentPage, int totalPages) => new("PageExceedsLimit", $"The page number {currentPage} exceeds the total number of pages {totalPages}.");
    }
}
