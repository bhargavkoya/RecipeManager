using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Application.Common.Interfaces;

namespace RecipeManager.API.Controllers;

[Authorize]
public class MediaController : ApiControllerBase
{
    private readonly IImageService _imageService;

    public MediaController(IImageService imageService)
    {
        _imageService = imageService;
    }

    [HttpPost("upload")]
    public async Task<ActionResult<object>> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        var imageUrl = await _imageService.UploadImageAsync(file, "recipes");
        return Ok(new { url = imageUrl });
    }
}
