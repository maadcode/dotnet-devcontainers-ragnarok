---
description: 'Crea tests de integración para un endpoint específico usando xUnit'
---

# Test Endpoint

Genera tests de integración completos para un endpoint de la Ragnarok API usando xUnit, WebApplicationFactory y FluentAssertions.

## Información Requerida

Solicitar al usuario:

1. **Endpoint**: Ruta completa (ej. `/api/characters/side/{side}`)
2. **HTTP Method**: GET, POST, PUT, DELETE
3. **Descripción**: Qué hace el endpoint
4. **Comportamientos a testear**: Casos específicos

Si no se especifican comportamientos, generar automáticamente:
- Happy path (200 OK)
- Not found (404)
- Bad request (400) si aplica
- Edge cases relevantes

## Estructura de Clase de Test

### Naming Convention
Archivo: `[Feature]IntegrationTests.cs` o `[Endpoint]Tests.cs`

Clase:
```csharp
public class CharacterEndpointsTests : IAsyncLifetime
```

### Setup con WebApplicationFactory

```csharp
using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

public class CharacterEndpointsTests : IAsyncLifetime
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    public CharacterEndpointsTests()
    {
        _factory = new WebApplicationFactory<Program>();
    }

    public Task InitializeAsync()
    {
        _client = _factory.CreateClient();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        await _factory.DisposeAsync();
    }

    // Tests go here
}
```

## Patrones de Tests

### GET - Lista (200 OK)

```csharp
[Fact]
public async Task GetAllCharacters_WhenCalled_ReturnsOkStatus()
{
    // Arrange
    var expectedStatusCode = HttpStatusCode.OK;

    // Act
    var response = await _client.GetAsync("/api/characters");

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}

[Fact]
public async Task GetAllCharacters_WhenCalled_ReturnsListOfCharacters()
{
    // Arrange
    var expectedMinCount = 1;

    // Act
    var response = await _client.GetAsync("/api/characters");
    var characters = await response.Content.ReadFromJsonAsync<List<Character>>();

    // Assert
    characters.Should().NotBeNull();
    characters.Should().HaveCountGreaterThanOrEqualTo(expectedMinCount);
}
```

### GET - Por ID (200 OK)

```csharp
[Fact]
public async Task GetCharacterById_WithValidId_ReturnsOkStatus()
{
    // Arrange
    var validId = 1;
    var expectedStatusCode = HttpStatusCode.OK;

    // Act
    var response = await _client.GetAsync($"/api/characters/{validId}");

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}

[Fact]
public async Task GetCharacterById_WithValidId_ReturnsCorrectCharacter()
{
    // Arrange
    var validId = 1;
    var expectedName = "Lu Bu";

    // Act
    var response = await _client.GetAsync($"/api/characters/{validId}");
    var character = await response.Content.ReadFromJsonAsync<Character>();

    // Assert
    character.Should().NotBeNull();
    character.Id.Should().Be(validId);
    character.Name.Should().Be(expectedName);
}
```

### GET - Not Found (404)

```csharp
[Fact]
public async Task GetCharacterById_WithInvalidId_ReturnsNotFound()
{
    // Arrange
    var invalidId = 999999;
    var expectedStatusCode = HttpStatusCode.NotFound;

    // Act
    var response = await _client.GetAsync($"/api/characters/{invalidId}");

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}
```

### GET - Con Parámetros (Filtros)

```csharp
[Theory]
[InlineData("Human")]
[InlineData("God")]
public async Task GetCharactersBySide_WithValidSide_ReturnsOkStatus(string side)
{
    // Arrange
    var expectedStatusCode = HttpStatusCode.OK;

    // Act
    var response = await _client.GetAsync($"/api/characters/side/{side}");

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}

[Theory]
[InlineData("Human")]
[InlineData("God")]
public async Task GetCharactersBySide_WithValidSide_ReturnsFilteredCharacters(string side)
{
    // Arrange
    var minExpectedCount = 1;

    // Act
    var response = await _client.GetAsync($"/api/characters/side/{side}");
    var characters = await response.Content.ReadFromJsonAsync<List<Character>>();

    // Assert
    characters.Should().NotBeNull();
    characters.Should().HaveCountGreaterThanOrEqualTo(minExpectedCount);
    characters.Should().OnlyContain(c => c.Side.Equals(side, StringComparison.OrdinalIgnoreCase));
}

[Fact]
public async Task GetCharactersBySide_WithInvalidSide_ReturnsNotFound()
{
    // Arrange
    var invalidSide = "Demon";
    var expectedStatusCode = HttpStatusCode.NotFound;

    // Act
    var response = await _client.GetAsync($"/api/characters/side/{invalidSide}");

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}
```

### POST - Create (201 Created)

