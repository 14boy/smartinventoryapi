using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

public sealed class CategoriesController(IRepository<Category> repository) : CrudController<Category, CategoryView>(repository)
{
    protected override Category MapToEntity(CategoryView view) => new() { Name = view.Name, Description = view.Description };
}
