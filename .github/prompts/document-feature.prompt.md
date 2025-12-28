---
description: 'Genera documentación completa en Confluence para una funcionalidad o componente'
---

# Document Feature

Crea documentación técnica y funcional completa en Confluence, incluyendo diagramas UML/Mermaid, para una funcionalidad o componente del sistema.

## Información Requerida

Solicitar al usuario:

1. **Tipo de documentación**: Funcional, Técnica, o Ambas
2. **Feature/Componente**: ¿Qué se va a documentar?
3. **Audiencia**: ¿Quién leerá esto? (Developers, QA, Product Owners, Stakeholders)
4. **Nivel de detalle**: Alto nivel, Detallado, o Exhaustivo
5. **Diagramas necesarios**: Flujo, Arquitectura, Secuencia, Clases, ER

## Estructura de Documentación

### Página Principal: Resumen Ejecutivo

```markdown
# [Nombre de la Funcionalidad/Componente]

## Resumen Ejecutivo
[2-3 párrafos describiendo qué es, por qué existe, y cuál es su valor]

## Objetivos
- Objetivo 1
- Objetivo 2
- Objetivo 3

## Alcance

### En Alcance
- Funcionalidad incluida 1
- Funcionalidad incluida 2

### Fuera de Alcance
- Lo que NO se incluye
- Limitaciones conocidas

## Audiencia
- Desarrolladores: Para implementación y mantenimiento
- QA: Para testing y validación
- Product Owners: Para comprensión de funcionalidad
```

### Documentación Funcional

```markdown
# [Feature] - Documentación Funcional

## Descripción General
[Explicación detallada de qué hace la funcionalidad desde perspectiva de usuario/negocio]

## Stakeholders
| Rol | Nombre | Responsabilidad |
|-----|--------|-----------------|
| Product Owner | [Nombre] | Definición de requisitos |
| Tech Lead | [Nombre] | Decisiones técnicas |
| QA Lead | [Nombre] | Estrategia de testing |

## Casos de Uso

### UC-01: [Nombre del Caso de Uso]
- **Actor**: [Tipo de usuario]
- **Precondiciones**: 
  - Condición 1
  - Condición 2
- **Postcondiciones**:
  - Resultado 1
  - Resultado 2
- **Flujo Principal**:
  1. Usuario hace X
  2. Sistema hace Y
  3. Usuario recibe Z
- **Flujos Alternativos**:
  - **A1**: Si condición especial
    1. Paso alternativo 1
    2. Paso alternativo 2

## Diagrama de Casos de Uso

[Diagrama UML o descripción textual]

## Flujos de Proceso

### Diagrama de Flujo Principal
```mermaid
flowchart TD
    A[Inicio] --> B{Validación}
    B -->|Válido| C[Procesar]
    B -->|Inválido| D[Error]
    C --> E[Guardar]
    E --> F[Respuesta]
    D --> F
    F --> G[Fin]
```

### Descripción del Flujo
1. **Inicio**: Usuario inicia la acción
2. **Validación**: Sistema valida entrada
3. **Procesamiento**: Se ejecuta lógica de negocio
4. **Persistencia**: Datos se guardan en BD
5. **Respuesta**: Usuario recibe confirmación

## Reglas de Negocio

### RN-01: [Nombre de la Regla]
**Descripción**: [Explicación de la regla]
**Validación**: [Cómo se valida]
**Impacto**: [Qué pasa si se viola]

**Ejemplo**:
- Input: Side = "Demon"
- Output: Error "Side must be Human or God"

## Validaciones Funcionales

| Campo | Validación | Mensaje de Error |
|-------|------------|------------------|
| Name | Requerido, max 100 chars | "Name is required" |
| Side | Debe ser "Human" o "God" | "Invalid side" |
| PowerLevel | Rango 85-100 | "PowerLevel must be between 85 and 100" |

## Escenarios y Ejemplos

### Escenario 1: Caso de Éxito
**Entrada**:
```json
{
  "name": "Thor",
  "side": "God",
  "powerLevel": 99
}
```

**Salida**:
```json
{
  "id": 1,
  "name": "Thor",
  "side": "God",
  "powerLevel": 99,
  "created": "2025-01-01T00:00:00Z"
}
```

### Escenario 2: Validación Fallida
**Entrada**:
```json
{
  "name": "Test",
  "side": "Demon",
  "powerLevel": 99
}
```

**Salida**:
```json
{
  "error": "Side must be 'Human' or 'God'",
  "statusCode": 400
}
```
```

