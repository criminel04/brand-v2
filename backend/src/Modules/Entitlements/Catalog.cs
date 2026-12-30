using System.Text.Json;

namespace Vyron.Entitlements;

public enum PlanId { Start = 0, Grow = 1, Elite = 2 }
public enum DowngradeMode { ReadOnly, Hidden }

public sealed record FeatureDef(string Id, string Module, PlanId MinPlan, DowngradeMode OnDowngrade, IReadOnlyList<string> DependsOn);

public sealed class Catalog
{
    public Catalog(IReadOnlyDictionary<string, FeatureDef> features, IReadOnlyDictionary<PlanId, int?> maxStores)
    {
        Features = features;
        MaxStores = maxStores;
    }

    public IReadOnlyDictionary<string, FeatureDef> Features { get; }
    public IReadOnlyDictionary<PlanId, int?> MaxStores { get; }
}

public static class CatalogLoader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    private sealed record PlanDto(string Id, int Rank, int? MaxStores);
    private sealed record FeatureDto(string Id, string Module, string MinPlan, string OnDowngrade, List<string> DependsOn);
    private sealed record CatalogDto(List<PlanDto> Plans, List<FeatureDto> Features);

    public static Catalog LoadFromFile(string path) => Parse(File.ReadAllText(path));

    public static Catalog Parse(string json)
    {
        var dto = JsonSerializer.Deserialize<CatalogDto>(json, Options)
                  ?? throw new InvalidDataException("Entitlement catalog is empty.");

        var features = new Dictionary<string, FeatureDef>(StringComparer.Ordinal);
        foreach (var f in dto.Features)
        {
            var def = new FeatureDef(f.Id, f.Module, ParsePlan(f.MinPlan), f.OnDowngrade == "r" ? DowngradeMode.ReadOnly : DowngradeMode.Hidden, f.DependsOn);
            if (!features.TryAdd(def.Id, def)) throw new InvalidDataException($"Duplicate feature id {def.Id}.");
        }

        foreach (var f in features.Values)
            foreach (var d in f.DependsOn)
                if (!features.TryGetValue(d, out var dep) || dep.MinPlan > f.MinPlan)
                    throw new InvalidDataException($"Feature {f.Id} has an invalid dependency {d}.");

        var stores = dto.Plans.ToDictionary(p => ParsePlan(p.Id), p => p.MaxStores);
        return new Catalog(features, stores);
    }

    private static PlanId ParsePlan(string id) => id switch
    {
        "START" => PlanId.Start,
        "GROW" => PlanId.Grow,
        "ELITE" => PlanId.Elite,
        _ => throw new InvalidDataException($"Unknown plan {id}."),
    };
}
