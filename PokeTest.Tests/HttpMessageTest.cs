using System.Net;
using System.Text;
using System.Text.Json;
using PokeTest.Api;
using Xunit;

namespace PokeTest.Tests;

public class StubHandler : HttpMessageHandler
{
    private readonly HttpStatusCode _status;
    private readonly string _body;

    public StubHandler(HttpStatusCode status, string body = "") =>
        (_status, _body) = (status, body);

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken ct) =>
        Task.FromResult(new HttpResponseMessage(_status)
        {
            Content = new StringContent(_body, Encoding.UTF8, "application/json")
        });
}

public class PokeApiClientTests
{
    private static PokeApiClient Create(HttpStatusCode status, string body = "") =>
        new(new HttpClient(new StubHandler(status, body))
        {
            BaseAddress = new Uri("https://example.test/api/v2/")
        });

    [Fact]
    public async Task NotFound_ReturnsNull()
    {
        var client = Create(HttpStatusCode.NotFound);
        Assert.Null(await client.GetPokemonAsync("nope"));
    }

    [Fact]
    public async Task ServerError_Throws()
    {
        var client = Create(HttpStatusCode.InternalServerError);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetPokemonAsync("pikachu"));
    }

    [Fact]
    public async Task ValidJson_IsDeserialized()
    {
        var json = """{"name":"pikachu","types":[{"slot":1,"type":{"name":"electric","url":"x"}}]}""";
        var client = Create(HttpStatusCode.OK, json);

        var result = await client.GetPokemonAsync("pikachu");

        Assert.Equal("pikachu", result!.Name);
        Assert.Equal("electric", result.Types[0].Type.Name);
    }

    [Fact]
    public async Task MalformedJson_ThrowsJsonException()
    {
        var client = Create(HttpStatusCode.OK, "not json");
        await Assert.ThrowsAnyAsync<JsonException>(() => client.GetPokemonAsync("pikachu"));
    }

    [Fact]
    public async Task NullBody_ThrowsInvalidOperation()
    {
        var client = Create(HttpStatusCode.OK, "null");
        await Assert.ThrowsAsync<InvalidOperationException>(() => client.GetPokemonAsync("pikachu"));
    }
    
    [Fact]
    public async Task GetType_MapsDamageRelations()
    {
        var json = """
        {"name":"grass","damage_relations":{
        "double_damage_from":[{"name":"fire","url":"x"}],
        "half_damage_from":[{"name":"water","url":"x"}],
        "no_damage_from":[{"name":"ghost","url":"x"}],
        "double_damage_to":[{"name":"rock","url":"x"}],
        "half_damage_to":[{"name":"steel","url":"x"}],
        "no_damage_to":[]}}
        """;
        var client = Create(HttpStatusCode.OK, json);

        var result = await client.GetTypeAsync("grass");

        Assert.Equal("fire",  result.DamageRelations.DoubleDamageFrom[0].Name);
        Assert.Equal("water", result.DamageRelations.HalfDamageFrom[0].Name);
        Assert.Equal("rock",  result.DamageRelations.DoubleDamageTo[0].Name);
        Assert.Equal("steel", result.DamageRelations.HalfDamageTo[0].Name);
    }
}