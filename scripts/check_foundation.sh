#!/usr/bin/env bash
# VYRON foundation check — verifies repository hygiene only. It does NOT test any application behavior.
set -u
cd "$(dirname "$0")/.."
pass=0; fail=0
ok()  { echo "PASS  $1"; pass=$((pass+1)); }
bad() { echo "FAIL  $1"; fail=$((fail+1)); }

# 1. Required documents (25 from the master prompt §24 + planning extras)
required_docs="PROJECT_MASTER_SPEC ARCHITECTURE DATABASE_DESIGN SECURITY_MODEL SECURITY_HARDENING OWNER_CENTER_SPEC AI_SYSTEM_SPEC API_CONTRACT BRAND_IDENTITY DESIGN_SYSTEM MOTION_DESIGN_SPEC ICONOGRAPHY_SPEC VISUALIZATION_ENGINE OFFLINE_SYNC_SPEC HARDWARE_INTEGRATION PLAN_ENTITLEMENTS DEVELOPMENT_GUIDE TEST_STRATEGY TEST_RESULTS PROJECT_STATUS KNOWN_LIMITATIONS DEPLOYMENT_GUIDE DISASTER_RECOVERY CHANGELOG SECURITY_OPERATIONS COMPLIANCE_REVIEW IMPLEMENTATION_PLAN RISK_REGISTER OPEN_QUESTIONS ENVIRONMENT_REPORT COST_REGISTER UI_PATTERN_RESEARCH UX_INFORMATION_ARCHITECTURE DESIGN_ACCEPTANCE_CHECKLIST"
for d in $required_docs; do
  f="docs/$d.md"
  if [ -s "$f" ]; then ok "doc exists: $f"; else bad "doc missing or empty: $f"; fi
  if [ -s "$f" ] && head -12 "$f" | grep -q '^> Status:'; then :; elif [ -s "$f" ]; then bad "no '> Status:' line in first 12 lines: $f"; fi
done

# 2. Brand reference integrity
if (cd docs/brand/reference && sha256sum -c SHA256SUMS >/dev/null 2>&1); then ok "brand reference checksum matches"; else bad "brand reference checksum mismatch or missing"; fi

# 3. No secret-bearing files committed
bad_files=$(find . -path ./.git -prune -o -type f \( -name '.env' -o -name '*.pem' -o -name '*.key' -o -name '*.pfx' -o -name '*.p12' -o -name '*.jks' -o -name '*.keystore' \) -print)
if [ -z "$bad_files" ]; then ok "no secret-bearing files present"; else bad "secret-bearing files present: $bad_files"; fi

# 4. Secret-pattern scan over text files
pat='-----BEGIN [A-Z ]*PRIVATE KEY-----|AKIA[0-9A-Z]{16}|ghp_[A-Za-z0-9]{36}|sk-[A-Za-z0-9]{32,}|AIza[0-9A-Za-z_-]{35}|nvapi-[A-Za-z0-9_-]{30,}'
hits=$(grep -rIEl --exclude-dir=.git --exclude=check_foundation.sh -e "$pat" . 2>/dev/null | tr '\n' ' ' || true)
if [ -z "$hits" ]; then ok "no known secret patterns found"; else bad "possible secrets in: $hits"; fi

# 5. .env.example holds placeholders only
if grep -E '^(.*(PASSWORD|KEY|SECRET).*)=' .env.example | grep -vq 'CHANGE_ME'; then bad ".env.example has a secret-like variable without CHANGE_ME placeholder"; else ok ".env.example secret variables are placeholders"; fi
if grep -q 'POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:?' docker-compose.yml; then ok "docker-compose requires POSTGRES_PASSWORD from environment"; else bad "docker-compose may embed a database password"; fi

# 6. Scope guard: no pharmacy functionality outside planning docs
pharm=$(grep -rIil --exclude-dir=.git --exclude-dir=docs --exclude=check_foundation.sh -E 'pharma|صيدل' . 2>/dev/null || true)
pharm_names=$(find . -path ./.git -prune -o -iname '*pharma*' -print)
if [ -z "$pharm" ] && [ -z "$pharm_names" ]; then ok "scope guard: no pharmacy-related files or content outside docs/"; else bad "pharmacy-related content found: $pharm $pharm_names"; fi


# 7. Identity guards (owner brief 2026-12-17): legacy name only in identity-history notes; one official tagline
legacy=$(grep -rIil --exclude-dir=.git --exclude=check_foundation.sh -E 'DZ[ _-]?BUSINESS[ _-]?OS' . 2>/dev/null | grep -vE '^\./docs/(OPEN_QUESTIONS|PROJECT_MASTER_SPEC|CHANGELOG)\.md$' | tr '\n' ' ' || true)
if [ -z "$legacy" ]; then ok "legacy project name confined to identity-history notes"; else bad "legacy project name found in: $legacy"; fi
slog=$(grep -rIil --exclude-dir=.git --exclude=check_foundation.sh -E 'SMARTER BUSINESS|GREATER CONTROL|Innovation\. Performance\. Freedom|One Platform\. Complete Business Control' . 2>/dev/null | tr '\n' ' ' || true)
if [ -z "$slog" ]; then ok "no unapproved tagline present"; else bad "unapproved tagline found in: $slog"; fi
if grep -q 'Beyond Business. Beyond Control.' docs/BRAND_IDENTITY.md && grep -q 'Beyond Business. Beyond Control.' README.md; then ok "official tagline present in BRAND_IDENTITY.md and README.md"; else bad "official tagline missing from BRAND_IDENTITY.md or README.md"; fi

