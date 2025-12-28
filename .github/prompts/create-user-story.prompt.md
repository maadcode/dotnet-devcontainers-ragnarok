---
description: 'Crea una historia de usuario completa en Jira con criterios en Gherkin'
---

# Create User Story

Crea una historia de usuario completa en formato estándar, lista para ser ingresada en Jira, con criterios de aceptación en Gherkin y módulos afectados identificados.

## Información Requerida

Solicitar al usuario:

1. **Feature/Epic**: ¿A qué funcionalidad pertenece?
2. **Usuario/Rol**: ¿Quién usará esta funcionalidad?
3. **Acción**: ¿Qué quiere hacer el usuario?
4. **Beneficio**: ¿Por qué es valioso?
5. **Contexto adicional**: Detalles técnicos o de negocio

## Estructura de Historia de Usuario

### Título
Formato: `[Acción] [Objeto]`

Ejemplos:
- `Implementar endpoint GET para listar personajes`
- `Crear validaciones de negocio para Side`
- `Agregar filtro por mitología`

### Descripción (User Story)

```
Como [tipo de usuario/rol]
Quiero [realizar alguna acción]
Para [obtener algún beneficio/valor]
```

**Ejemplo:**
```
Como desarrollador de la API
Quiero crear personajes a través de un endpoint POST
Para permitir la gestión dinámica del roster del Ragnarok
```

### Contexto

Información adicional sobre el problema o necesidad:
- ¿Por qué se necesita ahora?
- ¿Qué problema resuelve?
- ¿Hay restricciones o dependencias?

### Criterios de Aceptación (Gherkin)

Seguir el formato completo de Gherkin:

```gherkin
Feature: [Nombre de la funcionalidad]
  Como [rol]
  Quiero [acción]
  Para [beneficio]

  Background:
    Given [precondiciones comunes]
    And [otra precondición]

  Scenario: [Escenario principal de éxito]
    Given [estado inicial]
    When [acción del usuario]
    Then [resultado esperado]
    And [verificación adicional]

  Scenario: [Escenario de validación]
    Given [estado inicial]
    When [acción inválida]
    Then [error esperado]
    And [mensaje de error]

  Scenario Outline: [Casos con datos variables]
    Given [estado con <parámetro>]
    When [acción con <parámetro>]
    Then [resultado según <parámetro>]

    Examples:
      | parámetro | resultado |
      | valor1    | resultado1 |
      | valor2    | resultado2 |
```

### Módulos Afectados

Identificar todos los componentes que se modificarán o crearán:

```
Módulos Afectados:
- Backend:
  - Endpoints: [Archivos específicos]
  - Servicios: [Clases de lógica de negocio]
  - Repositorios: [Acceso a datos]
  - Modelos: [Entidades]
  
- Base de Datos:
  - Tablas: [Tablas a crear/modificar]
  - Migrations: [Migraciones necesarias]
  - Constraints: [Restricciones a agregar]
  
- Tests:
  - Unit Tests: [Clases de test unitario]
  - Integration Tests: [Tests de integración]
  
- Documentación:
  - Swagger: [Actualización de documentación API]
  - HTTP Files: [Ejemplos de requests]
```

### Estimación

Usar escala de Story Points (Fibonacci):
- 1: Trivial (1-2 horas)
- 2: Simple (medio día)
- 3: Moderado (1 día)
- 5: Complejo (2-3 días)
- 8: Muy complejo (3-5 días)
- 13: Épico (debe dividirse)

### Prioridad

- **Critical**: Bloqueante, debe hacerse de inmediato
- **High**: Importante, en el próximo sprint
- **Medium**: Deseable, puede esperar
- **Low**: Nice to have

### Sprint

Indicar sprint objetivo o backlog

### Labels

Tags para categorización:
- `backend`, `frontend`, `database`
- `api`, `endpoint`, `crud`
- `validation`, `bugfix`, `enhancement`
- `technical-debt`, `refactoring`

### Dependencias

Listar historias o tareas relacionadas:
- **Bloqueado por**: Historias que deben completarse primero
- **Bloquea a**: Historias que dependen de esta
- **Relacionado con**: Historias en el mismo contexto

### Notas Técnicas

Consideraciones de implementación:
- Patrones de diseño a usar
- Restricciones técnicas
- Decisiones arquitectónicas
- Performance considerations

### Definition of Done (DoD)

Criterios para considerar la historia completa:
- [ ] Código implementado según criterios
- [ ] Unit tests escritos y pasando (>80% cobertura)
- [ ] Integration tests escritos y pasando
- [ ] Code review aprobado
- [ ] Documentación actualizada
- [ ] Sin deuda técnica crítica
- [ ] Merged a rama develop

## Plantilla Completa