```csharp
[Fact]
public async Task CreateCharacter_WithValidData_ReturnsCreatedStatus()
{
    // Arrange
    var newCharacter = new Character
    {
        Name = "Test Character",
        Side = "Human",
        Mythology = "Test",
        PowerLevel = 90,
        IsWinner = false
    };
    var expectedStatusCode = HttpStatusCode.Created;

    // Act
    var response = await _client.PostAsJsonAsync("/api/characters", newCharacter);

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}

[Fact]
public async Task CreateCharacter_WithValidData_ReturnsLocationHeader()
{
    // Arrange
    var newCharacter = new Character
    {
        Name = "Test Character",
        Side = "Human",
        Mythology = "Test",
        PowerLevel = 90,
        IsWinner = false
    };

    // Act
    var response = await _client.PostAsJsonAsync("/api/characters", newCharacter);

    // Assert
    response.Headers.Location.Should().NotBeNull();
    response.Headers.Location.ToString().Should().Contain("/api/characters/");
}

[Fact]
public async Task CreateCharacter_WithValidData_ReturnsCreatedCharacter()
{
    // Arrange
    var newCharacter = new Character
    {
        Name = "Test Character",
        Side = "Human",
        Mythology = "Test",
        PowerLevel = 90,
        IsWinner = false
    };

    // Act
    var response = await _client.PostAsJsonAsync("/api/characters", newCharacter);
    var createdCharacter = await response.Content.ReadFromJsonAsync<Character>();

    // Assert
    createdCharacter.Should().NotBeNull();
    createdCharacter.Name.Should().Be(newCharacter.Name);
    createdCharacter.Side.Should().Be(newCharacter.Side);
    createdCharacter.PowerLevel.Should().Be(newCharacter.PowerLevel);
}
```

### POST - Validaciones (400 Bad Request)

```csharp
[Fact]
public async Task CreateCharacter_WithInvalidSide_ReturnsBadRequest()
{
    // Arrange
    var invalidCharacter = new Character
    {
        Name = "Test",
        Side = "Demon",  // Invalid value
        Mythology = "Test",
        PowerLevel = 90,
        IsWinner = false
    };
    var expectedStatusCode = HttpStatusCode.BadRequest;

    // Act
    var response = await _client.PostAsJsonAsync("/api/characters", invalidCharacter);

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}

[Theory]
[InlineData(84)]   // Below minimum
[InlineData(101)]  // Above maximum
public async Task CreateCharacter_WithInvalidPowerLevel_ReturnsBadRequest(int powerLevel)
{
    // Arrange
    var invalidCharacter = new Character
    {
        Name = "Test",
        Side = "Human",
        Mythology = "Test",
        PowerLevel = powerLevel,
        IsWinner = false
    };
    var expectedStatusCode = HttpStatusCode.BadRequest;

    // Act
    var response = await _client.PostAsJsonAsync("/api/characters", invalidCharacter);

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}

[Fact]
public async Task CreateCharacter_WithMissingRequiredFields_ReturnsBadRequest()
{
    // Arrange
    var incompleteCharacter = new { Name = "Test" };  // Missing required fields
    var expectedStatusCode = HttpStatusCode.BadRequest;

    // Act
    var response = await _client.PostAsJsonAsync("/api/characters", incompleteCharacter);

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}
```

### PUT - Update (200 OK)

```csharp
[Fact]
public async Task UpdateCharacter_WithValidData_ReturnsOkStatus()
{
    // Arrange
    var existingId = 1;
    var updatedCharacter = new Character
    {
        Id = existingId,
        Name = "Updated Name",
        Side = "Human",
        Mythology = "Chinese",
        PowerLevel = 96,
        IsWinner = true
    };
    var expectedStatusCode = HttpStatusCode.OK;

    // Act
    var response = await _client.PutAsJsonAsync($"/api/characters/{existingId}", updatedCharacter);

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}

[Fact]
public async Task UpdateCharacter_WithInvalidId_ReturnsNotFound()
{
    // Arrange
    var invalidId = 999999;
    var updatedCharacter = new Character
    {
        Id = invalidId,
        Name = "Test",
        Side = "Human",
        Mythology = "Test",
        PowerLevel = 90,
        IsWinner = false
    };
    var expectedStatusCode = HttpStatusCode.NotFound;

    // Act
    var response = await _client.PutAsJsonAsync($"/api/characters/{invalidId}", updatedCharacter);

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}
```

### DELETE (204 No Content / 404)

