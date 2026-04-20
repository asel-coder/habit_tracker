using System;
using System.Threading.Tasks;

using Xunit;
using Moq;
using FluentAssertions;

using Pawgress.Server.Models;
using Pawgress.Server.Services;
using Pawgress.Server.Repositories;
using Pawgress.Server.DTOs.GameState;

namespace Pawgress.UnitTests.Services;

public class GameStateServiceTests
{
    [Fact]
    public async Task Should_Create_GameState_When_Not_Exists()
    {
        var mockRepo = new Mock<IGameStateRepository>();

        mockRepo.Setup(r => r.GetByUserIdAsync(It.IsAny<string>()))
                .ReturnsAsync((GameState?)null);

        var service = new GameStateService(mockRepo.Object);

        var result = await service.GetOrCreateGameStateAsync("user1");

        result.Should().NotBeNull();
        result.UserId.Should().Be("user1");
        result.Money.Should().Be(0);

        mockRepo.Verify(r => r.AddAsync(It.IsAny<GameState>()), Times.Once);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Fix_Negative_Money()
    {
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

        var result = await service.GetOrCreateGameStateAsync("user1");

        result.Money.Should().Be(0);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Fix_Default_LastLogin()
    {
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

        var result = await service.GetOrCreateGameStateAsync("user1");

        result.LastLogin.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Not_Save_When_Data_Is_Valid()
    {
        var gameState = new GameState
        {
            UserId = "user1",
            Money = 10,
            LastLogin = DateTime.UtcNow
        };

        var repo = new Mock<IGameStateRepository>();
        repo.Setup(r => r.GetByUserIdAsync("user1"))
            .ReturnsAsync(gameState);

        var service = new GameStateService(repo.Object);

        await service.GetOrCreateGameStateAsync("user1");

        repo.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateGameState_ShouldUpdateFields()
    {
        var mockRepo = new Mock<IGameStateRepository>();

        var gameState = new GameState
        {
            UserId = "user1",
            Money = 100
        };

        mockRepo.Setup(r => r.GetByUserIdAsync("user1"))
                .ReturnsAsync(gameState);

        var service = new GameStateService(mockRepo.Object);

        var request = new UpdateGameStateRequestDto
        {
            ActivePetId = "pet1",
            ActiveBackgroundId = "bg1",
            Money = 200,
            LastLogin = DateTime.UtcNow
        };

        await service.UpdateGameStateAsync("user1", request);

        gameState.ActivePetId.Should().Be("pet1");
        gameState.ActiveBackground.Should().Be("bg1");
        gameState.Money.Should().Be(200);

        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateGameState_ShouldThrow_WhenNotFound()
    {
        var mockRepo = new Mock<IGameStateRepository>();

        mockRepo.Setup(r => r.GetByUserIdAsync(It.IsAny<string>()))
                .ReturnsAsync((GameState?)null);

        var service = new GameStateService(mockRepo.Object);

        var request = new UpdateGameStateRequestDto();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.UpdateGameStateAsync("user1", request));
    }

    [Fact]
    public async Task UpdateGameState_ShouldThrow_WhenMoneyNegative()
    {
        var mockRepo = new Mock<IGameStateRepository>();

        mockRepo.Setup(r => r.GetByUserIdAsync(It.IsAny<string>()))
                .ReturnsAsync(new GameState { Money = 100 });

        var service = new GameStateService(mockRepo.Object);

        var request = new UpdateGameStateRequestDto
        {
            Money = -50
        };

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.UpdateGameStateAsync("user1", request));

        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}