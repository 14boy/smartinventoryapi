using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

public sealed class WarehousesController(IRepository<Warehouse> repository) : CrudController<Warehouse, WarehouseView>(repository)
{
    protected override Warehouse MapToEntity(WarehouseView view) => new() { Name = view.Name, Location = view.Location };
}
