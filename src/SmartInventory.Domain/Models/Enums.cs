namespace SmartInventory.Domain.Models;

public enum UserRole
{
    Admin,
    Manager,
    Staff
}

public enum StockMovementType
{
    StockIn,
    StockOut,
    Adjustment
}

public enum OrderStatus
{
    Draft,
    Confirmed,
    Cancelled,
    Completed
}

public enum PaymentProvider
{
    Manual,
    Paystack,
    Flutterwave,
    Stripe
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Failed,
    Refunded
}
