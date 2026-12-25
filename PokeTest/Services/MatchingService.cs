using PokeTest.Api;
using PokeTest.Models;

namespace PokeTest.Services;

public record MatchingResult(
    string Name,
    List<string> TypeNames,
    TypeResponse[] TypeDamages,
    Dictionary<string, double> Defense);

public class MatchingService
{
    private readonly IPokeApiClient _api;

    public MatchingService(IPokeApiClient api) => _api = api;

    public async Task<MatchingResult?> GetMatchingAsync(string name)
    {
        var pokemon = await _api.GetPokemonAsync(name);
        if (pokemon is null) return null;

        var typeNames = pokemon.Types
            .OrderBy(t => t.Slot)
            .Select(t => t.Type.Name)
            .ToList();

        var typeDamages = await Task.WhenAll(typeNames.Select(t => _api.GetTypeAsync(t)));

        var defense = new Dictionary<string, double>();
        foreach (var type in typeDamages)
        {
            var rel = type.DamageRelations;
            foreach (var t in rel.DoubleDamageFrom) Multiply(defense, t.Name, 2.0);
            foreach (var t in rel.HalfDamageFrom)   Multiply(defense, t.Name, 0.5);
            foreach (var t in rel.NoDamageFrom)     Multiply(defense, t.Name, 0.0);
        }

        return new MatchingResult(pokemon.Name, typeNames, typeDamages, defense);
    }

    private static void Multiply(Dictionary<string, double> map, string key, double factor) =>
        map[key] = map.TryGetValue(key, out var current) ? current * factor : factor;
}