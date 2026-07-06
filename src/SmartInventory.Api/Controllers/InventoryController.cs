using Microsoft.AspNetCore.Mvc;
using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class InventoryController(IRepository<InventoryItem> inventory, IRepository<StockMovement> movements) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InventoryItem>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await inventory.GetAllAsync(cancellationToken));
    }

    [HttpPost("stock-in")]
    public Task<ActionResult<InventoryItem>> StockIn(StockMovementView view, CancellationToken cancellationToken)
    {
        return ApplyMovement(view with { MovementType = StockMovementType.StockIn }, cancellationToken);
    }

    [HttpPost("stock-out")]
    public Task<ActionResult<InventoryItem>> StockOut(StockMovementView view, CancellationToken cancellationToken)
    {
        return ApplyMovement(view with { MovementType = StockMovementType.StockOut }, cancellationToken);
    }

    [HttpPost("adjustment")]
    public Task<ActionResult<InventoryItem>> Adjustment(StockMovementView view, CancellationToken cancellationToken)
    {
        return ApplyMovement(view with { MovementType = StockMovementType.Adjustment }, cancellationToken);
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<IReadOnlyList<InventoryItem>>> LowStock(int threshold = 10, CancellationToken cancellationToken = default)
    {
        var items = await inventory.GetAllAsync(cancellationToken);
        return Ok(items.Where(item => item.QuantityOnHand <= threshold).ToArray());
    }

    private async Task<ActionResult<InventoryItem>> ApplyMovement(StockMovementView view, CancellationToken cancellationToken)
    {
        var items = await inventory.GetAllAsync(cancellationToken);
        var item = items.FirstOrDefault(entry => entry.ProductId == view.ProductId && entry.WarehouseId == view.WarehouseId)
            ?? await inventory.AddAsync(new InventoryItem { ProductId = view.ProductId, WarehouseId = view.WarehouseId }, cancellationToken);

        item.QuantityOnHand = view.MovementType switch
        {
            StockMovementType.StockIn => item.QuantityOnHand + view.Quantity,
            StockMovementType.StockOut => item.QuantityOnHand - view.Quantity,
            StockMovementType.Adjustment => view.Quantity,
            _ => item.QuantityOnHand
        };

        if (item.QuantityOnHand < 0)
        {
            return BadRequest(new ApiMessage("Insufficient stock."));
        }

        await movements.AddAsync(new StockMovement
        {
            ProductId = view.ProductId,
            WarehouseId = view.WarehouseId,
            MovementType = view.MovementType,
            Quantity = view.Quantity,
            Reason = view.Reason
        }, cancellationToken);

        return Ok(await inventory.UpdateAsync(item.Id, item, cancellationToken));
    }
}