# 8. Design assets (Phase 2): present, well-formed, offline, labeled
for f in design/preview/vyron-design-preview.html design/tokens/tokens.json design/tokens/tokens.css design/README.md; do
  if [ -s "$f" ]; then ok "design file exists: $f"; else bad "design file missing: $f"; fi
done
n_brand=$(ls assets/brand/logo/*.png 2>/dev/null | wc -l); n_icon=$(ls assets/icons/svg/*.svg 2>/dev/null | wc -l)
if [ "$n_brand" -ge 8 ]; then ok "brand logo PNG assets: $n_brand"; else bad "expected >= 8 brand logo PNGs, found $n_brand"; fi
if [ "$n_icon" -ge 34 ]; then ok "icon SVGs: $n_icon"; else bad "expected >= 34 icon SVGs, found $n_icon"; fi
if python3 - <<'PY'
import glob,json,sys,xml.dom.minidom
for f in glob.glob("assets/**/*.svg",recursive=True): xml.dom.minidom.parse(f)
json.load(open("design/tokens/tokens.json"))
PY
then ok "SVG files well-formed and tokens.json valid"; else bad "SVG or tokens.json invalid"; fi
if grep -Eo 'https?://[^"'"'"' )>]+' design/preview/vyron-design-preview.html | grep -v 'www.w3.org' | grep -q .; then bad "preview references an external URL"; else ok "preview is self-contained (no external URLs)"; fi
if grep -q 'SYNTHETIC SAMPLE DATA' design/preview/vyron-design-preview.html && grep -q 'UI ONLY' design/preview/vyron-design-preview.html; then ok "preview labeled UI ONLY / SYNTHETIC SAMPLE DATA"; else bad "preview lacks UI ONLY / SYNTHETIC label"; fi

# 9. Security hardening artifacts (reference configs; static checks only, not a security test)
for f in infra/security/nginx-security.conf .github/workflows/security.yml .github/dependabot.yml SECURITY.md; do
  if [ -s "$f" ]; then ok "security artifact exists: $f"; else bad "security artifact missing: $f"; fi
done
if grep -q "Strict-Transport-Security" infra/security/nginx-security.conf && grep -q "Content-Security-Policy" infra/security/nginx-security.conf && grep -q "frame-ancestors 'none'" infra/security/nginx-security.conf && ! grep -q "'unsafe-eval'" infra/security/nginx-security.conf && ! grep -q "script-src[^;]*'unsafe-inline'" infra/security/nginx-security.conf; then ok "edge config sets HSTS and a strict CSP"; else bad "edge config lacks HSTS/CSP essentials"; fi
if grep -q "data:image/webp" design/preview/vyron-design-preview.html; then ok "preview embeds the logo assets"; else bad "preview lacks embedded logo assets"; fi

# 10. Phase 3 backend foundation (static checks only; the C# code has NEVER been compiled here)
for f in backend/Vyron.slnx backend/Directory.Build.props backend/entitlements/catalog.v0.json backend/src/BuildingBlocks/Money.cs backend/src/Modules/Entitlements/EntitlementEngine.cs backend/src/Vyron.Host/Program.cs backend/db/migrations/0001_core.sql backend/db/migrations/0002_seed_plans.sql backend/db/tests/rls_isolation.sql .github/workflows/backend.yml; do
  if [ -s "$f" ]; then ok "backend file exists: $f"; else bad "backend file missing: $f"; fi
done
if out=$(python3 scripts/validate_entitlements.py 2>&1); then ok "entitlement catalog valid and reference model passes ($(echo "$out" | head -1 | cut -d'|' -f1 | xargs))"; else bad "entitlement validation failed: $out"; fi
seed=backend/db/migrations/0002_seed_plans.sql; before=$(sha256sum "$seed" | cut -d' ' -f1); python3 scripts/gen_seed_sql.py >/dev/null; after=$(sha256sum "$seed" | cut -d' ' -f1)
if [ "$before" = "$after" ]; then ok "seed SQL is in sync with the catalog"; else bad "seed SQL was out of sync with the catalog (regenerated; commit the change)"; fi
if grep -rEn --include=*.cs '\b(double|float)\b' backend/src >/dev/null 2>&1; then bad "floating point type found in backend/src (money must be decimal)"; else ok "no double/float in backend source"; fi
if grep -q "TreatWarningsAsErrors>true" backend/Directory.Build.props && grep -q "FORCE ROW LEVEL SECURITY" backend/db/migrations/0001_core.sql && grep -q "REVOKE UPDATE, DELETE, TRUNCATE ON audit.audit_log" backend/db/migrations/0001_core.sql; then ok "warnings are errors; RLS is forced; audit log is append-only"; else bad "backend hardening settings missing"; fi
open=$(tr -cd '(' < backend/db/migrations/0001_core.sql | wc -c); close=$(tr -cd ')' < backend/db/migrations/0001_core.sql | wc -c)
if [ "$open" -eq "$close" ]; then ok "migration parentheses balanced"; else bad "migration parentheses unbalanced ($open/$close)"; fi

# 11. Audit hash chain reference (executed) and its generated C# vector
vec=backend/tests/Vyron.BuildingBlocks.Tests/AuditChainVectorTests.cs; before=$(sha256sum "$vec" 2>/dev/null | cut -d' ' -f1)
if out=$(python3 scripts/audit_chain_reference.py 2>&1); then ok "audit chain reference detects edit, delete and reorder"; else bad "audit chain reference failed: $out"; fi
after=$(sha256sum "$vec" 2>/dev/null | cut -d' ' -f1)
if [ -n "$before" ] && [ "$before" = "$after" ]; then ok "C# audit vector is in sync with the preview sample"; else bad "C# audit vector was out of sync (regenerated; commit it)"; fi

echo "----"
echo "Foundation check: $pass passed, $fail failed"
[ "$fail" -eq 0 ]
