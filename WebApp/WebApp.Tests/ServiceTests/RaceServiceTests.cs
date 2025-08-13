using Microsoft.EntityFrameworkCore;
using WebApp.DTO.Race;
using WebApp.Models;
using WebApp.Services.RaceServices;
using WebApp.Tests.TestBases;

namespace WebApp.Tests.ServiceTests;

public class RaceServiceTests : DbTestBase
{
    private Race CreateElf() => new() { Name = "Elf", Description = "Graceful" };
    private Race CreateHuman() => new() { Name = "Human", Description = "Adaptive" };
    private RaceCreateDto CreateOrcDto() => new() { Name = "Orc", Description = "Strong" };
    private RaceUpdateDto UpdateOrcDto() => new() { Name = "Troll", Description = "Huge" };

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllRaces()
    {
        // Arrange
        var context = GetDbContext(nameof(GetAllAsync_ShouldReturnAllRaces));
        await context.Races.AddRangeAsync(CreateElf(), CreateHuman());
        await context.SaveChangesAsync();

        var service = new RaceService(context);

        // Act
        var result = await service.GetAllAsync(CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.Name == "Human");
        Assert.Contains(result, r => r.Name == "Elf");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnRace_WhenExists()
    {
        // Arrange
        var context = GetDbContext(nameof(GetByIdAsync_ShouldReturnRace_WhenExists));
        var race = CreateElf();
        await context.Races.AddAsync(race);
        await context.SaveChangesAsync();

        var service = new RaceService(context);

        // Act
        var result = await service.GetByIdAsync(race.Id, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Elf", result!.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        // Arrange
        var context = GetDbContext(nameof(GetByIdAsync_ShouldReturnNull_WhenNotFound));
        var service = new RaceService(context);

        // Act
        var result = await service.GetByIdAsync(999, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddRaceAndReturnDto()
    {
        // Arrange
        var context = GetDbContext(nameof(CreateAsync_ShouldAddRaceAndReturnDto));
        var service = new RaceService(context);

        var dto = CreateOrcDto();

        // Act
        var result = await service.CreateAsync(dto, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Orc", result.Name);

        var saved = await context.Races.SingleAsync(r => r.Name == "Orc");

        Assert.NotNull(saved);
        Assert.Equal("Orc", saved.Name);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnTrue_WhenRaceExists()
    {
        // Arrange
        var context = GetDbContext(nameof(UpdateAsync_ShouldReturnTrue_WhenRaceExists));
        var race = CreateElf();
        context.Races.Add(race);
        await context.SaveChangesAsync();

        var service = new RaceService(context);

        var dto = UpdateOrcDto();

        // Act
        var result = await service.UpdateAsync(race.Id, dto, CancellationToken.None);

        // Assert
        Assert.True(result);

        var updated = await context.Races.FindAsync(race.Id);
        Assert.NotNull(updated);
        Assert.Equal("Troll", updated.Name);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenRaceNotFound()
    {
        // Arrange
        var context = GetDbContext(nameof(UpdateAsync_ShouldReturnFalse_WhenRaceNotFound));
        var service = new RaceService(context);

        var dto = UpdateOrcDto();

        // Act
        var result = await service.UpdateAsync(123, dto, CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenRaceExists()
    {
        // Arrange
        var context = GetDbContext(nameof(DeleteAsync_ShouldReturnTrue_WhenRaceExists));
        var race = CreateElf();
        context.Races.Add(race);
        await context.SaveChangesAsync();

        var service = new RaceService(context);

        // Act
        var result = await service.DeleteAsync(race.Id, CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.Empty(context.Races);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenRaceNotFound()
    {
        // Arrange
        var context = GetDbContext(nameof(DeleteAsync_ShouldReturnFalse_WhenRaceNotFound));
        var service = new RaceService(context);

        // Act
        var result = await service.DeleteAsync(404, CancellationToken.None);

        // Assert
        Assert.False(result);
    }
}