using System.Text.Json;

namespace TowerDefense.Core;

public sealed record EnemyProfile(int Health, int MoveIntervalMs)
{
    public int BaseDamage { get; init; } = 1;
}

public sealed record WaveDefinition(int EnemyCount, int SpawnIntervalMs)
{
    private static readonly EnemyProfile[] DefaultProfiles =
    {
        new(2, 350),
        new(1, 175),
        new(4, 700)
    };

    public EnemyProfile[]? Enemies { get; init; }

    internal EnemyProfile GetEnemyProfile(int index)
    {
        if (Enemies is { } enemies)
        {
            return enemies[index];
        }

        return DefaultProfiles[index % DefaultProfiles.Length];
    }

    public static WaveDefinition Load(string filePath)
    {
        return LoadAll(filePath)[0];
    }

    public static IReadOnlyList<WaveDefinition> LoadAll(string filePath)
    {
        using var file = File.OpenRead(filePath);
        using var document = JsonDocument.Parse(file);
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        JsonElement root = document.RootElement;

        if (root.ValueKind == JsonValueKind.Object)
        {
            return new[] { Validate(root.Deserialize<WaveDefinition>(options)) };
        }

        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
        {
            throw new InvalidDataException("Le fichier doit contenir au moins une vague.");
        }

        return root.EnumerateArray()
            .Select(wave => Validate(wave.Deserialize<WaveDefinition>(options)))
            .ToArray();
    }

    private static WaveDefinition Validate(WaveDefinition? wave)
    {
        if (wave is null || wave.SpawnIntervalMs < 1)
        {
            throw new InvalidDataException(
                "La vague doit avoir un intervalle d’apparition positif.");
        }

        if (wave.Enemies is { } enemies)
        {
            if (enemies.Length == 0 || enemies.Any(enemy =>
                enemy is null || enemy.Health < 1 || enemy.MoveIntervalMs < 1))
            {
                throw new InvalidDataException(
                    "La vague doit contenir des ennemis avec des PV et un intervalle positifs.");
            }

            return wave with { EnemyCount = enemies.Length };
        }

        if (wave.EnemyCount < 1)
        {
            throw new InvalidDataException("La vague doit contenir au moins un ennemi.");
        }

        return wave;
    }
}