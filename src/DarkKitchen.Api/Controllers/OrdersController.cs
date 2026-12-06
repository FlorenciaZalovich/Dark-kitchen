using DarkKitchen.Api.Filters;
using DarkKitchen.Api.Models.Orders;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(IOrderService orderService, IUserService userService) : ControllerBase
{
    private readonly IOrderService _orderService = orderService;
    private readonly IUserService _userService = userService;

    [HttpPost]
    [AuthorizationFilter("Client")]
    public IActionResult Create([FromBody] OrderRequest request)
    {
        var requestingUser = (User)HttpContext.Items["user"]!;

        var order = request.ToDomain();
        order.ClientId = requestingUser.Id;

        var created = _orderService.Create(order);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            CreateOrderResponse.FromDomain(created));
    }

    [HttpGet("{id}")]
    [AuthorizationFilter("Dispatcher", "Admin")]
    public IActionResult GetById([FromRoute] int id)
    {
        var order = _orderService.GetById(id);
        var client = _userService.GetById(order.ClientId);
        return Ok(OrderResponse.FromDomain(order, client));
    }

    [HttpGet("mine")]
    [AuthorizationFilter("Client")]
    public IActionResult GetMine(
    [FromQuery] DateTime? dateFrom,
    [FromQuery] DateTime? dateTo,
    [FromQuery] OrderStatus? status)
    {
        var requestingUser = (User)HttpContext.Items["user"]!;
        var orders = _orderService.GetByClientId(requestingUser.Id, dateFrom, dateTo, status);
        var client = _userService.GetById(requestingUser.Id);
        return Ok(orders.Select(o => ClientOrderResponse.FromDomain(o, client)));
    }

    [HttpPut("{id}/status")]
    [AuthorizationFilter("Dispatcher", "Admin")]
    public IActionResult UpdateStatus(
    [FromRoute] int id,
    [FromBody] UpdateOrderStatusRequest request)
    {
        var requestingUser = (User)HttpContext.Items["user"]!;
        var order = _orderService.UpdateStatus(id, request.Status, requestingUser.Role);
        return Ok(OrderStatusResponse.FromDomain(order));
    }

    [HttpPut("{id}/cancel")]
    [AuthorizationFilter("Client")]
    public IActionResult Cancel([FromRoute] int id)
    {
        var requestingUser = (User)HttpContext.Items["user"]!;
        return Ok(OrderStatusResponse.FromDomain(_orderService.CancelOrder(id, requestingUser.Id)));
    }

    [HttpGet]
    [AuthorizationFilter("Dispatcher", "Admin")]
    public IActionResult GetByStatus(
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        [FromQuery] string? address,
        [FromQuery] OrderStatus? status)
    {
        var orders = _orderService.GetByStatus(dateFrom, dateTo, address, status);
        return Ok(orders.Select(o =>
            DispatcherOrderResponse.FromDomain(o, _userService.TryGetById(o.ClientId))));
    }

    [HttpGet("top-products")]
    [AuthorizationFilter("Admin")]
    public IActionResult GetTopProducts(
        [FromQuery] DateTime dateFrom,
        [FromQuery] DateTime dateTo)
    {
        var topProducts = _orderService.GetTopProducts(dateFrom, dateTo);

        return Ok(topProducts.Select(t => new
        {
            t.Product.Code,
            t.Product.Name,
            t.Quantity,
            t.Product.Photos
        }));
    }

    [HttpGet("sales-by-date")]
    [AuthorizationFilter("Admin")]
    public IActionResult GetSalesGroupedByDate(
        [FromQuery] DateTime dateFrom,
        [FromQuery] DateTime dateTo)
    {
        var sales = _orderService.GetSalesGroupedByDate(dateFrom, dateTo);
        return Ok(SalesReportResponse.FromDomain(sales, _userService.GetById));
    }
}
