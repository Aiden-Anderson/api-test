using System.Text.Json;
using PokeTest.Models;
using PokeTest.Services;

namespace PokeTest;

public class ConsoleApp
{
    private readonly MatchingService _matching;
    private readonly TextReader _in;
    private readonly TextWriter _out;

    public ConsoleApp(MatchingService matching, TextReader input, TextWriter output)
    {
        _matching = matching;
        _in = input;
        _out = output;
    }

    public async Task RunAsync()
    {
        _out.WriteLine("Enter a Pokémon's name to see its strengths and weaknesses:");
        var input = _in.ReadLine()?.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(input))
        {
            _out.WriteLine("No Pokémon name entered!");
            return;
        }

        try
        {
            var result = await _matching.GetMatchingAsync(input);

            if (result is null)
            {
                _out.WriteLine($"Pokémon \"{input}\" could not be found :( If the name has spaces, use hyphens.");
                return;
            }

            Display(result);
        }
        catch (HttpRequestException ex)
        {
            _out.WriteLine($"Network/API error: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            _out.WriteLine("The request timed out. Please try again.");
        }
        catch (JsonException)
        {
            _out.WriteLine("The API returned data in an unexpected format.");
        }
        catch (InvalidOperationException ex)
        {
            _out.WriteLine($"Unexpected response: {ex.Message}");
        }
    }

    private void Display(MatchingResult result)
    {
        var types = result.TypeDamages;
        var defense = result.Defense;

        _out.WriteLine();
        _out.WriteLine($"{Capitalize(result.Name)} Type: {string.Join(" / ", result.TypeNames.Select(Capitalize))}");
        _out.WriteLine();

        Print("Strong when attacking (per Pokémon's type)",
            FormatAttack(types, r => r.DoubleDamageTo), Environment.NewLine + "  ");

        Print("Weak when attacking (per Pokémon's type)",
            FormatAttack(types, r => r.HalfDamageTo), Environment.NewLine + "  ");

        Print("Deals no damage when attacking (per Pokémon's type)",
            FormatAttack(types, r => r.NoDamageTo), Environment.NewLine + "  ");

        Print("Weak when taking damage from",
            defense.Where(d => d.Value > 1)
                   .OrderByDescending(d => d.Value)
                   .Select(d => $"{Capitalize(d.Key)} ({d.Value}x)"));

        Print("Resists damage from",
            defense.Where(d => d.Value is > 0 and < 1)
                   .OrderBy(d => d.Value)
                   .Select(d => $"{Capitalize(d.Key)} ({d.Value}x)"));

        Print("Immune to damage from",
            defense.Where(d => d.Value == 0)
                   .Select(d => Capitalize(d.Key)));
    }

    private static IEnumerable<string> FormatAttack(
        IEnumerable<TypeResponse> types,
        Func<DamageRelations, List<NamedResource>> selector) =>
        types.Where(t => selector(t.DamageRelations).Count > 0)
             .Select(t => $"{Capitalize(t.Name)} => " +
                 string.Join(", ", selector(t.DamageRelations)
                     .Select(x => Capitalize(x.Name))
                     .OrderBy(n => n)));

    private static string Capitalize(string s) =>
        string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s[1..];

    private void Print(string title, IEnumerable<string> items, string separator = ", ")
    {
        var list = items.ToList();
        _out.WriteLine($"{title}:");
        _out.WriteLine(list.Count == 0 ? "  (none)" : $"  {string.Join(separator, list)}");
        _out.WriteLine();
    }
}