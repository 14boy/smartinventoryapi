using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

public sealed class PaymentsController(IRepository<PaymentRecord> repository) : CrudController<PaymentRecord, PaymentView>(repository)
{
    protected override PaymentRecord MapToEntity(PaymentView view) => new()
    {
        OrderId = view.OrderId,
        Provider = view.Provider,
        Status = view.Status,
        Amount = view.Amount,
        Reference = view.Reference
    };
}
