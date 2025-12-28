---
applyTo: '**/*.feature, **/AcceptanceCriteria.md, **/UserStories.md'
---

# Gherkin Format - Criteria de Aceptación

## Estructura Base

Todos los criterios de aceptación DEBEN escribirse en formato Gherkin usando la estructura Given-When-Then.

```gherkin
Feature: [Nombre de la funcionalidad]
  Como [tipo de usuario/rol]
  Quiero [realizar alguna acción]
  Para [obtener algún beneficio]

  Background:
    Given [precondición común a todos los escenarios]
    And [otra precondición común]

  Scenario: [Descripción del escenario de éxito]
    Given [estado inicial del sistema]
    When [acción que ejecuta el usuario]
    Then [resultado esperado]
    And [verificación adicional]

  Scenario: [Descripción de escenario alternativo]
    Given [estado inicial diferente]
    When [acción del usuario]
    Then [resultado esperado diferente]

  Scenario Outline: [Plantilla para múltiples casos]
    Given [estado con <parámetro>]
    When [acción con <parámetro>]
    Then [resultado con <parámetro>]

    Examples:
      | parámetro1 | parámetro2 | resultado   |
      | valor1     | valor2     | resultado1  |
      | valor3     | valor4     | resultado2  |
```

## Palabras Clave

### Feature
Describe la funcionalidad completa en alto nivel.

```gherkin
Feature: Gestión de personajes del Ragnarok
  Como desarrollador de la API
  Quiero gestionar los personajes
  Para mantener el roster del torneo
```

### Background
Precondiciones comunes que aplican a TODOS los escenarios del Feature.

```gherkin
Background:
  Given la base de datos está inicializada
  And el usuario está autenticado
  And existen personajes en la base de datos
```

### Scenario
Caso de uso específico que describe un flujo concreto.

```gherkin
Scenario: Obtener personaje por ID válido
  Given existe un personaje con ID 1
  When envío GET a /api/characters/1
  Then recibo status code 200 OK
  And el response body contiene el personaje con ID 1
```

### Scenario Outline
Plantilla para ejecutar el mismo escenario con diferentes datos.

```gherkin
Scenario Outline: Validar rangos de PowerLevel
  Given tengo datos de personaje con PowerLevel <power>
  When envío POST a /api/characters con los datos
  Then recibo status code <status>
  And <resultado>

  Examples:
    | power | status | resultado                      |
    | 84    | 400    | mensaje indica valor inválido  |
    | 85    | 201    | personaje creado exitosamente  |
    | 100   | 201    | personaje creado exitosamente  |
    | 101   | 400    | mensaje indica valor inválido  |
```

### Given (Dado que)
Define el **estado inicial** del sistema antes de la acción.

✅ **Correcto**:
```gherkin
Given existe un personaje con nombre "Thor"
Given la base de datos está vacía
Given el usuario tiene rol de administrador
```

❌ **Incorrecto** (no es estado, es acción):
```gherkin
Given creo un personaje
Given el usuario hace login
```

### When (Cuando)
Define la **acción** que ejecuta el usuario o el sistema.

✅ **Correcto**:
```gherkin
When envío POST a /api/characters con datos válidos
When el usuario hace clic en "Guardar"
When se ejecuta el proceso de validación
```

❌ **Incorrecto** (es resultado, no acción):
```gherkin
When el sistema retorna 200
When aparece un mensaje de error
```

### Then (Entonces)
Define el **resultado esperado** después de la acción.

✅ **Correcto**:
```gherkin
Then recibo status code 201 Created
Then el personaje existe en la base de datos
Then se muestra mensaje "Operación exitosa"
```

❌ **Incorrecto** (es verificación intermedia):
```gherkin
Then verifico que los datos son válidos
Then preparo la respuesta
```

### And / But
Continúan la palabra clave anterior (Given, When, Then).

```gherkin
Given la base de datos está inicializada
And existen 10 personajes
And el usuario está autenticado

When envío GET a /api/characters
And incluyo el header Authorization

Then recibo status code 200
And el response contiene 10 personajes
And cada personaje tiene todas sus propiedades
But ningún personaje tiene datos sensibles expuestos
```

## Patrones Comunes

### API REST Endpoints

```gherkin
Feature: Operaciones CRUD de personajes

  Scenario: Crear personaje con datos válidos
    Given tengo datos válidos de un personaje
    When envío POST a /api/characters con los datos
    Then recibo status code 201 Created
    And el location header contiene /api/characters/{id}
    And el response body contiene el personaje creado

  Scenario: Validar campo obligatorio
    Given tengo datos sin el campo Name
    When envío POST a /api/characters con los datos
    Then recibo status code 400 Bad Request
    And el mensaje de error indica que Name es requerido

  Scenario: Buscar por ID inexistente
    Given no existe personaje con ID 999
    When envío GET a /api/characters/999
    Then recibo status code 404 Not Found
```

### Validaciones de Negocio

```gherkin
Feature: Validaciones de personajes

  Scenario Outline: Validar campo Side
    Given tengo datos con Side igual a "<side>"
    When envío POST a /api/characters con los datos
    Then recibo status code <status>
    And <resultado>

    Examples:
      | side   | status | resultado                          |
      | Human  | 201    | personaje creado exitosamente      |
      | God    | 201    | personaje creado exitosamente      |
      | Demon  | 400    | mensaje indica valor no permitido  |
      | null   | 400    | mensaje indica campo requerido     |
```

