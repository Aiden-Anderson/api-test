using System.Text.Json;
using PokeTest.Api;
using PokeTest.Services;
using Xunit;
using static PokeTest.Tests.TestData;

namespace PokeTest.Tests;

public class ConsoleAppTests
{
    private static async Task<string> Run(string input, IPokeApiClient api)
    {
        var output = new StringWriter();
        var app = new ConsoleApp(new MatchingService(api), new StringReader(input), output);
        await app.RunAsync();
        return output.ToString();
    }

    // Returns the lines under a heading, up to the next blank line.
    private static string Section(string output, string title)
    {
        var lines = output.Split(Environment.NewLine);
        var start = Array.FindIndex(lines, l => l.StartsWith(title));
        Assert.True(start >= 0, $"Heading '{title}' not found in output.");
        return string.Join("\n", lines.Skip(start + 1).TakeWhile(l => l.Length > 0));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BlankInput_PrintsNoNameMessage(string input)
    {
        var output = await Run(input, new PokeApiMock());
        Assert.Contains("No Pokémon name entered!", output);
    }

    [Fact]
    public async Task UnknownPokemon_PrintsNotFoundMessage()
    {
        var output = await Run("missingno", new PokeApiMock());
        Assert.Contains("Pokémon \"missingno\" could not be found", output);
    }

    [Fact]
    public async Task Input_IsTrimmedAndLowercased()
    {
        var api = new PokeApiMock();
        api.Pokemon["pikachu"] = MakePokemon("pikachu", "electric");
        api.Types["electric"] = MakeType("electric");

        var output = await Run("  PIKACHU ", api);

        Assert.Contains("Pikachu Type: Electric", output);
    }

    [Fact]
    public async Task WeakWhenAttacking_ShowsHalfDamageTo_NotDoubleDamageTo()
    {
        var api = new PokeApiMock();
        api.Pokemon["bulbasaur"] = MakePokemon("bulbasaur", "grass");
        api.Types["grass"] = MakeType("grass", doubleTo: ["water"], halfTo: ["fire"]);

        var output = await Run("bulbasaur", api);

        var weak = Section(output, "Weak when attacking");
        Assert.Contains("Fire", weak);
        Assert.DoesNotContain("Water", weak);

        var strong = Section(output, "Strong when attacking");
        Assert.Contains("Water", strong);
        Assert.DoesNotContain("Fire", strong);
    }

    [Fact]
    public async Task DefenseSections_ShowMultipliers()
    {
        var api = new PokeApiMock();
        api.Pokemon["test"] = MakePokemon("test", "a");
        api.Types["a"] = MakeType("a",
            doubleFrom: ["fire"], halfFrom: ["water"], noFrom: ["ghost"]);

        var output = await Run("test", api);

        Assert.Contains("Fire (2x)", Section(output, "Weak when taking damage from"));
        Assert.Contains("Water (0.5x)", Section(output, "Resists damage from"));
        Assert.Contains("Ghost", Section(output, "Immune to damage from"));
    }

    [Fact]
    public async Task EmptySection_PrintsNone()
    {
        var api = new PokeApiMock();
        api.Pokemon["test"] = MakePokemon("test", "a");
        api.Types["a"] = MakeType("a");

        var output = await Run("test", api);

        Assert.Contains("(none)", Section(output, "Immune to damage from"));
    }

    public static TheoryData<Exception, string> ErrorCases => new()
    {
        { new HttpRequestException("boom"), "Network/API error: boom" },
        { new TaskCanceledException(),      "The request timed out" },
        { new JsonException(),              "unexpected format" },
        { new InvalidOperationException("bad"), "Unexpected response: bad" },
    };

    [Theory]
    [MemberData(nameof(ErrorCases))]
    public async Task ApiFailure_PrintsFriendlyMessage(Exception thrown, string expected)
    {
        var output = await Run("pikachu", new ThrowingPokeApiClient(thrown));
        Assert.Contains(expected, output);
    }
}