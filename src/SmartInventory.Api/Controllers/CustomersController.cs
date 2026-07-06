using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

public sealed class CustomersController(IRepository<Customer> repository) : CrudController<Customer, CustomerView>(repository)
{
    protected override Customer MapToEntity(CustomerView view) => new() { FullName = view.FullName, Email = view.Email, Phone = view.Phone };
}
