namespace SmartInventory.Api.Views;

public sealed record CategoryView(string Name, string? Description);
public sealed record ProductView(
    string Name,
    string Sku,
    string? Barcode,
    string? Description,
    decimal UnitPrice,
    int ReorderLevel,
    Guid? CategoryId,
    Guid? SupplierId);

public sealed record ProductImageView(Guid ProductId, string Url, bool IsPrimary);
