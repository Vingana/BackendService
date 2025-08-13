using WebApp.DTO.Faction;
using WebApp.Models;
using WebApp.Services.FactionServices;
using WebApp.Tests.TestBases;

namespace WebApp.Tests.ServiceTests;

public class FactionServiceTests : DbTestBase
{
    private Faction CreateFaction1() => new() { Name = "Faction1", Description = "Desc1" };
    private Faction CreateFaction2() => new() { Name = "Faction2", Description = "Desc2" };
    private FactionCreateDto CreateNewFactionDto() => new() { Name = "NewFaction", Description = "NewDesc" };
    private FactionUpdateDto UpdateFactionDto() => new() { Name = "UpdatedName", Description = "UpdatedDesc" };

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllFactions()
    {
        // Arrange
        var context = GetDbContext(nameof(GetAllAsync_ShouldReturnAllFactions));
        await context.Factions.AddRangeAsync(CreateFaction1(), CreateFaction2());
        await context.SaveChangesAsync();

        var service = new FactionService(context);

        // Act
        var result = await service.GetAllAsync(CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, f => f.Name == "Faction1");
        Assert.Contains(result, f => f.Name == "Faction2");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnFaction_WhenExists()
    {
        // Arrange
        var context = GetDbContext(nameof(GetByIdAsync_ShouldReturnFaction_WhenExists));
        var faction = CreateFaction1();
        await context.Factions.AddAsync(faction);
        await context.SaveChangesAsync();

        var service = new FactionService(context);

        // Act
        var result = await service.GetByIdAsync(faction.Id, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Faction1", result!.Name);
        Assert.Equal("Desc1", result.Description);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var context = GetDbContext(nameof(GetByIdAsync_ShouldReturnNull_WhenNotExists));
        var service = new FactionService(context);

        // Act
        var result = await service.GetByIdAsync(999, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddFaction()
    {
        // Arrange
        var context = GetDbContext(nameof(CreateAsync_ShouldAddFaction));
        var service = new FactionService(context);
        var dto = CreateNewFactionDto();

        // Act
        var result = await service.CreateAsync(dto, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("NewFaction", result.Name);
        Assert.Equal("NewDesc", result.Description);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnTrue_WhenFactionExists()
    {
        // Arrange
        var context = GetDbContext(nameof(UpdateAsync_ShouldReturnTrue_WhenFactionExists));
        var faction = CreateFaction1();
        await context.Factions.AddAsync(faction);
        await context.SaveChangesAsync();

        var service = new FactionService(context);
        var dto = UpdateFactionDto();

        // Act
        var result = await service.UpdateAsync(faction.Id, dto, CancellationToken.None);

        // Assert
        Assert.True(result);
        var updated = await context.Factions.FindAsync(faction.Id);
        Assert.NotNull(updated);
        Assert.Equal("UpdatedName", updated.Name);
        Assert.Equal("UpdatedDesc", updated.Description);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenFactionNotExists()
    {
        // Arrange
        var context = GetDbContext(nameof(UpdateAsync_ShouldReturnFalse_WhenFactionNotExists));
        var service = new FactionService(context);
        var dto = UpdateFactionDto();

        // Act
        var result = await service.UpdateAsync(999, dto, CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenFactionExists()
    {
        // Arrange
        var context = GetDbContext(nameof(DeleteAsync_ShouldReturnTrue_WhenFactionExists));
        var faction = CreateFaction1();
        await context.Factions.AddAsync(faction);
        await context.SaveChangesAsync();

        var service = new FactionService(context);

        // Act
        var result = await service.DeleteAsync(faction.Id, CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.Empty(context.Factions);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenFactionNotExists()
    {
        // Arrange
        var context = GetDbContext(nameof(DeleteAsync_ShouldReturnFalse_WhenFactionNotExists));
        var service = new FactionService(context);

        // Act
        var result = await service.DeleteAsync(999, CancellationToken.None);

        // Assert
        Assert.False(result);
    }
}