.PHONY: help dev build test test-unit test-int test-arch up down infra clean lint format coverage restore watch urls status release

# Colors for output
CYAN := \033[0;36m
GREEN := \033[0;32m
YELLOW := \033[0;33m
RED := \033[0;31m
NC := \033[0m # No Color

# Project configuration
PROJECT_NAME := My.Api
NAMESPACE := My.Api
SOLUTION := My.Api.sln
PRESENTATION_PROJECT := src/$(NAMESPACE).Presentation/$(NAMESPACE).Presentation.csproj

# Docker configuration
COMPOSE_FILE := docker-compose.yml
COMPOSE_OVERRIDE := docker-compose.override.yml

## help: Show this help message
help:
	@echo ""
	@echo "$(CYAN)My.Api - Development Commands$(NC)"
	@echo "$(CYAN)=================================================$(NC)"
	@echo ""
	@echo "$(GREEN)Development:$(NC)"
	@echo "  make dev         Start infrastructure + run API with hot reload"
	@echo "  make watch       Run API with hot reload (no infrastructure)"
	@echo "  make restore     Restore NuGet packages"
	@echo ""
	@echo "$(GREEN)Building:$(NC)"
	@echo "  make build       Build the solution"
	@echo "  make clean       Clean build outputs"
	@echo ""
	@echo "$(GREEN)Testing:$(NC)"
	@echo "  make test        Run all tests"
	@echo "  make test-unit   Run unit tests only"
	@echo "  make test-int    Run integration tests only"
	@echo "  make test-arch   Run architecture tests only"
	@echo "  make coverage    Run tests with coverage report"
	@echo ""
	@echo "$(GREEN)Infrastructure:$(NC)"
	@echo "  make up          Start all Docker containers"
	@echo "  make down        Stop all Docker containers"
	@echo "  make infra       Start infrastructure only (SQL Server, Seq)"
	@echo "  make status      Show Docker container status"
	@echo "  make urls        Show service URLs"
	@echo ""
	@echo "$(GREEN)Code Quality:$(NC)"
	@echo "  make lint        Run code analysis"
	@echo "  make format      Format code"
	@echo ""
	@echo "$(GREEN)Release:$(NC)"
	@echo "  make release     Preview changelog and version bump (dry-run)"
	@echo ""

## dev: Start infrastructure and run API with hot reload
dev: infra
	@echo "$(GREEN)Starting API with hot reload...$(NC)"
	@echo "$(CYAN)API will be available at: http://localhost:8080$(NC)"
	@echo "$(CYAN)Swagger UI: http://localhost:8080/swagger$(NC)"
	@echo ""
	dotnet watch run --project $(PRESENTATION_PROJECT)

## watch: Run API with hot reload (assumes infrastructure is running)
watch:
	@echo "$(GREEN)Starting API with hot reload...$(NC)"
	dotnet watch run --project $(PRESENTATION_PROJECT)

## build: Build the solution
build:
	@echo "$(GREEN)Building solution...$(NC)"
	dotnet build $(SOLUTION)

## restore: Restore NuGet packages
restore:
	@echo "$(GREEN)Restoring packages...$(NC)"
	dotnet restore $(SOLUTION)

## test: Run all tests
test:
	@echo "$(GREEN)Running all tests...$(NC)"
	dotnet test $(SOLUTION)

## test-unit: Run unit tests only
test-unit:
	@echo "$(GREEN)Running unit tests...$(NC)"
	dotnet test tests/$(NAMESPACE).Domain.UnitTests/$(NAMESPACE).Domain.UnitTests.csproj
	dotnet test tests/$(NAMESPACE).Application.UnitTests/$(NAMESPACE).Application.UnitTests.csproj

## test-int: Run integration tests only
test-int: infra
	@echo "$(GREEN)Running integration tests...$(NC)"
	dotnet test tests/$(NAMESPACE).IntegrationTests/$(NAMESPACE).IntegrationTests.csproj

## test-arch: Run architecture tests only
test-arch:
	@echo "$(GREEN)Running architecture tests...$(NC)"
	dotnet test tests/$(NAMESPACE).ArchitectureTests/$(NAMESPACE).ArchitectureTests.csproj

## coverage: Run tests with coverage report
coverage:
	@echo "$(GREEN)Running tests with coverage...$(NC)"
	dotnet test $(SOLUTION) --collect:"XPlat Code Coverage" --results-directory ./coverage
	@echo "$(CYAN)Coverage report generated in ./coverage$(NC)"

## up: Start all Docker containers
up:
	@echo "$(GREEN)Starting all containers...$(NC)"
	docker compose -f $(COMPOSE_FILE) -f $(COMPOSE_OVERRIDE) up -d
	@echo ""
	@$(MAKE) urls

## down: Stop all Docker containers
down:
	@echo "$(YELLOW)Stopping containers...$(NC)"
	docker compose -f $(COMPOSE_FILE) -f $(COMPOSE_OVERRIDE) down

## infra: Start infrastructure containers only (SQL Server, Seq)
infra:
	@echo "$(GREEN)Starting infrastructure...$(NC)"
	docker compose -f $(COMPOSE_FILE) up -d sqlserver seq
	@echo "$(CYAN)Waiting for SQL Server to be ready...$(NC)"
	@sleep 5
	@echo ""
	@$(MAKE) urls

## clean: Clean build outputs
clean:
	@echo "$(YELLOW)Cleaning build outputs...$(NC)"
	dotnet clean $(SOLUTION)
	rm -rf */bin */obj
	rm -rf coverage
	@echo "$(GREEN)Clean complete$(NC)"

## lint: Run code analysis
lint:
	@echo "$(GREEN)Running code analysis...$(NC)"
	dotnet build $(SOLUTION) /p:TreatWarningsAsErrors=true

## format: Format code
format:
	@echo "$(GREEN)Formatting code...$(NC)"
	dotnet format $(SOLUTION)

## urls: Show service URLs
urls:
	@echo ""
	@echo "$(CYAN)Service URLs:$(NC)"
	@echo "  API:          http://localhost:8080"
	@echo "  Swagger:      http://localhost:8080/swagger"
	@echo "  Seq Logging:  http://localhost:5341"
	@echo ""

## status: Show Docker container status
status:
	@echo "$(CYAN)Container Status:$(NC)"
	@docker compose -f $(COMPOSE_FILE) ps

## release: Preview changelog and version bump (dry-run, no changes made)
release:
	@echo "$(GREEN)Previewing release changes...$(NC)"
	@echo "$(CYAN)This shows what changelog and version CI will generate$(NC)"
	@echo "$(CYAN)No changes will be made to your repository$(NC)"
	@echo ""
	@npx --yes release-please manifest-pr \
		--config-file=release-please-config.json \
		--manifest-file=.release-please-manifest.json \
		--dry-run || echo "$(YELLOW)Note: Dry-run preview may show errors if no commits since last release$(NC)"