### Documentación Técnica

```markdown
# [Feature] - Documentación Técnica

## Resumen Técnico
[Descripción breve de la solución técnica implementada]

## Arquitectura

### Diagrama de Contexto (C4 Level 1)
```mermaid
graph TB
    User[Usuario/Cliente] --> API[Ragnarok API]
    API --> DB[(SQL Server Database)]
    API --> Cache[Cache Layer]
```

### Diagrama de Contenedores (C4 Level 2)
```mermaid
graph TB
    Client[HTTP Client] --> |HTTPS| MinimalAPI[Minimal API]
    MinimalAPI --> EF[Entity Framework Core]
    MinimalAPI --> Validation[FluentValidation]
    EF --> Database[(RagnarokDB)]
```

### Diagrama de Componentes (C4 Level 3)
```mermaid
graph TB
    Endpoints[Character Endpoints] --> Context[RagnarokDbContext]
    Endpoints --> Validators[Character Validators]
    Context --> Models[Character Model]
    Context --> Database[(Database)]
```

## Modelo de Dominio

### Diagrama de Clases
```mermaid
classDiagram
    class Character {
        +int Id
        +string Name
        +string Side
        +string Mythology
        +string Title
        +int Round
        +string Description
        +int PowerLevel
        +bool IsWinner
        +string WeaponOrAbility
    }
    
    class RagnarokDbContext {
        +DbSet~Character~ Characters
        +OnModelCreating()
        +SaveChangesAsync()
    }
    
    RagnarokDbContext --> Character : manages
```

### Entidades Principales

#### Character
Representa un personaje del Ragnarok (humano o dios).

| Propiedad | Tipo | Descripción | Restricciones |
|-----------|------|-------------|---------------|
| Id | int | Identificador único | PK, Identity |
| Name | string | Nombre del personaje | Required, MaxLength(100) |
| Side | string | Bando (Human/God) | Required, "Human" o "God" |
| PowerLevel | int | Nivel de poder | Required, 85-100 |
| IsWinner | bool | Ganó su batalla | Required, default false |

## Modelo de Datos

### Diagrama Entity-Relationship
```mermaid
erDiagram
    CHARACTER {
        int Id PK
        string Name
        string Side
        string Mythology
        string Title
        int Round
        string Description
        int PowerLevel
        bool IsWinner
        string WeaponOrAbility
    }
```

### Tablas

#### Characters
Almacena información de personajes del Ragnarok.

**Estructura**:
| Campo | Tipo | Nulo | Default | Descripción |
|-------|------|------|---------|-------------|
| Id | int | No | Identity | Clave primaria |
| Name | nvarchar(100) | No | - | Nombre |
| Side | nvarchar(50) | No | - | Bando |
| Mythology | nvarchar(50) | No | - | Mitología origen |
| Title | nvarchar(200) | Sí | NULL | Título/apodo |
| Round | int | Sí | NULL | Número de ronda |
| Description | nvarchar(500) | Sí | NULL | Descripción |
| PowerLevel | int | No | - | Nivel de poder |
| IsWinner | bit | No | 0 | Ganador de batalla |
| WeaponOrAbility | nvarchar(200) | Sí | NULL | Arma o habilidad |

**Índices**:
- PK_Characters (Id)
- IX_Side (Side) - Para queries frecuentes
- IX_Mythology (Mythology) - Para filtros

**Constraints**:
- CK_PowerLevel: PowerLevel BETWEEN 85 AND 100
- CK_Side: Side IN ('Human', 'God')

## APIs y Endpoints

### GET /api/characters
Obtiene todos los personajes.

**Request**:
```http
GET /api/characters HTTP/1.1
Host: localhost:5148
Accept: application/json
```

**Response** (200 OK):
```json
[
  {
    "id": 1,
    "name": "Lu Bu",
    "side": "Human",
    "mythology": "Chinese",
    "powerLevel": 95
  }
]
```

**Responses**:
- 200 OK: Lista de personajes
- 404 Not Found: No hay personajes

### POST /api/characters
Crea un nuevo personaje.

**Request**:
```http
POST /api/characters HTTP/1.1
Host: localhost:5148
Content-Type: application/json

