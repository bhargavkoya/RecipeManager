using FluentAssertions;
using Moq;
using RecipeManager.Application.Recipes.Commands.CreateRecipe;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Interfaces;
using Xunit;

namespace RecipeManager.UnitTests.Application.Recipes.Commands;

public class CreateRecipeCommandHandlerTests
{
    private readonly Mock<IRecipeRepository> _recipeRepositoryMock;
    private readonly CreateRecipeCommandHandler _handler;

    public CreateRecipeCommandHandlerTests()
    {
        _recipeRepositoryMock = new Mock<IRecipeRepository>();
        _handler = new CreateRecipeCommandHandler(_recipeRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldAddRecipeToRepository_WhenCommandIsValid()
    {
        // Arrange
        var command = new CreateRecipeCommand(
            UserId: "user-123",
            Name: "Test Recipe",
            Description: "Test Description",
            Ingredients: new List<string> { "Ingredient 1" },
            Steps: new List<string> { "Step 1" },
            CookingTimeMinutes: 30,
            ServingSize: 2,
            Category: "Main",
            Tags: new List<string> { "tag1" }
        );

        _recipeRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Recipe>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Recipe r, CancellationToken ct) => r);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(command.Name);
        result.UserId.Should().Be(command.UserId);
        _recipeRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Recipe>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
