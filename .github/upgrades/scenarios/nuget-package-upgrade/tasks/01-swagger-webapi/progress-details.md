# Progress Details

## Changes

- Added `Swashbuckle.AspNetCore` version `11.0.1` to `Presentation/SmartQueue.WebApi/SmartQueue.WebApi.csproj`.
- Removed the conflicting `Microsoft.AspNetCore.OpenApi` package reference after restore reported NU1107: Swashbuckle 11.0.1 requires `Microsoft.OpenApi >=3.11.0`, while `Microsoft.AspNetCore.OpenApi` 10.0.12 requires `<3.0.0`.
- Replaced `AddOpenApi()` with `AddEndpointsApiExplorer()` and `AddSwaggerGen()` in `Program.cs`.
- Replaced `MapOpenApi()` with Development-only `UseSwagger()` and `UseSwaggerUI()` configured with `/swagger/v1/swagger.json`.
- Preserved the relative order of GlobalExceptionMiddleware, DbContext, FluentValidation, and MapControllers().
- Set both `http` and `https` launch profiles to `launchBrowser: true` and `launchUrl: "swagger"`.

## Validation

- Targeted `SmartQueue.WebApi` build: successful with no errors or warnings.
- Full `SmartQueue.slnx` build: successful with no errors or warnings.
- Configuration assertions: passed for package version, removed conflicting package, Swagger registrations/middleware, required pipeline marker, and both launch profiles.
- `dotnet list package`: confirmed `Swashbuckle.AspNetCore` resolved at `11.0.1`.
- No test projects were discovered in the solution.

## Issues Resolved

- Initial package installation restored with NU1107 due to the existing Microsoft.AspNetCore.OpenApi dependency constraint. The redundant OpenAPI package and its API usage were removed so Swashbuckle can provide the OpenAPI document and UI.
