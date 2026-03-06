using FluentValidation;

namespace RecipeManager.Application.Recipes.Commands.CreateRecipe;

public class CreateRecipeCommandValidator : AbstractValidator<CreateRecipeCommand>
{
    public CreateRecipeCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters.");

        RuleFor(v => v.Description)
            .NotEmpty().WithMessage("Description is required.");

        RuleFor(v => v.Ingredients)
            .NotEmpty().WithMessage("At least one ingredient is required.");

        RuleFor(v => v.Steps)
            .NotEmpty().WithMessage("At least one step is required.");

        RuleFor(v => v.CookingTimeMinutes)
            .GreaterThan(0).WithMessage("Cooking time must be greater than 0.");

        RuleFor(v => v.ServingSize)
            .GreaterThan(0).WithMessage("Serving size must be greater than 0.");
            
        RuleFor(v => v.UserId)
            .NotEmpty().WithMessage("User identification is required.");
    }
}
