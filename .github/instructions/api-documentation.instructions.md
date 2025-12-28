---
applyTo: '**/*.http, **/Endpoints/*.cs, **/swagger*.json'
---

# API Documentation Standards - Ragnarok API

## Endpoint Registration

Every endpoint MUST include `.WithName()` and `.WithTags()`:

```csharp
app.MapGet("/api/characters", async (RagnarokDbContext db) =>
{
    return await db.Characters.ToListAsync();
})
.WithName("GetAllCharacters")      // ✅ Always include
.WithTags("CRUD");                  // ✅ Always include
```

### Naming Convention for Endpoints

Use descriptive, action-based names in PascalCase:
- `GetAllCharacters`
- `GetCharacterById`
- `CreateCharacter`
- `UpdateCharacter`
- `DeleteCharacter`
- `GetCharactersBySide`
- `GetCharactersByMythology`
- `SearchCharactersByName`

❌ **Avoid**:
- Generic names: `Get`, `Post`, `Endpoint1`
- Unclear purpose: `CharacterData`, `FetchInfo`

## Tagging Strategy

Organize endpoints using consistent tags for Swagger UI:

### CRUD Operations
```csharp
.WithTags("CRUD")
```
Apply to: GET all, GET by ID, POST, PUT, DELETE

### Query/Filter Operations
```csharp
.WithTags("Consultas")
```
Apply to: Search, filter by side/mythology/round, get winners

### Statistics/Analytics
```csharp
.WithTags("Estadísticas")
```
Apply to: Aggregated data, counts, averages, reports

### Example Complete Tag Usage
```csharp
// CRUD endpoint
app.MapPost("/api/characters", handler)
    .WithName("CreateCharacter")
    .WithTags("CRUD");

// Query endpoint
app.MapGet("/api/characters/side/{side}", handler)
    .WithName("GetCharactersBySide")
    .WithTags("Consultas");

// Statistics endpoint
app.MapGet("/api/statistics", handler)
    .WithName("GetStatistics")
    .WithTags("Estadísticas");
```

## Route Templates

### Best Practices

✅ **Use descriptive, hierarchical routes**:
```
/api/characters
/api/characters/{id}
/api/characters/side/{side}
/api/characters/mythology/{mythology}
/api/characters/round/{round}
/api/characters/winners
/api/characters/power/{minPower}
/api/characters/search/{name}
/api/statistics
/api/mythologies
```

❌ **Avoid generic or unclear routes**:
```
/api/characters/filter         # What kind of filter?
/api/characters/get            # Redundant with GET verb
/api/characters/data           # Too vague
/api/query                     # Not RESTful
```

### Route Conventions

1. **Use lowercase with hyphens for multi-word paths**:
   - ✅ `/api/character-battles`
   - ❌ `/api/CharacterBattles` or `/api/character_battles`

2. **Use plural for collections**:
   - ✅ `/api/characters`
   - ❌ `/api/character`

3. **Use parameters in braces**:
   - ✅ `/api/characters/{id}`
   - ✅ `/api/characters/side/{side}`
   - ❌ `/api/characters/:id` (Express.js style)

4. **Be specific about filters**:
   - ✅ `/api/characters/mythology/{mythology}`
   - ❌ `/api/characters/filter?type=mythology`

5. **Avoid verbs in URLs** (verbs are in HTTP methods):
   - ✅ `POST /api/characters`
   - ❌ `POST /api/characters/create`
   - ✅ `GET /api/characters/winners`
   - ❌ `GET /api/characters/get-winners`

## HTTP File Documentation

Maintain organized `.http` files for manual testing:

### File Structure
```http
@minimal_api_HostAddress = http://localhost:5148

### ==================== SECTION NAME ====================

### GET - Description of what this request does
GET {{minimal_api_HostAddress}}/api/characters
Accept: application/json

###
```

### Section Organization
1. **CRUD ENDPOINTS**: Basic operations
2. **CONSULTAS ESPECIALIZADAS**: Filters and searches
3. **ESTADÍSTICAS Y UTILIDADES**: Aggregations and stats

### Request Documentation
Each request should include:
- HTTP method and descriptive comment
- Full URL with parameters
- Headers (Accept, Content-Type)
- Request body (for POST/PUT) with realistic data
- Separator `###` between requests

### Example Complete HTTP File
```http
@minimal_api_HostAddress = http://localhost:5148

### ==================== CRUD ENDPOINTS ====================

### GET - Obtener todos los personajes
GET {{minimal_api_HostAddress}}/api/characters
Accept: application/json

###

### POST - Crear un nuevo personaje
POST {{minimal_api_HostAddress}}/api/characters
Content-Type: application/json

{
  "name": "Buddha",
  "side": "Human",
  "mythology": "Buddhist",
  "title": "The Enlightened One",
  "round": 6,
  "description": "El iluminado que traicionó a los dioses",
  "powerLevel": 96,
  "isWinner": true,
  "weaponOrAbility": "Future Vision"
}

###

### ==================== CONSULTAS ESPECIALIZADAS ====================

### GET - Obtener personajes por bando: Humanos
GET {{minimal_api_HostAddress}}/api/characters/side/human
Accept: application/json

###
```

