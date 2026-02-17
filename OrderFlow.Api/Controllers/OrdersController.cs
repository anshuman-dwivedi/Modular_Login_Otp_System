using Microsoft.AspNetCore.Mvc;
using Orders.Application.Interfaces;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(string productName, decimal price)
    {
        await _orderService.CreateOrderAsync(productName, price);
        return Ok("Order Created");
    }

    [HttpGet]
    public async Task<IActionResult> Get(int page = 1, int pageSize = 10)
    {
        var result = await _orderService.GetPagedAsync(page, pageSize);
        return Ok(result);
    }

    [HttpPost("{id}/pay")]
    public async Task<IActionResult> Pay(Guid id)
    {
        await _orderService.PayOrderAsync(id);
        return Ok("Order Paid");
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await _orderService.CancelOrderAsync(id);
        return Ok("Order Cancelled");
    }

}
