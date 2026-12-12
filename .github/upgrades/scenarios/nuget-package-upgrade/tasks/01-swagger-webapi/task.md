# 01-swagger-webapi: Install Swashbuckle and configure Swagger UI

## Objective

Add the latest stable `Swashbuckle.AspNetCore` package compatible with `net10.0` to `Presentation/SmartQueue.WebApi/SmartQueue.WebApi.csproj`, configure Swagger services and Development-only middleware in `Program.cs`, and update both launch profiles.

## Research Findings

- **Affected project**: `Presentation/SmartQueue.WebApi/SmartQueue.WebApi.csproj`, SDK-style and targeting `net10.0`.
- **Package management**: Standard per-project `PackageReference`; `get_project_dependencies` found no `Directory.Packages.props`/CPM and no existing Swashbuckle reference.
- **Existing packages**: `FluentValidation.AspNetCore` 10.4.0, `Microsoft.AspNetCore.OpenApi` 10.0.12, and `Microsoft.EntityFrameworkCore.Design` 10.0.16.
- **Program pipeline**: `GlobalExceptionMiddleware` is registered first in the app pipeline; `DbContext` and FluentValidation are registered before the OpenAPI service; `MapControllers()` is last. Preserve these relative ordering requirements while adding Swagger.
- **Launch profiles**: `http` and `https` both currently have `launchBrowser: false`; neither has `launchUrl`.
- **Assessment**: Quick assessment found no existing package reference and no API diff.
- **Restore result**: Latest stable `Swashbuckle.AspNetCore` resolved to 11.0.1. Restore reported NU1107 because its `Microsoft.OpenApi >=3.11.0` dependency conflicts with `Microsoft.AspNetCore.OpenApi 10.0.12` requiring `Microsoft.OpenApi <3.0.0`.
- **Resolution**: Remove `Microsoft.AspNetCore.OpenApi` and its `AddOpenApi()`/`MapOpenApi()` usage. Swashbuckle will be the sole OpenAPI provider; this does not change the required order of GlobalExceptionMiddleware, DbContext, FluentValidation, or MapControllers().

## Implementation

1. Keep the added `Swashbuckle.AspNetCore` 11.0.1 package and remove the conflicting `Microsoft.AspNetCore.OpenApi` reference.
2. Add `AddEndpointsApiExplorer()` and `AddSwaggerGen()` to service registration.
3. Add `UseSwagger()` and `UseSwaggerUI()` inside the existing Development check, with Swagger UI pointing to `/swagger/v1/swagger.json`.
4. Set `launchBrowser` to `true` and `launchUrl` to `swagger` in both launch profiles.
5. Build the project and the full solution, and run any discovered tests.

**Done when**: The package is referenced at a stable `net10.0`-compatible version, the Web API builds without warnings or errors, Swagger middleware is Development-only with the requested endpoint, and both launch profiles set `launchBrowser` to `true` and `launchUrl` to `swagger`.