{
  "name": "Buddha",
  "side": "Human",
  "mythology": "Buddhist",
  "powerLevel": 96
}
```

**Response** (201 Created):
```http
HTTP/1.1 201 Created
Location: /api/characters/17
Content-Type: application/json

{
  "id": 17,
  "name": "Buddha",
  "side": "Human",
  "mythology": "Buddhist",
  "powerLevel": 96
}
```

**Responses**:
- 201 Created: Personaje creado
- 400 Bad Request: Datos inválidos

### Códigos de Estado HTTP

| Código | Significado | Cuándo se usa |
|--------|-------------|---------------|
| 200 OK | Éxito | GET, PUT exitosos |
| 201 Created | Recurso creado | POST exitoso |
| 204 No Content | Éxito sin body | DELETE exitoso |
| 400 Bad Request | Datos inválidos | Validación falla |
| 404 Not Found | No encontrado | Recurso no existe |
| 500 Internal Server Error | Error servidor | Excepción no manejada |

## Diagramas de Secuencia

### Crear Personaje (POST)
```mermaid
sequenceDiagram
    participant C as Client
    participant E as CharacterEndpoints
    participant V as Validators
    participant DB as RagnarokDbContext
    participant SQL as SQL Server

    C->>E: POST /api/characters
    E->>V: Validate(character)
    
    alt Invalid Data
        V-->>E: ValidationError
        E-->>C: 400 Bad Request
    else Valid Data
        V-->>E: Valid
        E->>DB: Add(character)
        DB->>SQL: INSERT INTO Characters
        SQL-->>DB: Id = 17
        DB-->>E: character with Id
        E-->>C: 201 Created + Location header
    end
```

### Obtener por Mitología (GET)
```mermaid
sequenceDiagram
    participant C as Client
    participant E as QueryEndpoints
    participant DB as RagnarokDbContext
    participant SQL as SQL Server

    C->>E: GET /api/characters/mythology/Greek
    E->>DB: Characters.Where(mythology == "Greek")
    DB->>SQL: SELECT * FROM Characters WHERE Mythology = 'Greek'
    SQL-->>DB: List<Character>
    
    alt Characters Found
        DB-->>E: List with 5 characters
        E-->>C: 200 OK + characters
    else No Characters
        DB-->>E: Empty list
        E-->>C: 404 Not Found
    end
```

## Patrones de Diseño

### Repository Pattern (Implícito)
**Problema**: Acceso directo a base de datos acopla lógica a EF Core

**Solución**: DbContext actúa como repository
```csharp
public class RagnarokDbContext : DbContext
{
    public DbSet<Character> Characters { get; set; }
    // DbSet actúa como repository genérico
}
```

**Beneficios**:
- Abstracción de acceso a datos
- Facilita testing con in-memory database
- Centraliza queries

### Result Pattern
**Problema**: Múltiples tipos de retorno en endpoints

**Solución**: Usar Results.* para respuestas consistentes
```csharp
return character is not null 
    ? Results.Ok(character) 
    : Results.NotFound();
```

**Beneficios**:
- APIs consistentes
- Códigos HTTP correctos
- Fácil testing

## Dependencias

### Paquetes NuGet

| Paquete | Versión | Propósito |
|---------|---------|-----------|
| Microsoft.EntityFrameworkCore | 8.0.x | ORM para datos |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.x | Provider SQL Server |
| Microsoft.EntityFrameworkCore.Tools | 8.0.x | Migrations CLI |
| Swashbuckle.AspNetCore | 6.5.x | Swagger/OpenAPI |

### Dependencias del Sistema

- .NET 8.0 SDK
- SQL Server 2019+
- Visual Studio 2022 o VS Code

## Configuración

### Variables de Entorno

| Variable | Descripción | Ejemplo | Requerido |
|----------|-------------|---------|-----------|
| ASPNETCORE_ENVIRONMENT | Entorno de ejecución | Development | Sí |
| ConnectionStrings__DefaultConnection | Connection string | Server=... | Sí |

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RagnarokDB;Integrated Security=true;TrustServerCertificate=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Configuración de CORS (Futuro)
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});
```

## Deployment

### Pipeline CI/CD

```mermaid
graph LR
    A[Git Push] --> B[Build]
    B --> C[Unit Tests]
    C --> D[Integration Tests]
    D --> E[Package]
    E --> F[Deploy Dev]
    F --> G[Deploy Staging]
    G --> H[Deploy Prod]
```

