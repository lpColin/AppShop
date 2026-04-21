using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace AppShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadsController : ControllerBase
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

    [HttpPost]
    public async Task<ActionResult<string>> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "没有上传文件" });
        }

        if (file.Length > MaxFileSize)
        {
            return BadRequest(new { message = "文件大小超过5MB" });
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return BadRequest(new { message = "不支持的文件格式" });
        }

        var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        if (!Directory.Exists(uploadsDir))
        {
            Directory.CreateDirectory(uploadsDir);
        }

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsDir, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/{fileName}";
    }

    [HttpDelete("{fileName}")]
    public ActionResult Delete(string fileName)
    {
        var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        var filePath = Path.Combine(uploadsDir, fileName);

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound(new { message = "文件不存在" });
        }

        try
        {
            System.IO.File.Delete(filePath);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "删除失败", error = ex.Message });
        }
    }
}