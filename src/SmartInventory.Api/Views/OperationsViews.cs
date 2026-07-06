using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Views;

public sealed record WarehouseView(string Name, string Location);
public sealed record StockMovementView(Guid ProductId, Guid WarehouseId, StockMovementType MovementType, int Quantity, string? Reason);
public sealed record CustomerView(string FullName, string Email, string? Phone);
public sealed record AddressView(Guid CustomerId, string Street, string City, string State, string Country);
public sealed record SupplierView(string Name, string Email, string? Phone, int LeadTimeDays);
public sealed record OrderItemView(Guid ProductId, int Quantity, decimal UnitPrice);
public sealed record OrderView(Guid CustomerId, IReadOnlyList<OrderItemView> Items);
public sealed record OrderStatusView(OrderStatus Status);
public sealed record PaymentView(Guid OrderId, PaymentProvider Provider, PaymentStatus Status, decimal Amount, string? Reference);
