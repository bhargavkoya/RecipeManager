using System;
using System.Collections.Generic;
using RecipeManager.Domain.Enums;

namespace RecipeManager.Application.Dtos
{
    public class RecipeDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> Ingredients { get; set; } = new();
        public List<string> Steps { get; set; } = new();
        public int CookingTimeMinutes { get; set; }
        public int ServingSize { get; set; }
        public Difficulty Difficulty { get; set; } = Difficulty.Medium;
        public int CurrentVersion { get; set; } = 1;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public List<string> Tags { get; set; } = new();
        public string? Category { get; set; }
        public string? ImageUrl { get; set; }
        public double AverageRating { get; set; }
        public int RatingCount { get; set; }
        public bool IsFavorite { get; set; }
    }
}
