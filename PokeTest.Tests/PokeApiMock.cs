using PokeTest.Api;
using PokeTest.Models;


namespace PokeTest.Tests;

public class PokeApiMock : IPokeApiClient
{
    public Dictionary<string, PokemonResponse> Pokemon { get; } = new();
    public Dictionary<string, TypeResponse> Types { get; } = new();

    public Task<PokemonResponse?> GetPokemonAsync(string name, CancellationToken ct = default) =>
        Task.FromResult(Pokemon.GetValueOrDefault(name));

    public Task<TypeResponse> GetTypeAsync(string name, CancellationToken ct = default) =>
        Task.FromResult(Types[name]);
}

public static class TestData
{
    private static List<NamedResource> L(string[]? names) =>
        (names ?? []).Select(n => new NamedResource(n, "")).ToList();

    public static TypeResponse MakeType(string name,
        string[]? doubleFrom = null, string[]? halfFrom = null, string[]? noFrom = null,
        string[]? doubleTo = null, string[]? halfTo = null, string[]? noTo = null) =>
        new(name, new DamageRelations(L(doubleFrom), L(halfFrom), L(noFrom),
                                      L(doubleTo), L(halfTo), L(noTo)));

    public static PokemonResponse MakePokemon(string name, params string[] types) =>
        new(name, types.Select((t, i) => new TypeSlot(i + 1, new NamedResource(t, ""))).ToList());

}