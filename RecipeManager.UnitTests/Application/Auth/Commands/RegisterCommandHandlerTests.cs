using FluentAssertions;
using Moq;
using RecipeManager.Application.Auth.Commands.Register;
using RecipeManager.Application.Common.Interfaces;
using Xunit;

namespace RecipeManager.UnitTests.Application.Auth.Commands;

public class RegisterCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly RegisterCommandHandler _handler;

    public RegisterCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _handler = new RegisterCommandHandler(_identityServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenRegistrationIsSuccessful()
    {
        // Arrange
        var command = new RegisterCommand("new@example.com", "newuser", "Password123!");

        _identityServiceMock.Setup(x => x.RegisterAsync(command.Email, command.UserName, command.Password, command.FirstName, command.LastName))
            .ReturnsAsync((true, Array.Empty<string>()));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnErrors_WhenRegistrationFails()
    {
        // Arrange
        var command = new RegisterCommand("existing@example.com", "newuser", "Password123!");
        var errors = new[] { "Email already exists" };

        _identityServiceMock.Setup(x => x.RegisterAsync(command.Email, command.UserName, command.Password, command.FirstName, command.LastName))
            .ReturnsAsync((false, errors));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Contain(errors);
    }
}