```markdown
# [PROYECTO-XXX] [Título de la Historia]

## Descripción
Como [rol]
Quiero [acción]
Para [beneficio]

## Contexto
[Explicación del problema o necesidad. Por qué se requiere esta funcionalidad.]

## Criterios de Aceptación
```gherkin
Feature: [Nombre de la feature]
  Como [rol]
  Quiero [acción]
  Para [beneficio]

  Background:
    Given [precondición común]
    And [otra precondición]

  Scenario: [Escenario de éxito]
    Given [estado inicial]
    When [acción]
    Then [resultado]
    And [verificación]

  Scenario: [Validación]
    Given [estado inicial]
    When [acción inválida]
    Then [error]
    And [mensaje]

  Scenario Outline: [Casos con datos]
    Given [estado con <param>]
    When [acción con <param>]
    Then [resultado con <param>]

    Examples:
      | param  | resultado |
      | valor1 | result1   |
      | valor2 | result2   |
```

## Módulos Afectados
- Backend:
  - Endpoints: [lista]
  - Servicios: [lista]
  - Modelos: [lista]
- Base de Datos:
  - Tablas: [lista]
  - Migrations: [lista]
- Tests:
  - Unit Tests: [lista]
  - Integration Tests: [lista]

## Estimación
[X] Story Points

## Prioridad
[High/Medium/Low/Critical]

## Sprint
Sprint [N] - [Tema]

## Labels
[backend, api, crud, etc.]

## Dependencias
- Bloqueado por: [PROYECTO-YYY]
- Relacionado con: [PROYECTO-ZZZ]

## Notas Técnicas
- [Nota 1]
- [Nota 2]

## Definition of Done
- [ ] Código implementado según criterios
- [ ] Unit tests >80% cobertura
- [ ] Integration tests pasando
- [ ] Code review aprobado
- [ ] Documentación actualizada
- [ ] Merged a develop
```

## Ejemplos por Tipo

### 1. Historia de Feature (Endpoint)

```markdown
# RAGN-3 Implementar endpoint POST para crear personaje

## Descripción
Como desarrollador de la API
Quiero crear un nuevo personaje a través de un endpoint POST
Para permitir la inserción dinámica de personajes en la base de datos

## Contexto
Se requiere un endpoint que permita crear personajes con todas sus propiedades,
incluyendo validaciones de negocio para Side (Human/God) y PowerLevel (85-100).
Este endpoint es parte del CRUD básico necesario para la gestión del roster.

## Criterios de Aceptación
```gherkin
Feature: Crear personaje
  Como desarrollador de la API
  Quiero crear personajes nuevos
  Para gestionar el roster del Ragnarok

  Background:
    Given la base de datos está inicializada
    And el endpoint POST /api/characters está disponible

  Scenario: Crear personaje humano válido
    Given tengo datos válidos de un personaje humano
    When envío POST a /api/characters con los datos
    Then recibo status code 201 Created
    And el location header contiene /api/characters/{id}
    And el response body contiene el personaje creado con su Id
    And el personaje existe en la base de datos

  Scenario: Validar campo Side obligatorio
    Given tengo datos sin el campo Side
    When envío POST a /api/characters con los datos
    Then recibo status code 400 Bad Request
    And el mensaje indica que Side es requerido

  Scenario Outline: Validar rango de PowerLevel
    Given tengo datos con PowerLevel igual a <power>
    When envío POST a /api/characters con los datos
    Then recibo status code <status>

    Examples:
      | power | status |
      | 84    | 400    |
      | 85    | 201    |
      | 100   | 201    |
      | 101   | 400    |
```

## Módulos Afectados
- Backend:
  - Endpoints: CharacterEndpoints.cs (método MapPost)
  - Modelos: Character.cs
  - Context: RagnarokDbContext.cs
  
- Tests:
  - Unit Tests: CharacterEndpoints_Create_Tests.cs
  - Integration Tests: CharacterApiIntegrationTests.cs

## Estimación
5 Story Points

## Prioridad
High

## Sprint
Sprint 1 - CRUD API

## Labels
backend, api, crud, create, endpoint

## Dependencias
- Relacionado con: RAGN-1 (GET all), RAGN-2 (GET by ID)

## Notas Técnicas
- Usar Results.Created con location URI
- Validar Side case-sensitive como en seed data
- PowerLevel debe estar entre 85-100
- Considerar usar FluentValidation para validaciones complejas

## Definition of Done
- [x] Código implementado en CharacterEndpoints.cs
- [x] Validaciones de negocio implementadas
- [x] Unit tests para validaciones
- [x] Integration tests para endpoint POST
- [x] Code review completado
- [x] Documentación en .http file actualizada
- [x] Merged a develop
```

### 2. Historia Técnica (Database)

```markdown
# RAGN-10 Agregar campo WeaponOrAbility a Character

## Descripción
Como desarrollador
Quiero agregar el campo WeaponOrAbility al modelo Character
Para almacenar la información del arma o habilidad característica de cada personaje

## Contexto
El modelo actual no incluye información sobre las armas o habilidades características
de los personajes. Esta información es relevante para consultas y visualización.

## Criterios de Aceptación
```gherkin
Feature: Campo WeaponOrAbility en Character
  Como desarrollador
  Quiero agregar campo WeaponOrAbility
  Para completar información de personajes

  Scenario: Crear migración con nuevo campo
    Given el modelo Character actualizado
    When genero migración AddWeaponProperty
    Then la migración crea columna WeaponOrAbility
    And la columna es nvarchar(200) nullable

  Scenario: Actualizar seed data existente
    Given existen 16 personajes en seed data
    When aplico la migración
    Then todos los personajes mantienen sus datos
    And se pueden agregar valores a WeaponOrAbility

  Scenario: Crear personaje con weapon
    Given tengo datos con WeaponOrAbility
    When creo el personaje
    Then el campo se guarda correctamente
