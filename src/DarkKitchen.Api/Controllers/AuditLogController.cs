using DarkKitchen.Api.Filters;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.Api.Controllers;

[ApiController]
[Route("api/audit-logs")]
public class AuditLogController(IAuditLogService auditLogService) : ControllerBase
{
    private readonly IAuditLogService _auditLogService = auditLogService;

    [HttpGet]
    [AuthorizationFilter("Admin")]
    public IActionResult GetAll(
     [FromQuery] DateTime dateFrom,
     [FromQuery] DateTime dateTo,
     [FromQuery] string entityName,
     [FromQuery] int? entityId)
    {
        var logs = _auditLogService.GetAll(dateFrom, dateTo, entityName, entityId);
        return Ok(logs);
    }
}
