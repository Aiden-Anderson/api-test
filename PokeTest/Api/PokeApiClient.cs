using System.Net;
using System.Net.Http.Json;
using PokeTest.Models;

namespace PokeTest.Api;

public class PokeApiClient : IPokeApiClient
{
    private readonly HttpClient _http;

    public PokeApiClient(HttpClient http) => _http = http;

    public async Task<PokemonResponse?> GetPokemonAsync(string name, CancellationToken ct = default)
    {
        using var response = await _http.GetAsync($"pokemon/{name}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PokemonResponse>(cancellationToken: ct)
               ?? throw new InvalidOperationException("The API returned an empty response.");
    }

    public async Task<TypeResponse> GetTypeAsync(string name, CancellationToken ct = default) =>
        await _http.GetFromJsonAsync<TypeResponse>($"type/{name}", ct)
        ?? throw new InvalidOperationException($"Couldn't load type '{name}'.");
}