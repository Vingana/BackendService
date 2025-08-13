using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.DTO.Character;
using WebApp.Models;
using WebApp.Tests.TestBases;

namespace WebApp.Tests.ServiceTests;

public class CharacterServiceTests : DbTestBase
{
    private const int TestUserId = 100;
    private const int OtherUserId = 200;

    private CharacterService GetService(ApplicationContext context, int userId = TestUserId)
    {
        var userContext = UserContextTestBase.Create(userId);
        return new CharacterService(context, userContext);
    }

    private async Task SeedBaseEntitiesAsync(ApplicationContext context)
    {
        context.CharacterClasses.AddRange(
            new CharacterClass { Id = 1, Name = "Warrior" },
            new CharacterClass { Id = 2, Name = "Mage" }
        );

        context.Races.AddRange(
            new Race { Id = 1, Name = "Human" },
            new Race { Id = 2, Name = "Elf" }
        );

        context.Factions.AddRange(
            new Faction { Id = 1, Name = "Alliance" },
            new Faction { Id = 2, Name = "Horde" }
        );

        await context.SaveChangesAsync();
    }

    private Character CreateCharacter(int userId, string name = "Hero", int id = 1) => new()
    {
        Id = id,
        UserId = userId,
        Name = name,
        CharacterClassId = 1,
        RaceId = 1,
        FactionId = 1,
        Description = "Desc"
    };

    private CharacterCreateDto CreateCharacterDto(string name = "NewHero") => new()
    {
        Name = name,
        CharacterClassId = 1,
        RaceId = 1,
        FactionId = 1,
        Description = "NewDesc"
    };

    private CharacterUpdateDto UpdateCharacterDto() => new()
    {
        Name = "UpdatedName",
        CharacterClassId = 2,
        RaceId = 2,
        FactionId = 2,
        Description = "UpdatedDesc"
    };

    [Fact]
    public async Task GetAllAsync_ShouldReturnCharactersForUser()
    {
        var context = GetDbContext(nameof(GetAllAsync_ShouldReturnCharactersForUser));
        await SeedBaseEntitiesAsync(context);

        await context.Characters.AddRangeAsync(
            CreateCharacter(TestUserId, "Hero1", 1),
            CreateCharacter(OtherUserId, "Hero2", 2)
        );
        await context.SaveChangesAsync();

        var service = GetService(context);
        var result = await service.GetAllAsync(CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("Hero1", result.First().Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCharacter_WhenExistsAndBelongsToUser()
    {
        var context = GetDbContext(nameof(GetByIdAsync_ShouldReturnCharacter_WhenExistsAndBelongsToUser));
        await SeedBaseEntitiesAsync(context);

        var character = CreateCharacter(TestUserId, "Hero1", 1);
        await context.Characters.AddAsync(character);
        await context.SaveChangesAsync();

        var service = GetService(context);
        var result = await service.GetByIdAsync(character.Id, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Hero1", result.Name);
        Assert.Equal("Warrior", result.CharacterClass);
        Assert.Equal("Human", result.Race);
        Assert.Equal("Alliance", result.Faction);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenCharacterDoesNotBelongToUser()
    {
        var context = GetDbContext(nameof(GetByIdAsync_ShouldReturnNull_WhenCharacterDoesNotBelongToUser));
        await SeedBaseEntitiesAsync(context);

        var character = CreateCharacter(OtherUserId, "OtherHero", 1);
        await context.Characters.AddAsync(character);
        await context.SaveChangesAsync();

        var service = GetService(context);
        var result = await service.GetByIdAsync(character.Id, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddCharacterAndReturnDto()
    {
        var context = GetDbContext(nameof(CreateAsync_ShouldAddCharacterAndReturnDto));
        await SeedBaseEntitiesAsync(context);

        var service = GetService(context);
        var dto = CreateCharacterDto("CreatedHero");

        var result = await service.CreateAsync(dto, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("CreatedHero", result.Name);

        var added = await context.Characters.SingleAsync(c => c.Name == "CreatedHero");
        Assert.Equal(TestUserId, added.UserId);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnTrue_WhenCharacterExistsAndBelongsToUser()
    {
        var context = GetDbContext(nameof(UpdateAsync_ShouldReturnTrue_WhenCharacterExistsAndBelongsToUser));
        await SeedBaseEntitiesAsync(context);

        var character = CreateCharacter(TestUserId, "OldName", 1);
        await context.Characters.AddAsync(character);
        await context.SaveChangesAsync();

        var service = GetService(context);
        var dto = UpdateCharacterDto();

        var result = await service.UpdateAsync(character.Id, dto, CancellationToken.None);

        Assert.True(result);

        var updated = await context.Characters.FindAsync(character.Id);
        Assert.NotNull(updated);
        Assert.Equal("UpdatedName", updated.Name);
        Assert.Equal("UpdatedDesc", updated.Description);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenCharacterDoesNotBelongToUser()
    {
        var context = GetDbContext(nameof(UpdateAsync_ShouldReturnFalse_WhenCharacterDoesNotBelongToUser));
        await SeedBaseEntitiesAsync(context);

        var character = CreateCharacter(OtherUserId, "Other", 1);
        await context.Characters.AddAsync(character);
        await context.SaveChangesAsync();

        var service = GetService(context);
        var dto = UpdateCharacterDto();

        var result = await service.UpdateAsync(character.Id, dto, CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenCharacterExistsAndBelongsToUser()
    {
        var context = GetDbContext(nameof(DeleteAsync_ShouldReturnTrue_WhenCharacterExistsAndBelongsToUser));
        await SeedBaseEntitiesAsync(context);

        var character = CreateCharacter(TestUserId, "ToDelete", 1);
        await context.Characters.AddAsync(character);
        await context.SaveChangesAsync();

        var service = GetService(context);
        var result = await service.DeleteAsync(character.Id, CancellationToken.None);

        Assert.True(result);
        Assert.Empty(context.Characters);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenCharacterDoesNotBelongToUser()
    {
        var context = GetDbContext(nameof(DeleteAsync_ShouldReturnFalse_WhenCharacterDoesNotBelongToUser));
        await SeedBaseEntitiesAsync(context);

        var character = CreateCharacter(OtherUserId, "NotMine", 1);
        await context.Characters.AddAsync(character);
        await context.SaveChangesAsync();

        var service = GetService(context);
        var result = await service.DeleteAsync(character.Id, CancellationToken.None);

        Assert.False(result);
    }
}