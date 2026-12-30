-- VYRON core schema v0 (PROPOSED). STATUS: WRITTEN, NOT EXECUTED (no PostgreSQL in the authoring sandbox).
-- Principles: tenant id on every tenant-owned row, Row-Level Security FORCEd for the application role,
-- money as numeric, append-only audit log, username uniqueness enforced by the database.
BEGIN;

DO $$ BEGIN
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'vyron_app') THEN CREATE ROLE vyron_app NOLOGIN; END IF;
END $$;

CREATE SCHEMA IF NOT EXISTS tenancy;
CREATE SCHEMA IF NOT EXISTS plans;
CREATE SCHEMA IF NOT EXISTS identity;
CREATE SCHEMA IF NOT EXISTS audit;

CREATE TABLE tenancy.customers (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  display_name text NOT NULL CHECK (length(btrim(display_name)) > 0),
  status      text NOT NULL DEFAULT 'pending' CHECK (status IN ('pending','confirmed','active','suspended','closed')),
  created_at  timestamptz NOT NULL DEFAULT now(),
  row_version bigint NOT NULL DEFAULT 1
);

CREATE TABLE tenancy.stores (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  customer_id uuid NOT NULL REFERENCES tenancy.customers(id),
  name        text NOT NULL CHECK (length(btrim(name)) > 0),
  status      text NOT NULL DEFAULT 'active' CHECK (status IN ('active','frozen','closed')),
  created_at  timestamptz NOT NULL DEFAULT now(),
  UNIQUE (id, customer_id)
);

CREATE TABLE plans.plans (
  id         text PRIMARY KEY,
  rank       int  NOT NULL UNIQUE,
  max_stores int  CHECK (max_stores IS NULL OR max_stores >= 1)
);
CREATE TABLE plans.features (
  id           text PRIMARY KEY,
  module       text NOT NULL,
  min_plan     text NOT NULL REFERENCES plans.plans(id),
  on_downgrade text NOT NULL CHECK (on_downgrade IN ('r','h'))
);
CREATE TABLE plans.feature_dependencies (
  feature_id text NOT NULL REFERENCES plans.features(id),
  depends_on text NOT NULL REFERENCES plans.features(id),
  PRIMARY KEY (feature_id, depends_on),
  CHECK (feature_id <> depends_on)
);
CREATE TABLE plans.subscriptions (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  customer_id uuid NOT NULL REFERENCES tenancy.customers(id),
  plan_id     text NOT NULL REFERENCES plans.plans(id),
  state       text NOT NULL CHECK (state IN ('active','suspended','expired')),
  starts_on   date NOT NULL,
  expires_on  date,
  created_at  timestamptz NOT NULL DEFAULT now(),
  CHECK (expires_on IS NULL OR expires_on >= starts_on)
);
CREATE UNIQUE INDEX one_active_subscription_per_customer ON plans.subscriptions (customer_id) WHERE state = 'active';
CREATE TABLE plans.subscription_history (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  customer_id uuid NOT NULL REFERENCES tenancy.customers(id),
  old_plan    text REFERENCES plans.plans(id),
  new_plan    text NOT NULL REFERENCES plans.plans(id),
  acted_by    uuid NOT NULL,
  reason      text NOT NULL CHECK (length(btrim(reason)) > 0),
  at          timestamptz NOT NULL DEFAULT now()
);

-- Usernames are globally unique and never reused; closed accounts keep a tombstone.
CREATE TABLE identity.username_reservations (
  username_norm text PRIMARY KEY CHECK (username_norm = lower(username_norm) AND length(username_norm) BETWEEN 3 AND 64),
  customer_id   uuid REFERENCES tenancy.customers(id),
  state         text NOT NULL CHECK (state IN ('active','tombstone')),
  created_at    timestamptz NOT NULL DEFAULT now(),
  closed_at     timestamptz
);
CREATE TABLE identity.users (
  id                   uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  customer_id          uuid REFERENCES tenancy.customers(id),          -- NULL only for the platform owner
  username_norm        text NOT NULL UNIQUE REFERENCES identity.username_reservations(username_norm),
  password_hash        text NOT NULL,                                  -- Argon2id, never plaintext
  must_change_password boolean NOT NULL DEFAULT true,
  is_owner             boolean NOT NULL DEFAULT false,
  mfa_enrolled         boolean NOT NULL DEFAULT false,
  created_at           timestamptz NOT NULL DEFAULT now(),
  CHECK (is_owner = (customer_id IS NULL))
);

CREATE TABLE audit.audit_log (
  id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  at          timestamptz NOT NULL DEFAULT now(),
  actor_id    uuid,
  customer_id uuid,
  action      text NOT NULL,
  target      text,
  result      text NOT NULL CHECK (result IN ('success','denied','failed')),
  request_id  text,
  details     jsonb NOT NULL DEFAULT '{}'::jsonb,
  prev_hash   bytea,
  hash        bytea
);

-- Row-Level Security: the application sets app.customer_id per transaction (SET LOCAL) from the authenticated principal.
-- app.scope = 'platform' is set only by owner-authenticated code paths (support-access sessions refine this later).
CREATE FUNCTION tenancy.current_customer() RETURNS uuid LANGUAGE sql STABLE AS
  $$ SELECT NULLIF(current_setting('app.customer_id', true), '')::uuid $$;
CREATE FUNCTION tenancy.is_platform() RETURNS boolean LANGUAGE sql STABLE AS
  $$ SELECT COALESCE(current_setting('app.scope', true), '') = 'platform' $$;

DO $$
DECLARE t text;
BEGIN
  FOREACH t IN ARRAY ARRAY['tenancy.stores','plans.subscriptions','plans.subscription_history','identity.users','audit.audit_log'] LOOP
    EXECUTE format('ALTER TABLE %s ENABLE ROW LEVEL SECURITY', t);
    EXECUTE format('ALTER TABLE %s FORCE ROW LEVEL SECURITY', t);
    EXECUTE format('CREATE POLICY tenant_isolation ON %s USING (customer_id = tenancy.current_customer() OR tenancy.is_platform()) WITH CHECK (customer_id = tenancy.current_customer() OR tenancy.is_platform())', t);
  END LOOP;
END $$;
ALTER TABLE tenancy.customers ENABLE ROW LEVEL SECURITY;
ALTER TABLE tenancy.customers FORCE ROW LEVEL SECURITY;
CREATE POLICY tenant_isolation ON tenancy.customers USING (id = tenancy.current_customer() OR tenancy.is_platform()) WITH CHECK (id = tenancy.current_customer() OR tenancy.is_platform());

GRANT USAGE ON SCHEMA tenancy, plans, identity, audit TO vyron_app;
GRANT SELECT, INSERT, UPDATE ON tenancy.customers, tenancy.stores, plans.subscriptions, identity.users, identity.username_reservations TO vyron_app;
GRANT SELECT ON plans.plans, plans.features, plans.feature_dependencies TO vyron_app;
GRANT SELECT, INSERT ON plans.subscription_history, audit.audit_log TO vyron_app;
REVOKE UPDATE, DELETE, TRUNCATE ON audit.audit_log FROM vyron_app;        -- append-only
REVOKE UPDATE, DELETE, TRUNCATE ON plans.subscription_history FROM vyron_app;

COMMIT;
