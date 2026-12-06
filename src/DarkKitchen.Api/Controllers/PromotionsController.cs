using DarkKitchen.Api.Filters;
using DarkKitchen.Api.Models.Promotion;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.Api.Controllers;

[ApiController]
[Route("api/promotions")]
public class PromotionsController(IPromotionService promotionService) : ControllerBase
{
    private readonly IPromotionService _promotionService = promotionService;

    [HttpGet]
    [AuthorizationFilter("Client", "Admin")]
    public IActionResult GetActive(
        [FromQuery] DateTime? date,
        [FromQuery] CommercialLine? commercialLine,
        [FromQuery] int? productId)
    {
        var promotions = _promotionService.GetActive(date, commercialLine, productId);
        return Ok(promotions.Select(PromotionResponse.FromDomain));
    }

    [HttpPost]
    [AuthorizationFilter("Admin")]
    public IActionResult Create([FromBody] PromotionRequest request)
    {
        var user = (User)HttpContext.Items["user"]!;
        var created = _promotionService.Create(request.ToPromotion(), request.ProductIds, user.Email);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            PromotionResponse.FromDomain(created));
    }

    [HttpPut("{id}")]
    [AuthorizationFilter("Admin")]
    public IActionResult Update([FromRoute] int id, [FromBody] PromotionRequest request)
    {
        var user = (User)HttpContext.Items["user"]!;
        var updated = _promotionService.Update(id, request.ToPromotion(), request.ProductIds, user.Email);
        return Ok(PromotionResponse.FromDomain(updated));
    }

    [HttpPost("{id}/products")]
    [AuthorizationFilter("Admin")]
    public IActionResult AddProduct([FromRoute] int id, [FromBody] ProductInPromotionRequest request)
    {
        var user = (User)HttpContext.Items["user"]!;
        var updated = _promotionService.AddProduct(id, request.ProductId, user.Email);
        return Ok(PromotionResponse.FromDomain(updated));
    }

    [HttpDelete("{id}/products")]
    [AuthorizationFilter("Admin")]
    public IActionResult RemoveProduct([FromRoute] int id, [FromBody] ProductInPromotionRequest request)
    {
        var user = (User)HttpContext.Items["user"]!;
        var updated = _promotionService.RemoveProduct(id, request.ProductId, user.Email);
        return Ok(PromotionResponse.FromDomain(updated));
    }

    [HttpGet("{id}")]
    [AuthorizationFilter("Admin")]
    public IActionResult GetById([FromRoute] int id)
    {
        var promotion = _promotionService.GetById(id);
        return Ok(PromotionResponse.FromDomain(promotion));
    }

    [HttpDelete("{id}")]
    [AuthorizationFilter("Admin")]
    public IActionResult Delete([FromRoute] int id)
    {
        var user = (User)HttpContext.Items["user"]!;
        _promotionService.Delete(id, user.Email);
        return NoContent();
    }
}
