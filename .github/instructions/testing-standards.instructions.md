---
applyTo: '**/*Tests.cs, **/*Test.cs, **/Tests/**/*.cs'
---

# Estándares de Testing - Ragnarok API

## 1. Nomenclatura Obligatoria
Todo test debe seguir estrictamente el patrón: `[Metodo]_[Comportamiento]_[ResultadoEsperado]`.
- Ejemplo correcto: `GetAllCharacters_WhenCalled_ReturnsListOfCharacters`.
- Ejemplo incorrecto: `Test1`, `CharacterTest_WhenValid`.

## 2. Patrón 3A (Arrange, Act, Assert)
Estructura mandatoria con separación visual clara:
```csharp
[Fact]
public async Task CreateCharacter_WithValidData_ReturnsCreatedResult()
{
    // Arrange
    var character = CreateValidCharacter();
    
    // Act
    var result = await endpoint.Create(character, db);
    
    // Assert
    result.Should().BeOfType<Created<Character>>();
}
```

## 3. Reglas de Código
- Prohibido el uso de comentarios explicativos; el código debe ser auto-documentado por su estructura y nombres.
- Una aserción principal por cada test para asegurar el enfoque en un único comportamiento.
- Uso exclusivo de FluentAssertions (.Should()).
- Independencia total: cada test debe ser aislado, utilizando bases de datos en memoria o contenedores efímeros.

## 4. Vinculación Funcional
- Cada clase de test de integración debe incluir una referencia al escenario Gherkin que valida del archivo gherkin-format.instructions.md.