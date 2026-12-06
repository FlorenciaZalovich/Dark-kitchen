using DarkKitchen.Api.Filters;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.Api.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController(IFileService fileService) : ControllerBase
{
    private readonly IFileService _fileService = fileService;

    [HttpPost("upload")]
    [AuthorizationFilter("Admin")]
    public async Task<IActionResult> Upload(IFormFile? file)
    {
        var fileName = await _fileService.Upload(file?.OpenReadStream(), file?.FileName, file?.Length ?? 0);
        var url = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";
        return Ok(new { url });
    }

    [HttpDelete("{fileName}")]
    [AuthorizationFilter("Admin")]
    public IActionResult Delete(string fileName)
    {
        _fileService.Delete(fileName);
        return NoContent();
    }
}