## OpenAPI/Swagger Configuration

### Adding Descriptions
Use XML comments or fluent configuration:

```csharp
app.MapGet("/api/characters/{id}", async (int id, RagnarokDbContext db) =>
{
    var character = await db.Characters.FindAsync(id);
    return character is not null ? Results.Ok(character) : Results.NotFound();
})
.WithName("GetCharacterById")
.WithTags("CRUD")
.WithOpenApi(operation =>
{
    operation.Summary = "Obtiene un personaje por su ID";
    operation.Description = "Retorna los datos completos de un personaje específico";
    return operation;
});
```

### Response Type Documentation
Specify expected response types:

```csharp
app.MapGet("/api/characters", handler)
    .Produces<List<Character>>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound)
    .WithName("GetAllCharacters")
    .WithTags("CRUD");
```

## Response Conventions

### Success Responses
Use appropriate `Results.*` methods:

```csharp
// 200 OK - Resource retrieved
return Results.Ok(character);

// 201 Created - Resource created
return Results.Created($"/api/characters/{character.Id}", character);

// 204 No Content - Resource deleted/updated without body
return Results.NoContent();
```

### Error Responses
Return consistent error responses:

```csharp
// 404 Not Found - Resource doesn't exist
return Results.NotFound();

// 400 Bad Request - Validation error
return Results.BadRequest(new { error = "Invalid data" });

// 422 Unprocessable Entity - Business rule violation
return Results.UnprocessableEntity(new { error = "Side must be Human or God" });
```

### Response Format
Maintain consistent JSON formatting:

```json
{
  "id": 1,
  "name": "Thor",
  "side": "God",
  "mythology": "Norse",
  "title": "God of Thunder",
  "round": 1,
  "description": "El dios del trueno más poderoso de Asgard",
  "powerLevel": 99,
  "isWinner": true,
  "weaponOrAbility": "Mjölnir"
}
```

## Query Parameters

When using query parameters (future enhancement):

### Naming Convention
Use camelCase for consistency:
```
/api/characters?pageSize=10&pageNumber=1
/api/characters?sortBy=powerLevel&sortOrder=desc
/api/characters?side=Human&minPowerLevel=90
```

### Documentation
Document expected parameters:
```csharp
app.MapGet("/api/characters", (
    int? pageSize,
    int? pageNumber,
    string? sortBy) => 
{
    // Implementation
})
.WithName("GetAllCharacters")
.WithOpenApi(operation =>
{
    operation.Summary = "Lista todos los personajes con paginación";
    operation.Parameters[0].Description = "Cantidad de elementos por página (default: 25)";
    operation.Parameters[1].Description = "Número de página (default: 1)";
    return operation;
});
```

## Versioning (Future)

When API versioning is needed:

### URL Versioning
```
/api/v1/characters
/api/v2/characters
```

### Header Versioning
```http
GET /api/characters
Accept: application/json;version=2
```

## Common Mistakes to Avoid

❌ **Missing WithName()**:
```csharp
app.MapGet("/api/characters", handler)
    .WithTags("CRUD");  // Missing .WithName()!
```

❌ **Missing WithTags()**:
```csharp
app.MapGet("/api/characters", handler)
    .WithName("GetAllCharacters");  // Missing .WithTags()!
```

❌ **Inconsistent route patterns**:
```csharp
// Don't mix different styles
app.MapGet("/api/characters/getByMythology/{mythology}", handler);  // ❌
app.MapGet("/api/characters/mythology/{mythology}", handler);        // ✅
```

❌ **Verbs in route names**:
```csharp
app.MapGet("/api/characters/get-all", handler);  // ❌
app.MapGet("/api/characters", handler);          // ✅
```

❌ **Unclear or generic names**:
```csharp
.WithName("GetData")        // ❌ Too generic
.WithName("CharactersGet")  // ❌ Verb at wrong position
.WithName("GetCharacters")  // ✅ Clear and descriptive
```

## Complete Endpoint Example

```csharp
// In CharacterEndpoints.cs
app.MapGet("/api/characters/{id}", async (int id, RagnarokDbContext db) =>
{
    Character? character = await db.Characters.FindAsync(id);
    return character is not null ? Results.Ok(character) : Results.NotFound();
})
.WithName("GetCharacterById")
.WithTags("CRUD")
.Produces<Character>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithOpenApi(operation =>
{
    operation.Summary = "Obtiene un personaje específico por ID";
    operation.Description = "Retorna todos los detalles de un personaje del Ragnarok";
    return operation;
});
```

Corresponding HTTP file entry:
```http
### GET - Obtener personaje por ID (ejemplo: ID 1 - Thor)
GET {{minimal_api_HostAddress}}/api/characters/1
Accept: application/json

###
```
