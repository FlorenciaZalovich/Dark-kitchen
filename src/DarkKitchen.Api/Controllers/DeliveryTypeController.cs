using DarkKitchen.Api.Filters;
using DarkKitchen.Api.Models.Delivery;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.Api.Controllers;

[ApiController]
[Route("api/delivery-types")]
public class DeliveryTypeController(IDeliveryTypeService deliveryTypeService) : ControllerBase
{
    private readonly IDeliveryTypeService _deliveryTypeService = deliveryTypeService;

    [HttpGet]
    [AuthorizationFilter("Client", "Dispatcher", "Admin")]
    public IActionResult GetAll()
    {
        var deliveryTypes = _deliveryTypeService.GetAll();
        return Ok(deliveryTypes.Select(DeliveryTypeResponse.FromDomain));
    }

    [HttpPost]
    [AuthorizationFilter("Admin")]
    public IActionResult Create([FromBody] DeliveryTypeRequest request)
    {
        var deliveryType = _deliveryTypeService.Create(request.ToDomain());
        return CreatedAtAction(nameof(GetAll), DeliveryTypeResponse.FromDomain(deliveryType));
    }

    [HttpPut("{id}")]
    [AuthorizationFilter("Admin")]
    public IActionResult Update(int id, [FromBody] DeliveryTypeRequest request)
    {
        var deliveryType = _deliveryTypeService.Update(id, request.ToDomain());
        return Ok(DeliveryTypeResponse.FromDomain(deliveryType));
    }
}
