using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

public sealed class SuppliersController(IRepository<Supplier> repository) : CrudController<Supplier, SupplierView>(repository)
{
    protected override Supplier MapToEntity(SupplierView view) => new() { Name = view.Name, Email = view.Email, Phone = view.Phone, LeadTimeDays = view.LeadTimeDays };
}
