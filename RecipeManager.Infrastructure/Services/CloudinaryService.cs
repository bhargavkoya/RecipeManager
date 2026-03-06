using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using RecipeManager.Application.Common.Interfaces;

namespace RecipeManager.Infrastructure.Services;

public class CloudinaryService : IImageService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryService(IConfiguration configuration)
    {
        var account = new Account(
            configuration["Cloudinary:CloudName"],
            configuration["Cloudinary:ApiKey"],
            configuration["Cloudinary:ApiSecret"]
        );

        _cloudinary = new Cloudinary(account);
    }

    public async Task<string> UploadImageAsync(IFormFile file, string folder)
    {
        var uploadResult = new ImageUploadResult();

        if (file.Length > 0)
        {
            using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder,
                Transformation = new Transformation().Width(800).Height(600).Crop("fill")
            };

            uploadResult = await _cloudinary.UploadAsync(uploadParams);
        }

        return uploadResult.SecureUrl.ToString();
    }

    public async Task DeleteImageAsync(string imageUrl)
    {
        var publicId = GetPublicId(imageUrl);
        if (!string.IsNullOrEmpty(publicId))
        {
            var deleteParams = new DeletionParams(publicId);
            await _cloudinary.DestroyAsync(deleteParams);
        }
    }

    private string GetPublicId(string imageUrl)
    {
        // Cloudinary URLs are usually like: https://res.cloudinary.com/cloudname/image/upload/v12345678/folder/publicid.jpg
        // We need to extract 'folder/publicid'
        var uri = new Uri(imageUrl);
        var segments = uri.Segments;
        var publicIdWithExtension = segments[^1];
        var publicId = Path.GetFileNameWithoutExtension(publicIdWithExtension);
        
        // If there's a folder, it's in the second to last segment
        if (segments.Length > 2 && segments[^2] != "upload/")
        {
             return $"{segments[^2].TrimEnd('/')}/{publicId}";
        }

        return publicId;
    }
}
