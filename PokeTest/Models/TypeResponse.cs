using System.Text.Json.Serialization;

namespace PokeTest.Models;

public record TypeResponse(
    string Name,
    [property: JsonPropertyName("damage_relations")] DamageRelations DamageRelations);

public record DamageRelations(
    [property: JsonPropertyName("double_damage_from")] List<NamedResource> DoubleDamageFrom,
    [property: JsonPropertyName("half_damage_from")]   List<NamedResource> HalfDamageFrom,
    [property: JsonPropertyName("no_damage_from")]     List<NamedResource> NoDamageFrom,
    [property: JsonPropertyName("double_damage_to")]   List<NamedResource> DoubleDamageTo,
    [property: JsonPropertyName("half_damage_to")]     List<NamedResource> HalfDamageTo,
    [property: JsonPropertyName("no_damage_to")]       List<NamedResource> NoDamageTo);