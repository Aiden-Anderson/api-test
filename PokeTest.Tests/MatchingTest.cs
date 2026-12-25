using PokeTest.Services;
using PokeTest.Models;
using Xunit;
using static PokeTest.Tests.TestData;

namespace PokeTest.Tests;

public class MatchingServiceTest
{
    private readonly PokeApiMock _api = new();
    private readonly MatchingService _service;

    public MatchingServiceTest() => _service = new MatchingService(_api);

    [Fact]
    public async Task UnknownPokemon_ReturnsNull()
    {
        var result = await _service.GetMatchingAsync("missingno");
        Assert.Null(result);
    }

    [Fact]
    public async Task SingleType_UsesFactorsDirectly()
    {
        _api.Pokemon["charmander"] = MakePokemon("charmander", "fire");
        _api.Types["fire"] = MakeType("fire", doubleFrom: ["water"], halfFrom: ["grass"]);

        var result = await _service.GetMatchingAsync("charmander");

        Assert.Equal(2.0, result!.Defense["water"]);
        Assert.Equal(0.5, result.Defense["grass"]);
    }

    [Fact]
    public async Task DualType_BothWeak_StacksToFourTimes()
    {
        _api.Pokemon["test"] = MakePokemon("test", "a", "b");
        _api.Types["a"] = MakeType("a", doubleFrom: ["fire"]);
        _api.Types["b"] = MakeType("b", doubleFrom: ["fire"]);

        var result = await _service.GetMatchingAsync("test");

        Assert.Equal(4.0, result!.Defense["fire"]);
    }

    [Fact]
    public async Task DualType_BothResist_StacksToQuarter()
    {
        _api.Pokemon["test"] = MakePokemon("test", "a", "b");
        _api.Types["a"] = MakeType("a", halfFrom: ["fire"]);
        _api.Types["b"] = MakeType("b", halfFrom: ["fire"]);

        var result = await _service.GetMatchingAsync("test");

        Assert.Equal(0.25, result!.Defense["fire"]);
    }

    [Fact]
    public async Task DualType_WeakAndResist_CancelsToNeutral()
    {
        _api.Pokemon["bulbasaur"] = MakePokemon("bulbasaur", "grass", "poison");
        _api.Types["grass"] = MakeType("grass", halfFrom: ["ground"]);
        _api.Types["poison"] = MakeType("poison", doubleFrom: ["ground"]);

        var result = await _service.GetMatchingAsync("bulbasaur");

        Assert.Equal(1.0, result!.Defense["ground"]);
    }

    [Fact]
    public async Task Immunity_OverridesWeakness()
    {
        _api.Pokemon["charizard"] = MakePokemon("charizard", "fire", "flying");
        _api.Types["fire"] = MakeType("fire", doubleFrom: ["ground"]);
        _api.Types["flying"] = MakeType("flying", noFrom: ["ground"]);

        var result = await _service.GetMatchingAsync("charizard");

        Assert.Equal(0.0, result!.Defense["ground"]);
    }

    [Fact]
    public async Task TypeNames_FollowSlotOrder()
    {
        _api.Pokemon["test"] = new("test", new()
        {
            new TypeSlot(2, new NamedResource("poison", "")),
            new TypeSlot(1, new NamedResource("grass", "")),
        });
        _api.Types["grass"] = MakeType("grass");
        _api.Types["poison"] = MakeType("poison");

        var result = await _service.GetMatchingAsync("test");

        Assert.Equal(["grass", "poison"], result!.TypeNames);
        Assert.Equal("grass", result.TypeDamages[0].Name);
    }
}