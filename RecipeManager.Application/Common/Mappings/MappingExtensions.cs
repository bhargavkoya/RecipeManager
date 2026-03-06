using System.Collections.Generic;
using System.Linq;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Enums;

namespace RecipeManager.Application.Common.Mappings;

public static class MappingExtensions
{
    // Manual mapping extensions for DTOs
    public static RecipeDto ToDto(this Recipe entity)
    {
        return new RecipeDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            Name = entity.Name,
            Description = entity.Description,
            Ingredients = new List<string>(entity.Ingredients),
            Steps = new List<string>(entity.Steps),
            CookingTimeMinutes = entity.CookingTimeMinutes,
            ServingSize = entity.ServingSize,
            Difficulty = entity.Difficulty,
            CurrentVersion = entity.CurrentVersion,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsDeleted = entity.IsDeleted,
            DeletedAt = entity.DeletedAt,
            Tags = new List<string>(entity.Tags),
            Category = entity.Category,
            ImageUrl = entity.ImageUrl,
            AverageRating = entity.AverageRating,
            RatingCount = entity.RatingCount
        };
    }

    public static UserDto ToDto(this User entity)
    {
        return new UserDto
        {
            Id = entity.Id,
            Email = entity.Email,
            UserName = entity.UserName,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            ProfilePictureUrl = entity.ProfilePictureUrl,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            Roles = new List<string>(entity.UserRoles?.Select(ur => ur.Role) ?? new List<string>())
        };
    }
}