### Casos de Éxito y Error

```gherkin
Feature: Actualizar personaje

  Scenario: Actualización exitosa
    Given existe un personaje con ID 1
    And tengo datos válidos de actualización
    When envío PUT a /api/characters/1 con los datos
    Then recibo status code 200 OK
    And el response contiene los datos actualizados
    And la base de datos refleja los cambios

  Scenario: Actualizar personaje inexistente
    Given no existe personaje con ID 999
    When envío PUT a /api/characters/999 con datos válidos
    Then recibo status code 404 Not Found

  Scenario: Actualizar con datos inválidos
    Given existe un personaje con ID 1
    And tengo datos con PowerLevel inválido
    When envío PUT a /api/characters/1 con los datos
    Then recibo status code 400 Bad Request
    And el mensaje indica el error de validación
```

### Flujos de Usuario

```gherkin
Feature: Consultar estadísticas del Ragnarok

  Background:
    Given existen 7 personajes humanos
    And existen 7 personajes dioses
    And 4 humanos han ganado sus batallas
    And 3 dioses han ganado sus batallas

  Scenario: Obtener estadísticas generales
    When envío GET a /api/statistics
    Then recibo status code 200 OK
    And el response contiene TotalCharacters igual a 14
    And el response contiene HumanWins igual a 4
    And el response contiene GodWins igual a 3
    And el CurrentScore es "Humans: 4 - Gods: 3"
```

## Convenciones de Escritura

### Sea Específico
✅ **Correcto**:
```gherkin
Given existe un personaje con Name "Thor" y Side "God"
When envío GET a /api/characters/mythology/Norse
Then recibo una lista con 2 personajes
```

❌ **Incorrecto** (muy vago):
```gherkin
Given hay datos
When hago una petición
Then obtengo resultados
```

### Use Lenguaje de Negocio
✅ **Correcto**:
```gherkin
Given el usuario tiene permisos de administrador
When actualiza el nivel de poder del personaje
Then el cambio se refleja en el ranking
```

❌ **Incorrecto** (muy técnico):
```gherkin
Given el token JWT tiene claim admin=true
When ejecuta UPDATE en tabla Characters
Then el stored procedure recalcula ranking_cache
```

### Sea Consistente
Use la misma terminología en todos los escenarios:
- "envío GET/POST/PUT/DELETE a [ruta]"
- "recibo status code [código]"
- "el response body contiene [datos]"
- "existe/no existe [entidad] con [condición]"

## Tablas de Datos

Use tablas para datos estructurados:

```gherkin
Scenario: Crear múltiples personajes
  Given tengo los siguientes personajes para crear:
    | Name     | Side  | Mythology | PowerLevel |
    | Thor     | God   | Norse     | 99         |
    | Lu Bu    | Human | Chinese   | 95         |
    | Zeus     | God   | Greek     | 100        |
  When envío POST a /api/characters con cada personaje
  Then todos los personajes son creados exitosamente
  And la base de datos contiene 3 nuevos personajes
```

## Tags (Opcional)

Use tags para organizar y filtrar escenarios:

```gherkin
@smoke @critical
Scenario: Operación CRUD básica funciona

@integration @database
Scenario: Persistencia de datos en base de datos

@performance
Scenario: Respuesta en menos de 100ms
```

## Errores Comunes a Evitar

❌ **Mezclar Given/When/Then**:
```gherkin
Given envío POST a /api/characters  # Esto es When
When el personaje se crea          # Esto es Then
```

❌ **Demasiado técnico**:
```gherkin
Given el DbContext tiene 5 registros en tabla Characters
When ejecuto el método GetAllAsync() del repository
Then retorna List<Character> con Count == 5
```

❌ **Demasiado vago**:
```gherkin
Given el sistema está listo
When hago algo
Then funciona bien
```

❌ **Pasos de implementación**:
```gherkin
Given inicializo el mock de IRepository
And configuro Setup para retornar datos
And creo instancia del controller con el mock
# Estos son detalles de test, no criterios de aceptación
```

## Plantilla Completa

```gherkin
Feature: [Nombre de funcionalidad]
  Como [rol]
  Quiero [acción]
  Para [beneficio]

  Background:
    Given [precondición común 1]
    And [precondición común 2]

  @happy-path
  Scenario: [Escenario de éxito principal]
    Given [estado inicial]
    And [contexto adicional]
    When [acción del usuario]
    Then [resultado esperado principal]
    And [verificación adicional 1]
    And [verificación adicional 2]

  @validation
  Scenario: [Validación de campo requerido]
    Given [estado inicial]
    And [datos incompletos o inválidos]
    When [acción del usuario]
    Then [error esperado]
    And [mensaje de error específico]

  @edge-case
  Scenario Outline: [Casos límite]
    Given [estado con <parámetro>]
    When [acción con <parámetro>]
    Then [resultado según <parámetro>]

    Examples:
      | parámetro | resultado      |
      | caso1     | resultado1     |
      | caso2     | resultado2     |

  @error-handling
  Scenario: [Manejo de error específico]
    Given [condición de error]
    When [acción que causa error]
    Then [respuesta de error apropiada]
    And [sistema permanece en estado consistente]
```
