-- RLS isolation test (STATUS: WRITTEN, NOT EXECUTED). Run as a superuser after 0001 and 0002:
--   psql -v ON_ERROR_STOP=1 -f db/tests/rls_isolation.sql
BEGIN;
INSERT INTO tenancy.customers (id, display_name) VALUES ('00000000-0000-0000-0000-00000000000a','A'), ('00000000-0000-0000-0000-00000000000b','B');
INSERT INTO tenancy.stores (customer_id, name) VALUES ('00000000-0000-0000-0000-00000000000a','A1'), ('00000000-0000-0000-0000-00000000000b','B1');
SET LOCAL ROLE vyron_app;
SET LOCAL app.customer_id = '00000000-0000-0000-0000-00000000000a';
DO $$ BEGIN
  ASSERT (SELECT count(*) FROM tenancy.stores) = 1, 'tenant A must see exactly its own store';
  ASSERT (SELECT count(*) FROM tenancy.customers) = 1, 'tenant A must see only itself';
  BEGIN
    INSERT INTO tenancy.stores (customer_id, name) VALUES ('00000000-0000-0000-0000-00000000000b','evil');
    RAISE EXCEPTION 'cross-tenant insert was allowed';
  EXCEPTION WHEN insufficient_privilege OR check_violation THEN NULL;  -- expected: blocked by the WITH CHECK policy
  END;
  BEGIN
    UPDATE audit.audit_log SET action = 'x';
    RAISE EXCEPTION 'audit log update was allowed';
  EXCEPTION WHEN insufficient_privilege THEN NULL;                     -- expected: append-only
  END;
END $$;
SET LOCAL app.customer_id = '';
DO $$ BEGIN ASSERT (SELECT count(*) FROM tenancy.stores) = 0, 'no tenant set must see nothing (deny by default)'; END $$;
ROLLBACK;
