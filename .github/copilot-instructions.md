# Copilot Instructions - Ragnarok API

## Project Architecture

**ASP.NET Core 8.0 Minimal API** with **Entity Framework Core** and **SQL Server**. This is a CRUD API for managing Ragnarok (mythology battle) characters with advanced query capabilities.

### Key Components
- [Program.cs](../src/DevContainersRagnarok.API/Program.cs): Entry point, DI configuration, endpoint mapping
- [Endpoints/](../src/DevContainersRagnarok.API/Endpoints/): Extension methods for `WebApplication` that register route handlers
  - `CharacterEndpoints.cs`: Basic CRUD (GET, POST, PUT, DELETE)
  - `QueryEndpoints.cs`: Advanced queries (filter by side/mythology/round, search, winners)
- [Data/RagnarokDbContext.cs](../src/DevContainersRagnarok.API/Data/RagnarokDbContext.cs): EF Core DbContext with seed data for 26 characters (humans vs gods)
- [Models/](../src/DevContainersRagnarok.API/Models/): Plain entity classes

### Endpoint Organization Pattern
Endpoints are organized as **static extension methods** on `WebApplication`:
```csharp
public static class CharacterEndpoints
{
    public static void MapCharacterEndpoints(this WebApplication app)
    {
        app.MapGet("/api/characters", async (RagnarokDbContext db) => { ... })
            .WithName("GetAllCharacters")
            .WithTags("CRUD");
    }
}
```
Then called in `Program.cs`: `app.MapCharacterEndpoints();`

## Critical Developer Workflows

### Running the API
```bash
cd src/DevContainersRagnarok.API
dotnet run  # HTTP: 5148, HTTPS: 7116, Swagger: https://localhost:7116/swagger
```

### Database Migrations
```bash
# Apply migrations (includes seed data for 26 characters)
dotnet ef database update

# Create new migration
dotnet ef migrations add MigrationName
```

### Testing Endpoints
Use `.http` files with REST Client extension (auto-installed in DevContainer):
- Open [DevContainersRagnarok.API.http](../src/DevContainersRagnarok.API/DevContainersRagnarok.API.http)
- Click "Send Request" above any `###` separator
- Variable `@DevContainersRagnarok_API_HostAddress` is defined at top

### DevContainer Setup
Project uses DevContainer with pre-configured extensions and settings:
- Auto-installs: C# DevKit, Copilot, REST Client, EditorConfig
- Auto-restores NuGet packages on start (`postStartCommand`)
- Ports 5148 (HTTP) and 7116 (HTTPS) forwarded automatically

## Project-Specific Conventions

### Entity Configuration: Fluent API ONLY
**Never use Data Annotations** (`[Required]`, `[MaxLength]`, etc.). All entity configuration goes in `OnModelCreating`:
```csharp
modelBuilder.Entity<Character>(entity =>
{
    entity.HasKey(e => e.Id);
    entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
    entity.Property(e => e.Mythology).IsRequired().HasMaxLength(50);
});
```
Use `required` keyword for non-nullable properties in model classes:
```csharp
public required string Name { get; set; }  // Compile-time check
public string? Title { get; set; }          // Nullable optional field
```

### Endpoint Naming & Tagging
Every endpoint **must** include:
- `.WithName("DescriptiveActionName")` - PascalCase, action-based (e.g., `GetCharactersBySide`)
- `.WithTags("Category")` - Use `"CRUD"` for basic operations, `"Consultas"` for queries/filters

❌ Avoid generic names like `"Get"`, `"Endpoint1"`, `"CharacterData"`

### Query Pattern for Case-Insensitive Filters
Use `StringComparison.CurrentCultureIgnoreCase` for string filters:
```csharp
.Where(c => c.Side.Equals(side, StringComparison.CurrentCultureIgnoreCase))
```

### Result Types
- Success with data: `Results.Ok(data)`
- Not found: `Results.NotFound()`
- Created: `Results.Created($"/api/characters/{id}", entity)`
- Delete success: `Results.NoContent()`

### Primary Constructor Pattern (C# 12)
DbContext uses primary constructor:
```csharp
public class RagnarokDbContext(DbContextOptions<RagnarokDbContext> options) : DbContext(options)
```

## Testing Standards

Tests follow strict conventions (see `.github/instructions/testing-standards.instructions.md`):
- Naming: `[Method]_[Behavior]_[ExpectedResult]` (e.g., `CreateCharacter_WithValidData_ReturnsCreatedResult`)
- Structure: 3A pattern (Arrange, Act, Assert) with blank line separators
- Assertions: Use FluentAssertions (`.Should()`) exclusively
- One primary assertion per test
- Must reference corresponding Gherkin scenario (see `gherkin-format.instructions.md`)

## Code Quality & Formatting

EditorConfig enforces:
- **Indent**: 4 spaces
- **Using directives**: Outside namespace (enforced as warning)
- **Braces**: New line before open brace (`csharp_new_line_before_open_brace = all`)
- **Null checks**: Prefer pattern matching (`character is not null`)

Run formatters: `dotnet format` or save file (format-on-save enabled in DevContainer)

## Integration Points

### Database Connection
Connection string in [appsettings.Development.json](../src/DevContainersRagnarok.API/appsettings.Development.json):
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RagnarokDB;Integrated Security=true;TrustServerCertificate=true;"
}
```

### Swagger/OpenAPI
Auto-configured in development mode. Access at `/swagger` endpoint after running the API.

## File-Specific Instruction System

Context-aware instructions apply automatically based on file patterns:
- `**/Endpoints/*.cs` → [api-documentation.instructions.md](./instructions/api-documentation.instructions.md)
- `**/Data/*DbContext.cs`, `**/Models/*.cs` → [entity-configuration.instructions.md](./instructions/entity-configuration.instructions.md)
- `**/*Tests.cs` → [testing-standards.instructions.md](./instructions/testing-standards.instructions.md)
- `**/*.feature` → [gherkin-format.instructions.md](./instructions/gherkin-format.instructions.md)

Always read the relevant instruction file before modifying code in these areas.
