using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

public sealed class ProductsController(IRepository<Product> repository) : CrudController<Product, ProductView>(repository)
{
    protected override Product MapToEntity(ProductView view)
    {
        return new Product
        {
            Name = view.Name,
            Sku = view.Sku,
            Barcode = view.Barcode,
            Description = view.Description,
            UnitPrice = view.UnitPrice,
            ReorderLevel = view.ReorderLevel,
            CategoryId = view.CategoryId,
            SupplierId = view.SupplierId
        };
    }
}
