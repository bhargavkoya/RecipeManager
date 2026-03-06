using Microsoft.AspNetCore.Http;

namespace RecipeManager.Application.Common.Interfaces;

public interface IImageService
{
    Task<string> UploadImageAsync(IFormFile file, string folder);
    Task DeleteImageAsync(string imageUrl);
}
