using Microsoft.AspNetCore.Mvc;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReportsController(
    IRepository<Order> orders,
    IRepository<InventoryItem> inventory,
    IRepository<PaymentRecord> payments) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var orderList = await orders.GetAllAsync(cancellationToken);
        var inventoryList = await inventory.GetAllAsync(cancellationToken);
        var paymentList = await payments.GetAllAsync(cancellationToken);
        return Ok(new
        {
            TotalOrders = orderList.Count,
            TotalRevenue = paymentList.Where(payment => payment.Status == PaymentStatus.Paid).Sum(payment => payment.Amount),
            LowStockItems = inventoryList.Count(item => item.QuantityOnHand <= 10)
        });
    }

    [HttpGet("sales")]
    public async Task<IActionResult> Sales(CancellationToken cancellationToken) => Ok(await orders.GetAllAsync(cancellationToken));

    [HttpGet("inventory")]
    public async Task<IActionResult> Inventory(CancellationToken cancellationToken) => Ok(await inventory.GetAllAsync(cancellationToken));

    [HttpGet("export/pdf")]
    public IActionResult ExportPdf() => Ok(new { Message = "PDF export hook. Add QuestPDF or iText for production PDF generation." });

    [HttpGet("export/excel")]
    public IActionResult ExportExcel() => Ok(new { Message = "Excel export hook. Add ClosedXML or EPPlus for production Excel generation." });
}
