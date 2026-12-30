.DEFAULT_GOAL := help
.PHONY: help check db-up db-down db-logs backend-test app-test e2e-test

help: ## List targets
	@grep -E '^[a-zA-Z_-]+:.*?## ' $(MAKEFILE_LIST) | awk 'BEGIN{FS=":.*?## "}{printf "  %-14s %s\n",$$1,$$2}'

check: ## Run the foundation check (docs, structure, secrets scan, scope guard)
	@bash scripts/check_foundation.sh

db-up: ## Start local PostgreSQL (requires Docker and a .env file)
	docker compose up -d postgres

db-down: ## Stop local PostgreSQL
	docker compose down

db-logs: ## Tail PostgreSQL logs
	docker compose logs -f postgres

backend-test: ## NOT IMPLEMENTED — backend arrives in Phase 3
	@echo "NOT IMPLEMENTED (Phase 3): no backend code exists yet."; exit 1

app-test: ## NOT IMPLEMENTED — Flutter apps arrive in Phase 2+
	@echo "NOT IMPLEMENTED (Phase 2+): no Flutter code exists yet."; exit 1

e2e-test: ## NOT IMPLEMENTED — E2E suite arrives in Phase 11
	@echo "NOT IMPLEMENTED (Phase 11): no E2E suite exists yet."; exit 1
