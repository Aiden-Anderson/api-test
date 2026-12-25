using PokeTest.Models;

namespace PokeTest.Api;

public interface IPokeApiClient
{
    Task<PokemonResponse?> GetPokemonAsync(string name, CancellationToken ct = default);
    Task<TypeResponse> GetTypeAsync(string name, CancellationToken ct = default);
}