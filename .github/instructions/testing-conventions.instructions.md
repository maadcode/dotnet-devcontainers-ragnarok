---
applyTo: '**/*Tests.cs, **/*Test.cs, **/Tests/**/*.cs'
---

# Testing Conventions - Ragnarok API

## Naming Convention (MANDATORY)
All tests MUST follow the pattern:
```
[Method]_[Behavior]_[ExpectedResult]
```

### Examples
- `GetAllCharacters_WhenCalled_ReturnsListOfCharacters`
- `CreateCharacter_WithValidData_ReturnsCreatedResult`
- `UpdateCharacter_WithInvalidId_ReturnsNotFound`
- `DeleteCharacter_WhenCharacterExists_ReturnsNoContent`
- `GetCharactersBySide_WithValidSide_ReturnsFilteredList`

## 3A Pattern (MANDATORY)
Every test MUST be structured using the 3A pattern with clear separation:

```csharp
public async Task MethodName_Scenario_ExpectedResult()
{
    // Arrange
    var dependency = new Mock<IDependency>();
    var sut = new SystemUnderTest(dependency.Object);
    var expectedData = new Data { Value = "test" };
    
    // Act
    var result = await sut.MethodToTest(expectedData);
    
    // Assert
    result.Should().NotBeNull();
    result.Value.Should().Be("expected");
}
```

## Code Rules (MANDATORY)

### NO Comments
Code must be self-documenting. Test names and clear structure should explain intent.

❌ **Wrong**:
```csharp
// Testing the create character endpoint with valid data
public async Task Test1()
{
    // Setup the database
    var db = CreateDb();
    // ...
}
```

✅ **Correct**:
```csharp
public async Task CreateCharacter_WithValidData_ReturnsCreatedResult()
{
    // Arrange
    var db = CreateInMemoryDatabase();
    
    // Act
    var result = await endpoint.Create(validCharacter, db);
    
    // Assert
    result.Should().BeOfType<Created<Character>>();
}
```

### One Primary Assertion Per Test
Focus each test on verifying one specific behavior.

❌ **Wrong** (too many concerns):
```csharp
public async Task CreateCharacter_Test()
{
    // Act
    var result = await Create(character);
    
    // Assert
    result.Should().NotBeNull();
    result.StatusCode.Should().Be(201);
    result.Location.Should().Contain("/api/characters");
    result.Value.Name.Should().Be(character.Name);
    result.Value.PowerLevel.Should().BeGreaterThan(85);
    // ... 10 more assertions
}
```

✅ **Correct** (focused tests):
```csharp
public async Task CreateCharacter_WithValidData_ReturnsCreatedStatusCode()
{
    // Arrange
    var character = CreateValidCharacter();
    
    // Act
    var result = await Create(character);
    
    // Assert
    result.StatusCode.Should().Be(HttpStatusCode.Created);
}

public async Task CreateCharacter_WithValidData_ReturnsLocationHeader()
{
    // Arrange
    var character = CreateValidCharacter();
    
    // Act
    var result = await Create(character);
    
    // Assert
    result.Headers.Location.Should().NotBeNull();
    result.Headers.Location.ToString().Should().Contain("/api/characters/");
}
```

### Test Independence
Each test must be able to run in isolation without depending on other tests.

✅ **Use**:
- In-memory databases per test
- Test-specific data setup
- Proper cleanup (if needed)

❌ **Avoid**:
- Shared state between tests
- Test execution order dependencies
- Static data that persists

## Assertion Libraries

### Use FluentAssertions
For better readability and detailed error messages.

✅ **Preferred**:
```csharp
result.Should().NotBeNull();
result.Name.Should().Be("Thor");
result.PowerLevel.Should().BeInRange(85, 100);
characters.Should().HaveCount(10);
response.StatusCode.Should().Be(HttpStatusCode.OK);
```

❌ **Avoid**:
```csharp
Assert.NotNull(result);
Assert.Equal("Thor", result.Name);
Assert.True(result.PowerLevel >= 85 && result.PowerLevel <= 100);
```

## Test Organization

### Test Class Naming
- Unit Tests: `[ClassName]Tests.cs`
- Integration Tests: `[FeatureName]IntegrationTests.cs`
- E2E Tests: `[FlowName]E2ETests.cs`

### Test Categories
Use `[Trait]` or collections to organize:
```csharp
[Trait("Category", "Unit")]
public class CharacterEndpointsTests { }

[Trait("Category", "Integration")]
public class CharacterApiIntegrationTests { }
```

## Testing Frameworks

### xUnit (Unit & Integration)
- Use `[Fact]` for tests without parameters
- Use `[Theory]` with `[InlineData]` for parameterized tests
- Use `IAsyncLifetime` for async setup/teardown

### Playwright (E2E)
- Use descriptive test names following same pattern
- One browser action per test when possible
- Use data-testid for stable selectors

## Example: Complete Test Class

```csharp
public class CharacterEndpointsTests : IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> _factory;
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
        await _factory.DisposeAsync();
        _client.Dispose();
    }
    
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
    
    [Theory]
    [InlineData("Human")]
    [InlineData("God")]
    public async Task GetCharactersBySide_WithValidSide_ReturnsOkStatus(string side)
    {
        // Arrange
        var route = $"/api/characters/side/{side}";
        
        // Act
        var response = await _client.GetAsync(route);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
    
    [Fact]
    public async Task CreateCharacter_WithValidData_ReturnsCreatedResult()
    {
        // Arrange
        var newCharacter = new Character
        {
            Name = "Buddha",
            Side = "Human",
            Mythology = "Buddhist",
            PowerLevel = 96
        };
        
        // Act
        var response = await _client.PostAsJsonAsync("/api/characters", newCharacter);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
```

## Coverage Goals
- Unit Tests: Aim for >80% code coverage
- Integration Tests: Cover all happy paths and main error scenarios
- E2E Tests: Cover critical user journeys

## What NOT to Do
- ❌ Add comments explaining test logic
- ❌ Use generic test names like `Test1`, `TestMethod`
- ❌ Ignore the 3A pattern
- ❌ Create tests with multiple concerns
- ❌ Use `var` excessively; be explicit with types
- ❌ Mock everything in integration tests
- ❌ Skip assertions or have tests that just execute code
