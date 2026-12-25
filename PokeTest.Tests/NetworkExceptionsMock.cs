using PokeTest.Api;
using PokeTest.Models;

namespace PokeTest.Tests;

public class ThrowingPokeApiClient : IPokeApiClient
{
    private readonly Exception _exception;

    public ThrowingPokeApiClient(Exception exception) => _exception = exception;

    public Task<PokemonResponse?> GetPokemonAsync(string name, CancellationToken ct = default) =>
        throw _exception;

    public Task<TypeResponse> GetTypeAsync(string name, CancellationToken ct = default) =>
        throw _exception;
}