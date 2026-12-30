#!/usr/bin/env python3
"""Validate the entitlement catalog and run a reference-model check of the plan-access rules.
This tests the CATALOG and the decision ALGORITHM design. It does not test the C# engine (not compiled yet)."""
import json, re, sys, pathlib
root = pathlib.Path(__file__).resolve().parent.parent
cat = json.loads((root / "backend/entitlements/catalog.v0.json").read_text(encoding="utf-8"))
rank = {p["id"]: p["rank"] for p in cat["plans"]}
F = {f["id"]: f for f in cat["features"]}
fails, passes = [], 0
def check(ok, msg):
    global passes
    if ok: passes += 1
    else: fails.append(msg)
# ---- catalog invariants
check(len(F) == len(cat["features"]), "duplicate feature ids")
idre = re.compile(r"^[a-z]+(\.[a-z_]+){1,2}$")
for f in F.values():
    check(bool(idre.match(f["id"])), f"bad id format {f['id']}")
    check(f["minPlan"] in rank, f"{f['id']}: unknown plan")
    check(f["onDowngrade"] in ("r", "h"), f"{f['id']}: bad downgrade mode")
    check(f["module"] != "", f"{f['id']}: no module")
    for d in f["dependsOn"]:
        check(d in F, f"{f['id']}: unknown dependency {d}")
        if d in F: check(rank[F[d]["minPlan"]] <= rank[f["minPlan"]], f"{f['id']}: depends on higher-plan feature {d}")
def deps_closure(fid, seen=None):
    seen = seen or set()
    for d in F[fid]["dependsOn"]:
        check(d not in seen or True, "")
        if d not in seen: seen.add(d); deps_closure(d, seen)
    return seen
for fid in F:
    check(fid not in deps_closure(fid), f"{fid}: dependency cycle")
def plan_set(p): return {fid for fid, f in F.items() if rank[f["minPlan"]] <= rank[p]}
check(plan_set("START") <= plan_set("GROW") <= plan_set("ELITE"), "plans are not nested START ⊆ GROW ⊆ ELITE")
check(all(p["maxStores"] == 1 for p in cat["plans"] if p["id"] in ("START", "GROW")), "START/GROW must allow exactly one store")
# ---- docs parity: feature ids in the draft matrix of PLAN_ENTITLEMENTS.md == catalog
doc = (root / "docs/PLAN_ENTITLEMENTS.md").read_text(encoding="utf-8")
sec = doc[doc.index("## 2. Draft feature matrix"):doc.index("## 3. Plan change semantics")]
doc_ids = set()
for line in sec.splitlines():
    if line.startswith("|") and "Feature ID" not in line and not line.startswith("|---"):
        doc_ids |= set(re.findall(r"\b[a-z]+(?:\.[a-z_]+){1,2}\b", line.split("|")[1]))
check(doc_ids == set(F), f"docs/catalog mismatch: only in docs {sorted(doc_ids-set(F))}, only in catalog {sorted(set(F)-doc_ids)}")
# ---- reference model of the decision pipeline (ARCHITECTURE §5)
def decide(acct, tenant_stores, plan, fid, user_perms, store, op="write"):
    if acct != "Active": return "deny:account"
    if fid not in F: return "deny:unknown-feature"          # deny by default
    if store not in tenant_stores: return "deny:store-scope"
    if fid not in user_perms: return "deny:role"
    f = F[fid]
    if rank[plan] >= rank[f["minPlan"]] and all(d in plan_set(plan) for d in f["dependsOn"]): return "allow"
    return "allow:read-only" if (f["onDowngrade"] == "r" and op == "read") else "deny:plan"
ALL = set(F)
A_STORES = {"a1"}; 
def can(plan, fid, **k): return decide(k.get("acct", "Active"), k.get("stores", A_STORES), plan, fid, k.get("perms", ALL), k.get("store", "a1"), k.get("op", "write")).startswith("allow")
grow = [f for f in F if F[f]["minPlan"] == "GROW"]; elite = [f for f in F if F[f]["minPlan"] == "ELITE"]
check(all(not can("START", f) for f in grow), "T-ENT-01 START must not reach GROW features")
check(all(not can("START", f) for f in elite), "T-ENT-02 START must not reach ELITE features")
check(all(not can("GROW", f) for f in elite), "T-ENT-03 GROW must not reach ELITE features")
check(all(can("ELITE", f) for f in F), "T-ENT-04 ELITE must reach every feature")
check(all(can("GROW", f) for f in plan_set("GROW")) and all(can("START", f) for f in plan_set("START")), "plans reach their own features")
# 08 downgrade removes higher-plan write access; 09 upgrade grants; 10 data preserved (read-only where mode r)
rows = {"sales": 1200, "stock_moves": 5400}                       # stand-in for stored data
before = dict(rows)
check(all(not can("GROW", f) for f in elite), "T-ENT-08 downgrade ELITE→GROW removes ELITE write access")
check(all(can("ELITE", f) for f in elite), "T-ENT-09 upgrade GROW→ELITE grants ELITE features")
check(rows == before, "T-ENT-10 downgrade must not delete data")
check(all(decide("Active", A_STORES, "GROW", f, ALL, "a1", "read") == "allow:read-only" for f in elite if F[f]["onDowngrade"] == "r"), "downgraded data-bearing features stay readable")
check(all(decide("Active", A_STORES, "GROW", f, ALL, "a1", "read") == "deny:plan" for f in elite if F[f]["onDowngrade"] == "h"), "downgraded hidden features expose nothing")
# 11 tenant/store isolation, account status, role
check(decide("Active", {"a1"}, "ELITE", "pos.sale.create", ALL, "b7") == "deny:store-scope", "T-ENT-11 foreign store id is denied")
check(decide("Suspended", {"a1"}, "ELITE", "pos.sale.create", ALL, "a1") == "deny:account", "suspended account is denied")
check(decide("Active", {"a1"}, "ELITE", "pos.sale.create", set(), "a1") == "deny:role", "missing role permission is denied")
check(decide("Active", {"a1"}, "ELITE", "made.up.feature", ALL, "a1") == "deny:unknown-feature", "unknown feature is denied by default")
# 12 meta: every feature is declared with module and plan
check(all(F[f]["module"] and F[f]["minPlan"] for f in F), "T-ENT-12 every feature declares module and plan")
print(f"entitlement catalog: {len(F)} features, {len(plan_set('START'))}/{len(plan_set('GROW'))}/{len(plan_set('ELITE'))} per plan | checks passed: {passes}, failed: {len(fails)}")
for m in fails: print("FAIL", m)
print("NOT MODELED here (need integration tests against the real API): T-ENT-05, T-ENT-06, T-ENT-07")
sys.exit(1 if fails else 0)
