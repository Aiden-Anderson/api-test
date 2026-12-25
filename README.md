# PokeTest

A small .NET console app that takes a Pokémon's name and shows its type strengths and weaknesses, using data from [PokeAPI](https://pokeapi.co/).

## Features

- Looks up a Pokémon by name and finds its one or two types
- Shows what each of its types is strong against, weak against, and deals no damage to when attacking
- Shows the combined defensive matchups for dual types (4x, 2x, 0.5x, 0.25x, and immunities)
- Prints readable messages for blank input, unknown Pokémon, timeouts, network errors, and bad API responses

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download) or later

## Running the app

From the solution folder:

```
dotnet run --project PokeTest
```
```
Enter a Pokémon's name to see its strengths and weaknesses:
bulbasaur
```

### Tips for entering names

- Capitalization and surrounding spaces don't matter (`  Pikachu ` works)
- Names with spaces or punctuation use hyphens, as PokeAPI spells them: `mr-mime`, `ho-oh`, `tapu-koko`
- Some Pokémon with alternate forms need the form in the name, for example `deoxys-normal`

## Example output

```
Bulbasaur Type: Grass / Poison

Strong when attacking (per Pokémon's type):
  Grass => Ground, Rock, Water
  Poison => Fairy, Grass

...

Weak when taking damage from:
  Fire (2x), Ice (2x), Flying (2x), Psychic (2x)

Resists damage from:
  Grass (0.25x), Water (0.5x), Electric (0.5x), Fighting (0.5x), Fairy (0.5x)

Immune to damage from:
  (none)
```

## How to read the results

**Attacking sections** are listed per type. A move has only one type, so each of the Pokémon's types is shown separately:

- *Strong when attacking*: types that this type hits for 2x
- *Weak when attacking*: types that this type hits for 0.5x
- *Deals no damage when attacking*: types that this type can't hurt

These are based on the Pokémon's own types, not its actual moves. A Pokémon can learn moves of other types, which this app doesn't look at.

**Defending sections** combine all of the Pokémon's types, since incoming damage is affected by both:

- *Weak when taking damage from*: types that deal more than normal damage
- *Resists damage from*: types that deal reduced damage
- *Immune to damage from*: types that deal no damage (an immunity always overrides a weakness)

Types that aren't listed are neutral (1x).

## Error messages

| Situation | Message |
|---|---|
| Blank input | `No Pokémon name entered!` |
| Name not found | `Pokémon "<name>" could not be found :( ...` |
| Request takes longer than 10 seconds | `The request timed out. Please try again.` |
| No connection or server error | `Network/API error: ...` |
| Response isn't valid JSON | `The API returned data in an unexpected format.` |
| Empty response from the API | `Unexpected response: ...` |

## Running the tests

```
dotnet test
```

The tests use mock data and a stubbed HTTP layer, so they don't call PokeAPI and run without an internet connection.

## How it works

1. `ConsoleApp` reads the name and passes it to `MatchingService`.
2. `MatchingService` asks `IPokeApiClient` for the Pokémon, then fetches each of its types in parallel.
3. The defensive multipliers for each attacking type are multiplied across the Pokémon's types.
4. `ConsoleApp` prints the attacking info per type and the defensive info from the combined results.

## Data source

All data comes from [PokeAPI](https://pokeapi.co/). Please be mindful of their fair use policy if you modify the app to make many requests.