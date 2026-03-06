using FluentAssertions;
using Moq;
using RecipeManager.Application.Auth.Commands.Login;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Application.Dtos;
using Xunit;

namespace RecipeManager.UnitTests.Application.Auth.Commands;

public class LoginCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _handler = new LoginCommandHandler(_identityServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        var command = new LoginCommand("test@example.com", "Password123!");
        var userDto = new UserDto { Id = "1", Email = command.Email, UserName = "testuser" };
        var token = "fake-jwt-token";

        _identityServiceMock.Setup(x => x.LoginAsync(command.Email, command.Password))
            .ReturnsAsync((true, token, userDto));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Token.Should().Be(token);
        result.User.Should().BeEquivalentTo(userDto);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenCredentialsAreInvalid()
    {
        // Arrange
        var command = new LoginCommand("test@example.com", "WrongPassword");

        _identityServiceMock.Setup(x => x.LoginAsync(command.Email, command.Password))
            .ReturnsAsync((false, null, null));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeFalse();
        result.Token.Should().BeNull();
        result.User.Should().BeNull();
    }
}