```csharp
[Fact]
public async Task DeleteCharacter_WithValidId_ReturnsNoContent()
{
    // Arrange
    var characterToDelete = new Character
    {
        Name = "To Delete",
        Side = "Human",
        Mythology = "Test",
        PowerLevel = 90,
        IsWinner = false
    };
    
    var createResponse = await _client.PostAsJsonAsync("/api/characters", characterToDelete);
    var createdCharacter = await createResponse.Content.ReadFromJsonAsync<Character>();
    var expectedStatusCode = HttpStatusCode.NoContent;

    // Act
    var response = await _client.DeleteAsync($"/api/characters/{createdCharacter.Id}");

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}

[Fact]
public async Task DeleteCharacter_WithInvalidId_ReturnsNotFound()
{
    // Arrange
    var invalidId = 999999;
    var expectedStatusCode = HttpStatusCode.NotFound;

    // Act
    var response = await _client.DeleteAsync($"/api/characters/{invalidId}");

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
}

[Fact]
public async Task DeleteCharacter_WithValidId_RemovesCharacterFromDatabase()
{
    // Arrange
    var characterToDelete = new Character
    {
        Name = "To Delete",
        Side = "Human",
        Mythology = "Test",
        PowerLevel = 90,
        IsWinner = false
    };
    
    var createResponse = await _client.PostAsJsonAsync("/api/characters", characterToDelete);
    var createdCharacter = await createResponse.Content.ReadFromJsonAsync<Character>();

    // Act
    await _client.DeleteAsync($"/api/characters/{createdCharacter.Id}");
    var getResponse = await _client.GetAsync($"/api/characters/{createdCharacter.Id}");

    // Assert
    getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
}
```

## Tests de Búsqueda y Filtros

### Case Insensitive

```csharp
[Theory]
[InlineData("human", "Human")]
[InlineData("HUMAN", "Human")]
[InlineData("Human", "Human")]
public async Task GetCharactersBySide_CaseInsensitive_ReturnsResults(string inputSide, string expectedSide)
{
    // Arrange
    var expectedStatusCode = HttpStatusCode.OK;

    // Act
    var response = await _client.GetAsync($"/api/characters/side/{inputSide}");
    var characters = await response.Content.ReadFromJsonAsync<List<Character>>();

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);
    characters.Should().NotBeNull();
    characters.Should().OnlyContain(c => c.Side == expectedSide);
}
```

### Búsqueda Parcial

```csharp
[Theory]
[InlineData("thor", 1)]    // Should find "Thor"
[InlineData("bu", 2)]      // Should find "Lu Bu" and "Buddha"
[InlineData("xyz", 0)]     // Should find nothing
public async Task SearchCharacters_ByName_ReturnsMatchingCount(string searchTerm, int expectedCount)
{
    // Arrange
    var expectedStatusCode = expectedCount > 0 ? HttpStatusCode.OK : HttpStatusCode.NotFound;

    // Act
    var response = await _client.GetAsync($"/api/characters/search/{searchTerm}");

    // Assert
    response.StatusCode.Should().Be(expectedStatusCode);

    if (expectedCount > 0)
    {
        var characters = await response.Content.ReadFromJsonAsync<List<Character>>();
        characters.Should().HaveCount(expectedCount);
    }
}
```

## Plantilla Completa de Archivo

```csharp
using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;
using minimal_api.Models;

namespace minimal_api.Tests.Integration
{
    public class [Feature]IntegrationTests : IAsyncLifetime
    {
        private WebApplicationFactory<Program> _factory;
        private HttpClient _client;

        public [Feature]IntegrationTests()
        {
            _factory = new WebApplicationFactory<Program>();
        }

        public Task InitializeAsync()
        {
            _client = _factory.CreateClient();
            return Task.CompletedTask;
        }

        public async Task DisposeAsync()
        {
            _client?.Dispose();
            await _factory.DisposeAsync();
        }

        [Fact]
        public async Task [Endpoint]_[Scenario]_[ExpectedResult]()
        {
            // Arrange
            
            // Act
            
            // Assert
        }

        // More tests...
    }
}
```

## Checklist de Cobertura

Para cada endpoint, crear tests para:

- [ ] Happy path (200 OK o 201 Created)
- [ ] Response body contiene datos correctos
- [ ] Not found cuando recurso no existe (404)
- [ ] Bad request para datos inválidos (400)
- [ ] Validaciones de campos requeridos
- [ ] Validaciones de rangos (PowerLevel 85-100)
- [ ] Validaciones de valores permitidos (Side: Human/God)
- [ ] Case insensitive donde aplique
- [ ] Edge cases (listas vacías, valores límite)
- [ ] Headers correctos (Location para Created)

## Configuración del Proyecto de Tests

### Archivo .csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="8.0.*" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.*" />
    <PackageReference Include="xunit" Version="2.6.*" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.*" />
    <PackageReference Include="FluentAssertions" Version="6.12.*" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\minimal-api\minimal-api.csproj" />
  </ItemGroup>
</Project>
```

## Ejecutar Tests

```bash
# Todos los tests
dotnet test

# Tests específicos
dotnet test --filter "FullyQualifiedName~CharacterEndpoints"

# Con verbosidad
dotnet test --logger "console;verbosity=detailed"

# Generar reporte de cobertura
dotnet test /p:CollectCoverage=true
```

## Convenciones del Proyecto

- Seguir nomenclatura: `[Method]_[Behavior]_[ExpectedResult]`
- Usar 3A pattern (Arrange, Act, Assert)
- Sin comentarios innecesarios
- Una assertion principal por test
- Tipos explícitos, no `var`
- FluentAssertions para assertions legibles
