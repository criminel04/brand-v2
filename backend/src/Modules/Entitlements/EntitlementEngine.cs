namespace Vyron.Entitlements;

public enum AccountStatus { Pending, Confirmed, Active, Suspended, Closed }
public enum Operation { Read, Write }

public enum DecisionKind { Allow, AllowReadOnly, DenyAccount, DenyUnknownFeature, DenyStoreScope, DenyRole, DenyPlan }

public sealed record Decision(DecisionKind Kind)
{
    public bool IsAllowed => Kind is DecisionKind.Allow or DecisionKind.AllowReadOnly;
}

public sealed record AccessRequest(
    AccountStatus Account,
    PlanId Plan,
    string FeatureId,
    IReadOnlySet<string> UserPermissions,
    Guid StoreId,
    IReadOnlySet<Guid> TenantStores,
    Operation Operation);

/// <summary>Central, deny-by-default plan and feature decision. Tenant and store sets come from the
/// authenticated principal on the server, never from client-supplied identifiers alone.</summary>
public sealed class EntitlementEngine
{
    private readonly Catalog _catalog;

    public EntitlementEngine(Catalog catalog) => _catalog = catalog;

    public bool IsEnabled(PlanId plan, string featureId) =>
        _catalog.Features.TryGetValue(featureId, out var f)
        && plan >= f.MinPlan
        && f.DependsOn.All(d => IsEnabled(plan, d));

    public Decision Decide(AccessRequest r)
    {
        if (r.Account != AccountStatus.Active) return new(DecisionKind.DenyAccount);
        if (!_catalog.Features.TryGetValue(r.FeatureId, out var feature)) return new(DecisionKind.DenyUnknownFeature);
        if (!r.TenantStores.Contains(r.StoreId)) return new(DecisionKind.DenyStoreScope);
        if (!r.UserPermissions.Contains(r.FeatureId)) return new(DecisionKind.DenyRole);
        if (IsEnabled(r.Plan, r.FeatureId)) return new(DecisionKind.Allow);

        // Not included in the current plan: data-bearing features stay readable after a downgrade.
        return feature.OnDowngrade == DowngradeMode.ReadOnly && r.Operation == Operation.Read
            ? new(DecisionKind.AllowReadOnly)
            : new(DecisionKind.DenyPlan);
    }

    public IReadOnlyList<FeatureDef> FeaturesLostOnDowngrade(PlanId from, PlanId to) =>
        _catalog.Features.Values.Where(f => f.MinPlan <= from && f.MinPlan > to).OrderBy(f => f.Id, StringComparer.Ordinal).ToList();
}
