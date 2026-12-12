# NuGet Package Upgrade Plan

## Overview

**Target**: Install `Swashbuckle.AspNetCore` in the SmartQueue Web API and configure its Swagger services, middleware, and launch profile for `net10.0`.
**Scope**: One web API project with a small configuration change; no existing package reference was found by the quick assessment, so the latest stable compatible version will be resolved during installation.

## Tasks

### 01-swagger-webapi: Install Swashbuckle and configure Swagger UI

Add the latest stable `Swashbuckle.AspNetCore` package compatible with `net10.0` to `Presentation/SmartQueue.WebApi/SmartQueue.WebApi.csproj`. Configure `AddEndpointsApiExplorer()` and `AddSwaggerGen()` in `Program.cs`, then enable `UseSwagger()` and `UseSwaggerUI()` with `/swagger/v1/swagger.json` only in the Development environment while preserving the existing middleware, service-registration, and controller-mapping order. Update both launch profiles so the browser opens the `swagger` path.

The assessment found no existing package reference or API diff to migrate; build validation will verify package restore and the new Swagger APIs.

**Done when**: The package is referenced at a stable `net10.0`-compatible version, the Web API builds without warnings or errors, Swagger middleware is Development-only with the requested endpoint, and both launch profiles set `launchBrowser` to `true` and `launchUrl` to `swagger`.
