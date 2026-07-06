using Microsoft.AspNetCore.Mvc;
using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

public sealed class OrdersController(IRepository<Order> repository) : CrudController<Order, OrderView>(repository)
{
    protected override Order MapToEntity(OrderView view)
    {
        var order = new Order { CustomerId = view.CustomerId };
        order.Items = [.. view.Items.Select(item => new OrderItem { ProductId = item.ProductId, Quantity = item.Quantity, UnitPrice = item.UnitPrice })];
        return order;
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<Order>> UpdateStatus(Guid id, OrderStatusView view, CancellationToken cancellationToken)
    {
        var order = await Repository.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        order.Status = view.Status;
        return Ok(await Repository.UpdateAsync(id, order, cancellationToken));
    }

    [HttpPost("{id:guid}/cancel")]
    public Task<ActionResult<Order>> Cancel(Guid id, CancellationToken cancellationToken)
    {
        return UpdateStatus(id, new OrderStatusView(OrderStatus.Cancelled), cancellationToken);
    }

    [HttpGet("{id:guid}/invoice")]
    public async Task<IActionResult> Invoice(Guid id, CancellationToken cancellationToken)
    {
        var order = await Repository.GetByIdAsync(id, cancellationToken);
        return order is null ? NotFound() : Ok(new { order.Id, order.CustomerId, order.Status, order.TotalAmount, Message = "PDF invoice generation hook." });
    }
}
