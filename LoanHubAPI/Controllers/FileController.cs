using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class FileController : ControllerBase
{
    private readonly IBlobStorageService _blobStorageService;

    public FileController(IBlobStorageService blobStorageService)
    {
        _blobStorageService = blobStorageService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Brak pliku.");

        var blobName = $"uploads/{Guid.NewGuid()}-{file.FileName}";

        await _blobStorageService.UploadAsync(blobName, file);

        return Ok(new
        {
            message = "Plik zapisany w Azure Blob Storage",
            blobName = blobName
        });
    }
    
    [HttpGet("list")]
    public async Task<IActionResult> ListFiles()
    {
        var files = new List<string>();

        await foreach (var blob in _blobStorageService.ListBlobsAsync())
        {
            files.Add(blob);
        }

        return Ok(files);
    }
    [HttpGet("view")]
    public IActionResult ViewFile([FromQuery] string blobName)
    {
        if (string.IsNullOrWhiteSpace(blobName))
            return BadRequest("Brak nazwy pliku.");

        var sasLink = _blobStorageService.GenerateSasLink(blobName, TimeSpan.FromMinutes(10));

        return Ok(new { url = sasLink });
    }

    
}
