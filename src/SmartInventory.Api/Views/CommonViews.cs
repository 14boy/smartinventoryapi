namespace SmartInventory.Api.Views;

public sealed record ApiMessage(string Message);
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
