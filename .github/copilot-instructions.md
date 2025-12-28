# DevContainersRagnarok - AI Coding Instructions

## Project Overview

ASP.NET Core 8.0 Minimal API for managing Ragnarok tournament characters (humans vs gods from various mythologies). Uses Entity Framework Core with SQL Server, organized around two endpoint modules and explicit type conventions.

**Project Goal**: Explore the full potential of modern VS Code development with DevContainers, MCP, Copilot instructions, custom agents, HTTP files, and Podman - all in a single cohesive project.

## Architecture & Key Patterns

### Modular Endpoint Registration
Endpoints are split by purpose into static classes with extension methods:
- **`CharacterEndpoints.cs`** → CRUD operations (tag: "CRUD")
- **`QueryEndpoints.cs`** → Filters and searches (tag: "Consultas")

Register in `Program.cs`:
```csharp
app.MapCharacterEndpoints();
app.MapQueryEndpoints();
```

**Every endpoint MUST include** `.WithName("DescriptiveName")` and `.WithTags("CRUD|Consultas")` — see [api-documentation.instructions.md](.github/instructions/api-documentation.instructions.md).

### Primary Constructor DbContext (C# 12)
```csharp
public class RagnarokDbContext(DbContextOptions<RagnarokDbContext> options) : DbContext(options)
```
Do NOT use traditional constructor syntax.

### Fluent API Only (NO Data Annotations)
All model configuration in `OnModelCreating` using Fluent API. See [entity-configuration.instructions.md](.github/instructions/entity-configuration.instructions.md).

## Critical Domain Rules

### Character Entity Constraints
- **Side**: MUST be exactly `"Human"` or `"God"` (case-sensitive, as in seed data)
- **PowerLevel**: Range 85-100 (humans typically 85-98, gods 95-100)
- **Mythology**: Chinese, Biblical, Japanese, British, Serbian, Greek, Norse, Hindu, Buddhist, etc.
- **Name**: Required, max 100 chars
- **Description**: Spanish language (project convention)

### String Comparison Pattern
Always use `StringComparison.CurrentCultureIgnoreCase` for user-facing filters:
```csharp
.Where(c => c.Side.Equals(side, StringComparison.CurrentCultureIgnoreCase))
```

### Explicit Types (No `var` in endpoints)
```csharp
// ✅ Correct
List<Character> characters = await db.Characters.ToListAsync();
Character? character = await db.Characters.FindAsync(id);

// ❌ Wrong
var characters = await db.Characters.ToListAsync();
```

### Results Pattern
Use `Results.*` static methods consistently:
- `Results.Ok(data)` for 200
- `Results.Created($"/api/characters/{id}", data)` for 201
- `Results.NotFound()` for 404
- `Results.NoContent()` for 204

Check for empty results: `characters.Count != 0 ? Results.Ok(characters) : Results.NotFound()`

## Developer Workflows

### Database Migrations
```bash
cd src/DevContainersRagnarok.API
dotnet ef migrations add MigrationName
dotnet ef database update
```

**Migration naming**: Use PascalCase descriptive names (e.g., `AddWeaponProperty`, NOT `Migration1`).

**Seed data IDs**: Continue sequence from 16+ (see `RagnarokDbContext.OnModelCreating`). New characters must follow Side/PowerLevel constraints.

### Testing
See [testing-conventions.instructions.md](.github/instructions/testing-conventions.instructions.md):
- Test naming: `[Method]_[Behavior]_[ExpectedResult]`
- Structure: 3A pattern (Arrange, Act, Assert) with NO code comments
- Frameworks: xUnit + FluentAssertions + WebApplicationFactory

### HTTP Testing
Use `DevContainersRagnarok.API.http` file. Variable: `@DevContainersRagnarok_API_HostAddress = http://localhost:5148`

## Specialized Agents & Prompts

### When to Delegate
- **Testing** → Use `@Testing` agent or `#file:test-endpoint.prompt.md`
- **User Stories** → Use `@Analista` agent or `#file:create-user-story.prompt.md` (Gherkin criteria)
- **Documentation** → Use `@Documentador` agent or `#file:document-feature.prompt.md` (Confluence + Mermaid)
- **New Endpoints** → `#file:create-endpoint.prompt.md` generates full boilerplate
- **Seed Data** → `#file:add-seed-character.prompt.md` validates constraints

See [.github/agents/](.github/agents/) for agent definitions and [.github/prompts/](.github/prompts/) for reusable templates.

## Context-Aware Instructions

When working on files matching these patterns, additional rules apply automatically:
- `**/*Tests.cs` → [testing-conventions.instructions.md](.github/instructions/testing-conventions.instructions.md)
- `**/Endpoints/*.cs` → [api-documentation.instructions.md](.github/instructions/api-documentation.instructions.md)
- `**/Data/*DbContext.cs, **/Models/*.cs` → [entity-configuration.instructions.md](.github/instructions/entity-configuration.instructions.md)
- `**/*.feature, **/*AcceptanceCriteria.md` → [gherkin-format.instructions.md](.github/instructions/gherkin-format.instructions.md)

## What Makes This Codebase Different

1. **Two-file endpoint pattern** (not one file per entity) — maintains simplicity while grouping by intent
2. **Case-sensitive Side field** — matches seed data exactly; user input is case-insensitive
3. **Spanish descriptions** — project convention for narrative content
4. **Explicit types everywhere** — enhances readability over terse `var`
5. **Primary constructors** — leverages C# 12 syntax throughout
6. **Ragnarok domain** — PowerLevel ranges and mythology types are project-specific, not generic fantasy

## Quick Reference

- **Run API**: `dotnet run --project src/DevContainersRagnarok.API`
- **Swagger UI**: `https://localhost:5148/swagger`
- **Connection String**: `appsettings.Development.json` (gitignored, use Integrated Security)
- **Seed Data**: 16+ characters already in `OnModelCreating` (Lu Bu, Adam, Thor, Zeus, etc.)
- **Target Framework**: .NET 8.0 (not .NET 10.0 despite folder presence)
