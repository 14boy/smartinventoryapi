namespace SmartInventory.Domain.Models;

public sealed class Supplier : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int LeadTimeDays { get; set; } = 7;
}

public sealed class PurchaseOrder : BaseEntity
{
    public Guid SupplierId { get; set; }
    public DateTimeOffset ExpectedDeliveryDate { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Draft;
}

public sealed class PaymentRecord : BaseEntity
{
    public Guid OrderId { get; set; }
    public PaymentProvider Provider { get; set; } = PaymentProvider.Manual;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
}
