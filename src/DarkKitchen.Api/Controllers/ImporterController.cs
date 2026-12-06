using DarkKitchen.Api.Filters;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.Api.Controllers;

[ApiController]
[Route("api/importers")]
public class ImporterController(IImporterService importerService) : ControllerBase
{
    private readonly IImporterService _importerService = importerService;

    [HttpGet]
    [AuthorizationFilter("Admin")]
    public IActionResult GetImporters()
    {
        var importers = _importerService.GetImporters();
        return Ok(importers.Select(i => new { i.Name }));
    }

    [HttpPost("{importerName}")]
    [AuthorizationFilter("Admin")]
    public IActionResult ImportProducts([FromRoute] string importerName, IFormFile file)
    {
        var user = (User)HttpContext.Items["user"]!;
        var imported = _importerService.ImportAndSave(importerName, file.OpenReadStream(), user.Email);
        return Ok(new { imported });
    }
}
