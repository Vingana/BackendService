using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using WebApp.DTO.CharacterClass;
using WebApp.Models;
using WebApp.Services.CharacterClassServices;
using WebApp.Tests.TestBases;

namespace WebApp.Tests.ServiceTests;

public class CharacterClassServiceTests : DbTestBase
{
    private CharacterClass CreateWarrior() => new() { Name = "Warrior", Description = "Strong and brave" };

    private CharacterClass CreateMage() => new() { Name = "Mage", Description = "Wise and powerful" };

    private CharacterClassCreateDto CreatePaladinDto() => new() { Name = "Paladin", Description = "Holy warrior" };

    private CharacterClassUpdateDto UpdateMonkDto() => new() { Name = "Monk Updated", Description = "More disciplined" };

    private ILogger<CharacterClassService> GetLogger() => Substitute.For<ILogger<CharacterClassService>>();

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllCharacterClasses()
    {
        var context = GetDbContext(nameof(GetAllAsync_ShouldReturnAllCharacterClasses));
        context.CharacterClasses.AddRange(CreateWarrior(), CreateMage());
        await context.SaveChangesAsync();

        var service = new CharacterClassService(context, GetLogger());
        var result = await service.GetAllAsync(CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, cc => cc.Name == "Warrior");
        Assert.Contains(result, cc => cc.Name == "Mage");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCharacterClass_WhenExists()
    {
        var context = GetDbContext(nameof(GetByIdAsync_ShouldReturnCharacterClass_WhenExists));
        var cc = CreateWarrior();
        context.CharacterClasses.Add(cc);
        await context.SaveChangesAsync();

        var service = new CharacterClassService(context, GetLogger());
        var result = await service.GetByIdAsync(cc.Id, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Warrior", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        var context = GetDbContext(nameof(GetByIdAsync_ShouldReturnNull_WhenNotFound));
        var service = new CharacterClassService(context, GetLogger());

        var result = await service.GetByIdAsync(999, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddCharacterClassAndReturnDto()
    {
        var context = GetDbContext(nameof(CreateAsync_ShouldAddCharacterClassAndReturnDto));
        var service = new CharacterClassService(context, GetLogger());
        var dto = CreatePaladinDto();

        var result = await service.CreateAsync(dto, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Paladin", result.Name);

        var saved = await context.CharacterClasses.SingleAsync(c => c.Name == "Paladin");
        Assert.Equal("Holy warrior", saved.Description);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnTrue_WhenCharacterClassExists()
    {
        var context = GetDbContext(nameof(UpdateAsync_ShouldReturnTrue_WhenCharacterClassExists));
        var cc = new CharacterClass { Name = "Monk", Description = "Disciplined fighter" };
        context.CharacterClasses.Add(cc);
        await context.SaveChangesAsync();

        var service = new CharacterClassService(context, GetLogger());
        var dto = UpdateMonkDto();

        var result = await service.UpdateAsync(cc.Id, dto, CancellationToken.None);

        Assert.True(result);

        var updated = await context.CharacterClasses.FindAsync(cc.Id);
        Assert.NotNull(updated);
        Assert.Equal("Monk Updated", updated.Name);
        Assert.Equal("More disciplined", updated.Description);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenCharacterClassNotFound()
    {
        var context = GetDbContext(nameof(UpdateAsync_ShouldReturnFalse_WhenCharacterClassNotFound));
        var service = new CharacterClassService(context, GetLogger());

        var dto = UpdateMonkDto();
        var result = await service.UpdateAsync(999, dto, CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenCharacterClassExists()
    {
        var context = GetDbContext(nameof(DeleteAsync_ShouldReturnTrue_WhenCharacterClassExists));
        var cc = CreateMage();
        context.CharacterClasses.Add(cc);
        await context.SaveChangesAsync();

        var service = new CharacterClassService(context, GetLogger());
        var result = await service.DeleteAsync(cc.Id, CancellationToken.None);

        Assert.True(result);
        Assert.Empty(context.CharacterClasses);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenCharacterClassNotFound()
    {
        var context = GetDbContext(nameof(DeleteAsync_ShouldReturnFalse_WhenCharacterClassNotFound));
        var service = new CharacterClassService(context, GetLogger());

        var result = await service.DeleteAsync(404, CancellationToken.None);

        Assert.False(result);
    }
}