### Pasos de Deployment

1. **Build**
   ```bash
   dotnet build --configuration Release
   ```

2. **Test**
   ```bash
   dotnet test --no-build
   ```

3. **Publish**
   ```bash
   dotnet publish --configuration Release --output ./publish
   ```

4. **Deploy**
   - IIS: Copiar archivos a carpeta web
   - Azure App Service: Deploy desde publish folder
   - Docker: Build y push imagen

## Consideraciones de Seguridad

- **SQL Injection**: EF Core parameteriza queries automáticamente
- **Secrets**: Usar User Secrets en desarrollo, Azure Key Vault en producción
- **HTTPS**: Forzar HTTPS en producción
- **CORS**: Configurar origins permitidos explícitamente
- **Rate Limiting**: Implementar throttling para prevenir abuso

## Performance

### Optimizaciones Aplicadas
- Índices en columnas de búsqueda frecuente (Side, Mythology)
- AsNoTracking para queries read-only
- Paginación para listas grandes (futuro)

### Métricas Objetivo
- Response time GET < 100ms
- Response time POST < 200ms
- Throughput > 1000 req/s
- Database connection pool size: 100

## Testing

### Cobertura de Tests

| Tipo | Coverage | Objetivo |
|------|----------|----------|
| Unit Tests | 85% | >80% |
| Integration Tests | 75% | >70% |
| E2E Tests | 60% | >50% |

### Escenarios de Test
- Happy paths
- Validaciones de negocio
- Edge cases (valores límite)
- Error handling
- Performance bajo carga

## Mantenimiento

### Logs y Monitoreo
- Usar ILogger para logging estructurado
- Monitorear excepciones en Application Insights
- Alertas para errores críticos

### Backup y Recovery
- Backup diario de base de datos
- Retención de 30 días
- RPO: 1 hora
- RTO: 2 horas

## Referencias

- Código Fuente: [GitHub Repo]
- API Documentation: https://localhost:5148/swagger
- Historia de Usuario: [Link a Jira RAGN-XX]
- Design Document: [Link a documento de diseño]
- Production URL: https://ragnarok-api.azurewebsites.net

## Historial de Cambios

| Fecha | Versión | Cambio | Autor |
|-------|---------|--------|-------|
| 2025-01-01 | 1.0 | Creación inicial | [Nombre] |
| 2025-01-15 | 1.1 | Agregar WeaponOrAbility | [Nombre] |
```

## Generación de Diagrama según Tipo

### Flowchart (Flujos)
```mermaid
flowchart TD
    Start[Inicio] --> Input[Recibir Request]
    Input --> Validate{Validar Datos}
    Validate -->|Válido| Process[Procesar]
    Validate -->|Inválido| Error[Error 400]
    Process --> Save[Guardar en DB]
    Save --> Success[Success 200]
    Error --> End[Fin]
    Success --> End
```

### Sequence Diagram (Interacciones)
```mermaid
sequenceDiagram
    Client->>API: Request
    API->>Validator: Validate
    Validator-->>API: Valid
    API->>Database: Query
    Database-->>API: Results
    API-->>Client: Response
```

### Class Diagram (Estructura)
```mermaid
classDiagram
    class Character {
        +int Id
        +string Name
        +string Side
    }
    class DbContext {
        +DbSet~Character~ Characters
    }
    DbContext --> Character
```

### ER Diagram (Base de Datos)
```mermaid
erDiagram
    CHARACTER ||--o{ BATTLE : participates
    CHARACTER {
        int id
        string name
        string side
    }
```

## Checklist de Completitud

Antes de publicar en Confluence:

- [ ] Resumen ejecutivo claro
- [ ] Objetivos definidos
- [ ] Alcance delimitado
- [ ] Diagramas relevantes incluidos
- [ ] Casos de uso documentados
- [ ] APIs documentadas con ejemplos
- [ ] Modelo de datos explicado
- [ ] Configuración detallada
- [ ] Consideraciones de seguridad
- [ ] Referencias a código y tickets
- [ ] Sin emojis
- [ ] Lenguaje profesional
- [ ] Formato consistente

## Publicación en Confluence

Usar MCP de Confluence para:

1. Crear página principal
2. Crear sub-páginas por tema
3. Vincular páginas relacionadas
4. Agregar labels apropiados
5. Configurar permisos de acceso
