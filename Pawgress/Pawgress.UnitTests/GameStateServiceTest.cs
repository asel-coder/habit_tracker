using System;
using System.Threading.Tasks;

using Xunit;
using Moq;
using FluentAssertions;

using Pawgress.Server.Models;
using Pawgress.Server.Services;
using Pawgress.Server.Repositories;

namespace Pawgress.UnitTests.Services;

public class GameStateServiceTests
{
    [Fact]
    public async Task Should_Create_GameState_When_Not_Exists()
    {
        // Arrange
        var mockRepo = new Mock<IGameStateRepository>();

        mockRepo.Setup(r => r.GetByUserIdAsync(It.IsAny<string>()))
                .ReturnsAsync((GameState?)null);

        var service = new GameStateService(mockRepo.Object);

        // Act
        var result = await service.GetOrCreateGameStateAsync("user1");

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be("user1");
        result.Money.Should().Be(0);

        mockRepo.Verify(r => r.AddAsync(It.IsAny<GameState>()), Times.Once);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Fix_Negative_Money()
    {
        // Arrange
        var gameState = new GameState
        {
            UserId = "user1",
            Money = -50,
            LastLogin = DateTime.UtcNow
        };

        var mockRepo = new Mock<IGameStateRepository>();
        mockRepo.Setup(r => r.GetByUserIdAsync("user1"))
                .ReturnsAsync(gameState);

        var service = new GameStateService(mockRepo.Object);

        // Act
        var result = await service.GetOrCreateGameStateAsync("user1");

        // Assert
        result.Money.Should().Be(0);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Fix_Default_LastLogin()
    {
        // Arrange
        var gameState = new GameState
        {
            UserId = "user1",
            Money = 10,
            LastLogin = default
        };

        var mockRepo = new Mock<IGameStateRepository>();
        mockRepo.Setup(r => r.GetByUserIdAsync("user1"))
                .ReturnsAsync(gameState);

        var service = new GameStateService(mockRepo.Object);

        // Act
        var result = await service.GetOrCreateGameStateAsync("user1");

        // Assert
        result.LastLogin.Should().NotBe(default);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Handle_Incomplete_Data()
    {
        var gameState = new GameState
        {
            UserId = "user1",
            Money = 0,
            ActivePetId = null,
            ActiveBackground = null,
            LastLogin = DateTime.UtcNow
        };

        var repo = new Mock<IGameStateRepository>();
        repo.Setup(r => r.GetByUserIdAsync("user1"))
            .ReturnsAsync(gameState);

        var service = new GameStateService(repo.Object);

        var result = await service.GetOrCreateGameStateAsync("user1");

        result.Should().NotBeNull();
        result.ActivePetId.Should().BeNull();
    }

    
}