```

## Módulos Afectados
- Backend:
  - Modelos: Character.cs
  - Context: RagnarokDbContext.cs (configuración Fluent API)
  
- Base de Datos:
  - Migrations: AddWeaponPropertyToCharacter
  - Seed Data: Actualizar datos existentes

## Estimación
3 Story Points

## Prioridad
Medium

## Sprint
Sprint 1 - CRUD API

## Labels
database, migration, model, backend

## Notas Técnicas
- Campo nullable (string?)
- MaxLength 200 caracteres
- Actualizar seed data con valores apropiados

## Definition of Done
- [x] Propiedad agregada al modelo
- [x] Configuración Fluent API actualizada
- [x] Migración generada y aplicada
- [x] Seed data actualizado
- [x] Tests existentes siguen pasando
- [x] Merged a develop
```

### 3. Historia de Testing

```markdown
# RAGN-15 Crear suite de integration tests para CRUD

## Descripción
Como desarrollador
Quiero tener integration tests completos para los endpoints CRUD
Para asegurar que los endpoints funcionan correctamente end-to-end

## Contexto
Los endpoints CRUD están implementados pero no tienen coverage de integration testing.
Se necesitan tests que validen el comportamiento completo con base de datos real.

## Criterios de Aceptación
```gherkin
Feature: Integration tests para CRUD
  Como desarrollador
  Quiero tests de integración
  Para validar endpoints

  Scenario: Tests para GET all
    Given existe CharacterEndpointsTests
    When ejecuto GetAllCharacters tests
    Then verifica status 200 OK
    And verifica lista no vacía

  Scenario: Tests para POST
    Given tengo tests de creación
    When ejecuto CreateCharacter tests
    Then verifica status 201 Created
    And verifica location header
    And verifica validaciones

  Scenario: Coverage de casos edge
    Given tengo tests para edge cases
    When ejecuto toda la suite
    Then valida IDs inválidos
    And valida datos faltantes
    And valida rangos incorrectos
```

## Módulos Afectados
- Tests:
  - Integration Tests: CharacterApiIntegrationTests.cs (nuevo)
  - Setup: TestWebApplicationFactory (si necesario)

## Estimación
8 Story Points

## Prioridad
High

## Sprint
Sprint 1 - CRUD API

## Labels
testing, integration-tests, quality

## Dependencias
- Bloqueado por: RAGN-1, RAGN-2, RAGN-3, RAGN-4, RAGN-5

## Notas Técnicas
- Usar WebApplicationFactory
- Base de datos in-memory o test database
- Limpiar datos entre tests

## Definition of Done
- [x] Suite completa de integration tests
- [x] Coverage >80% de endpoints CRUD
- [x] Tests happy path y error cases
- [x] Todos los tests pasando
- [x] Documentación de setup
- [x] Merged a develop
```

## Generación desde Input del Usuario

**Usuario dice:**
> "Necesito un endpoint que filtre personajes por mitología"

**Generar:**

1. **Extraer información**:
   - Acción: Filtrar personajes
   - Criterio: Por mitología
   - Usuario: Desarrollador/consumidor de API

2. **Crear historia**:

```markdown
# RAGN-XX Implementar filtro de personajes por mitología

## Descripción
Como consumidor de la API
Quiero filtrar personajes por mitología
Para obtener solo los personajes de una mitología específica

## Contexto
Los usuarios necesitan consultar personajes agrupados por su origen mitológico
para análisis y visualización temática.

## Criterios de Aceptación
[... generar Gherkin completo ...]

## Módulos Afectados
- Backend:
  - Endpoints: QueryEndpoints.cs
  - Endpoint: GET /api/characters/mythology/{mythology}

## Estimación
3 Story Points

## [... resto de campos ...]
```

## Checklist de Validación

Antes de entregar la historia:

- [ ] Título es claro y descriptivo
- [ ] Historia usa formato "Como... Quiero... Para..."
- [ ] Criterios de aceptación en Gherkin completo
- [ ] Todos los escenarios relevantes cubiertos
- [ ] Módulos afectados identificados completamente
- [ ] Estimación razonable
- [ ] Prioridad definida
- [ ] Labels apropiados
- [ ] DoD completo

## Notas Adicionales

- Si la historia es muy grande (>8 SP), sugerir dividirla
- Incluir siempre escenarios de error, no solo happy path
- Pensar en edge cases (valores nulos, vacíos, extremos)
- Considerar performance para queries grandes
- Documentar decisiones técnicas importantes
