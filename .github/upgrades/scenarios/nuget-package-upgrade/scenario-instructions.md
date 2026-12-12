# NuGet Package Upgrade

## Strategy
Install the latest stable Swashbuckle.AspNetCore version compatible with net10.0 and configure Swagger without changing the existing application pipeline order.

## Preferences
- **Flow Mode**: Automatic
- **Commit Strategy**: After Each Task
- **Scope**: `Presentation/SmartQueue.WebApi/SmartQueue.WebApi.csproj`
- **Package**: `Swashbuckle.AspNetCore`
- **Version Policy**: Latest stable version compatible with `net10.0`
- **Package Management**: Per-project package reference; no Directory.Packages.props was found during planning.
- **Configuration**: Register `AddEndpointsApiExplorer()` and `AddSwaggerGen()`; enable `UseSwagger()` and `UseSwaggerUI()` with `/swagger/v1/swagger.json` inside the Development check; preserve the existing middleware/service/controller ordering; set launch browser settings.

## Decisions
- The quick assessment found no existing Swashbuckle.AspNetCore reference, so installation will resolve the latest stable compatible version rather than upgrade an existing version.
- Swashbuckle.AspNetCore 11.0.1 conflicts with Microsoft.AspNetCore.OpenApi 10.0.12 through incompatible Microsoft.OpenApi major versions; remove the redundant Microsoft.AspNetCore.OpenApi/AddOpenApi/MapOpenApi path and use Swashbuckle as the sole OpenAPI provider.

## Source Control
- No Git repository detected; no branch or commit setup required.
