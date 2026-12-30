using Vyron.Entitlements;

namespace Vyron.Entitlements.Tests;

public sealed class EntitlementEngineTests
{
    private static readonly Catalog Cat = CatalogLoader.LoadFromFile(Path.Combine(AppContext.BaseDirectory, "catalog.v0.json"));
    private static readonly Guid StoreA = Guid.Parse("00000000-0000-0000-0000-0000000000a1");
    private static readonly Guid StoreB = Guid.Parse("00000000-0000-0000-0000-0000000000b7");
    private readonly EntitlementEngine _engine = new(Cat);

    private static IReadOnlySet<string> AllPerms => Cat.Features.Keys.ToHashSet();
    private static IEnumerable<string> Of(PlanId p) => Cat.Features.Values.Where(f => f.MinPlan == p).Select(f => f.Id);

    private bool Can(PlanId plan, string feature, Operation op = Operation.Write, AccountStatus acct = AccountStatus.Active,
        Guid? store = null, IReadOnlySet<string>? perms = null) =>
        _engine.Decide(new AccessRequest(acct, plan, feature, perms ?? AllPerms, store ?? StoreA, new HashSet<Guid> { StoreA }, op)).IsAllowed;

    [Fact] public void T_ENT_01_Start_cannot_reach_Grow_features() => Assert.All(Of(PlanId.Grow), f => Assert.False(Can(PlanId.Start, f)));
    [Fact] public void T_ENT_02_Start_cannot_reach_Elite_features() => Assert.All(Of(PlanId.Elite), f => Assert.False(Can(PlanId.Start, f)));
    [Fact] public void T_ENT_03_Grow_cannot_reach_Elite_features() => Assert.All(Of(PlanId.Elite), f => Assert.False(Can(PlanId.Grow, f)));
    [Fact] public void T_ENT_04_Elite_reaches_every_feature() => Assert.All(Cat.Features.Keys, f => Assert.True(Can(PlanId.Elite, f)));

    [Fact]
    public void T_ENT_08_Downgrade_removes_write_access_to_higher_plan_features() =>
        Assert.All(Of(PlanId.Elite), f => Assert.False(Can(PlanId.Grow, f)));

    [Fact]
    public void T_ENT_09_Upgrade_grants_the_new_plan_features() =>
        Assert.All(Of(PlanId.Elite), f => Assert.True(Can(PlanId.Elite, f)));

    [Fact]
    public void T_ENT_10_Data_bearing_features_stay_readable_after_downgrade_and_hidden_ones_expose_nothing()
    {
        foreach (var f in Cat.Features.Values.Where(x => x.MinPlan == PlanId.Elite))
        {
            var d = _engine.Decide(new AccessRequest(AccountStatus.Active, PlanId.Grow, f.Id, AllPerms, StoreA, new HashSet<Guid> { StoreA }, Operation.Read));
            Assert.Equal(f.OnDowngrade == DowngradeMode.ReadOnly ? DecisionKind.AllowReadOnly : DecisionKind.DenyPlan, d.Kind);
        }
    }

    [Fact]
    public void T_ENT_11_A_store_of_another_tenant_is_denied() =>
        Assert.False(Can(PlanId.Elite, "pos.sale.create", store: StoreB));

    [Fact] public void Suspended_accounts_are_denied() => Assert.False(Can(PlanId.Elite, "pos.sale.create", acct: AccountStatus.Suspended));
    [Fact] public void Missing_role_permission_is_denied() => Assert.False(Can(PlanId.Elite, "pos.sale.create", perms: new HashSet<string>()));

    [Fact]
    public void Unknown_features_are_denied_by_default() =>
        Assert.Equal(DecisionKind.DenyUnknownFeature,
            _engine.Decide(new AccessRequest(AccountStatus.Active, PlanId.Elite, "made.up.feature", AllPerms, StoreA, new HashSet<Guid> { StoreA }, Operation.Write)).Kind);

    [Fact]
    public void T_ENT_12_Every_feature_declares_a_module() => Assert.All(Cat.Features.Values, f => Assert.False(string.IsNullOrWhiteSpace(f.Module)));

    [Fact]
    public void Catalog_matches_the_approved_draft_counts()
    {
        Assert.Equal(18, Cat.Features.Values.Count(f => f.MinPlan <= PlanId.Start));
        Assert.Equal(30, Cat.Features.Values.Count(f => f.MinPlan <= PlanId.Grow));
        Assert.Equal(39, Cat.Features.Count);
        Assert.Equal(1, Cat.MaxStores[PlanId.Grow]);
        Assert.Null(Cat.MaxStores[PlanId.Elite]);
    }

    [Fact]
    public void Features_lost_on_downgrade_are_the_ones_above_the_new_plan() =>
        Assert.Equal(Of(PlanId.Elite).OrderBy(x => x, StringComparer.Ordinal).ToArray(),
            _engine.FeaturesLostOnDowngrade(PlanId.Elite, PlanId.Grow).Select(f => f.Id).ToArray());

    [Fact]
    public void A_dependency_on_a_higher_plan_feature_is_rejected_when_loading() =>
        Assert.Throws<InvalidDataException>(() => CatalogLoader.Parse(
            """{"plans":[{"id":"START","rank":0,"maxStores":1}],"features":[{"id":"a.b","module":"a","minPlan":"START","onDowngrade":"r","dependsOn":["c.d"]},{"id":"c.d","module":"c","minPlan":"ELITE","onDowngrade":"r","dependsOn":[]}]}"""));
}
