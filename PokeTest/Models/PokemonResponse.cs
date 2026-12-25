namespace PokeTest.Models;

public record PokemonResponse(
    string Name,
    List<TypeSlot> Types);

public record TypeSlot(
    int Slot,
    NamedResource Type);

public record NamedResource(
    string Name,
    string Url);