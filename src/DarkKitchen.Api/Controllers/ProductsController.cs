using DarkKitchen.Api.Filters;
using DarkKitchen.Api.Models.Products;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    [HttpGet]
    [AuthorizationFilter("Client", "Admin")]
    public IActionResult GetAll(
        [FromQuery] string? name,
        [FromQuery] CommercialLine? commercialLine,
        [FromQuery] List<Category>? categories)
    {
        var products = _productService.GetAll(name, commercialLine, categories);
        return Ok(products.Select(ProductResponse.FromDomain));
    }

    [HttpPost]
    [AuthorizationFilter("Admin")]
    public IActionResult Create([FromBody] ProductRequest request)
    {
        var user = (User)HttpContext.Items["user"]!;
        var created = _productService.Create(request.ToDomain(), user.Email);
        return Created(string.Empty, ProductResponse.FromDomain(created));
    }

    [HttpPut("{id}")]
    [AuthorizationFilter("Admin")]
    public IActionResult Update([FromRoute] int id, [FromBody] ProductRequest request)
    {
        var user = (User)HttpContext.Items["user"]!;
        var updated = _productService.Update(id, request.ToDomain(), user.Email);
        return Ok(ProductResponse.FromDomain(updated));
    }

    [HttpDelete("{id}")]
    [AuthorizationFilter("Admin")]
    public IActionResult Delete([FromRoute] int id)
    {
        var user = (User)HttpContext.Items["user"]!;
        _productService.Delete(id, user.Email);
        return NoContent();
    }
}
