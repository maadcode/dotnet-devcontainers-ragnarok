# Dev Containers Ragnarok

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=.net)
![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat&logo=csharp)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core%208.0-512BD4?style=flat)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?style=flat&logo=microsoftsqlserver)

API RESTful desarrollada con **ASP.NET Core 8.0 Minimal API** que implementa un sistema CRUD completo para gestionar una base de datos de personajes del universo **Ragnarok**, basada en la épica mitológica de batallas entre humanos y dioses.

## 📋 Descripción del Proyecto

Este proyecto es una API minimalista que permite gestionar personajes de diferentes mitologías (nórdica, griega, japonesa, china, entre otras) que participan en el torneo Ragnarok. La API ofrece operaciones CRUD estándar junto con consultas especializadas para filtrar personajes por bando, mitología, ronda de combate, nivel de poder y más.

### Características principales

- ✅ CRUD completo de personajes
- 🔍 Consultas avanzadas con filtros múltiples
- 📊 Endpoint de estadísticas del torneo
- 🌍 Soporte para múltiples mitologías
- 📖 Documentación interactiva con Swagger UI
- 🏗️ Arquitectura modular con patrón de endpoints

## 🛠️ Tecnologías Utilizadas

- **ASP.NET Core 8.0** - Framework para Minimal APIs
- **Entity Framework Core 8.0.11** - ORM para acceso a datos
- **SQL Server** - Sistema de gestión de base de datos
- **Swashbuckle.AspNetCore 6.5.0** - Generación de documentación OpenAPI/Swagger
- **C# 12.0** - Lenguaje de programación con nullable reference types

## 🏛️ Arquitectura

### Patrón de Endpoints Modulares

El proyecto implementa un patrón de dos archivos para organizar los endpoints:

- **`CharacterEndpoints.cs`**: Operaciones CRUD (Create, Read, Update, Delete)
- **`QueryEndpoints.cs`**: Consultas especializadas y filtros

Los endpoints se registran mediante métodos de extensión en `Program.cs`:

```csharp
app.MapCharacterEndpoints();  // Tag: "CRUD"
app.MapQueryEndpoints();       // Tag: "Consultas"
```

### DbContext con Primary Constructor

El proyecto utiliza la sintaxis moderna de **primary constructor** en C# 12:

```csharp
public class RagnarokDbContext(DbContextOptions<RagnarokDbContext> options) : DbContext(options)
{
    public DbSet<Character> Characters { get; set; }
}
```

### Configuración del Modelo

Toda la configuración del modelo se realiza mediante **Fluent API** en el método `OnModelCreating`, sin usar data annotations:

- Restricciones de longitud máxima
- Campos requeridos
- Definición de claves primarias
- Seed data extensivo

## 📦 Instalación

### Prerrequisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB, Express o Developer Edition)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [Visual Studio Code](https://code.visualstudio.com/)

### Pasos de instalación

1. **Clonar el repositorio**

```bash
git clone <repository-url>
cd minimal-api
```

2. **Restaurar dependencias**

```bash
dotnet restore
```

3. **Configurar la cadena de conexión**

Edita `src/DevContainersRagnarok.API/appsettings.json` con tu configuración de SQL Server:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RagnarokDB;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

4. **Aplicar migraciones y crear la base de datos**

```bash
cd src/DevContainersRagnarok.API
dotnet ef database update
```

5. **Ejecutar la aplicación**

```bash
dotnet run
```

La API estará disponible en:
- **HTTPS**: `https://localhost:7116`
- **HTTP**: `http://localhost:5148`
- **Swagger UI**: `https://localhost:7116/swagger`

## 🗄️ Configuración

### Variables de Entorno

#### Desarrollo Local
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RagnarokDB;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

#### Contenedor Docker (appsettings.Development.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=db;Database=RagnarokDB;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
  }
}
```

## 🔄 Migraciones de Entity Framework

### Crear una nueva migración

```bash
cd src/DevContainersRagnarok.API
dotnet ef migrations add NombreDeLaMigracion
```

### Aplicar migraciones a la base de datos

```bash
dotnet ef database update
```

### Revertir a una migración específica

```bash
dotnet ef database update NombreDeLaMigracion
```

### Eliminar la última migración (no aplicada)

```bash
dotnet ef migrations remove
```

## 🚀 Endpoints Disponibles

### CRUD Operations (Tag: "CRUD")

#### GET - Obtener todos los personajes
```http
GET /api/characters
```

**Respuesta (200 OK)**
```json
[
  {
    "id": 1,
    "name": "Lu Bu",
    "side": "Human",
    "mythology": "Chinese",
    "title": "The Flying General",
    "round": 1,
    "description": "El guerrero más fuerte de los Tres Reinos",
    "powerLevel": 95,
    "isWinner": false,
    "weaponOrAbility": "Sky Piercer"
  }
]
```

#### GET - Obtener personaje por ID
```http
GET /api/characters/{id}
```

**Ejemplo**: `GET /api/characters/1`

#### POST - Crear un nuevo personaje
```http
POST /api/characters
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
```

**Respuesta (201 Created)**
```json
{
  "id": 16,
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
```

#### PUT - Actualizar un personaje
```http
PUT /api/characters/{id}
Content-Type: application/json

{
  "name": "Lu Bu",
  "side": "Human",
  "mythology": "Chinese",
  "title": "The Flying General - Updated",
  "round": 1,
  "description": "El guerrero más fuerte de los Tres Reinos - Actualizado",
  "powerLevel": 96,
  "isWinner": false,
  "weaponOrAbility": "Sky Piercer"
}
```

#### DELETE - Eliminar un personaje
```http
DELETE /api/characters/{id}
```

**Respuesta (204 No Content)**

---

### Query Endpoints (Tag: "Consultas")

#### GET - Filtrar por bando (Human/God)
```http
GET /api/characters/side/{side}
```

**Ejemplos**:
- `GET /api/characters/side/human` - Obtener todos los humanos
- `GET /api/characters/side/god` - Obtener todos los dioses

#### GET - Filtrar por mitología
```http
GET /api/characters/mythology/{mythology}
```

**Ejemplos**:
- `GET /api/characters/mythology/greek` - Personajes de mitología griega
- `GET /api/characters/mythology/norse` - Personajes de mitología nórdica
- `GET /api/characters/mythology/japanese` - Personajes de mitología japonesa

#### GET - Filtrar por ronda
```http
GET /api/characters/round/{round}
```

**Ejemplo**: `GET /api/characters/round/1` - Personajes de la ronda 1

#### GET - Obtener solo ganadores
```http
GET /api/characters/winners
```

#### GET - Filtrar por nivel de poder mínimo
```http
GET /api/characters/power/{minPower}
```

**Ejemplos**:
- `GET /api/characters/power/95` - Personajes con poder ≥ 95
- `GET /api/characters/power/90` - Personajes con poder ≥ 90

#### GET - Buscar por nombre
```http
GET /api/characters/search/{name}
```

**Ejemplos**:
- `GET /api/characters/search/thor` - Buscar "Thor"
- `GET /api/characters/search/ko` - Búsqueda parcial (retorna "Kojiro Sasaki", etc.)

---

### Statistics & Utilities

#### GET - Estadísticas del torneo
```http
GET /api/statistics
```

**Respuesta (200 OK)**
```json
{
  "totalCharacters": 15,
  "totalHumans": 7,
  "totalGods": 8,
  "humanWins": 3,
  "godWins": 4,
  "averagePowerLevel": 93.5,
  "strongestCharacter": "Zeus"
}
```

#### GET - Obtener todas las mitologías disponibles
```http
GET /api/mythologies
```

**Respuesta (200 OK)**
```json
[
  "Norse",
  "Greek",
  "Japanese",
  "Chinese",
  "Hindu",
  "Egyptian",
  "Biblical"
]
```

## 🧪 Testing

El proyecto incluye un archivo **`minimal-api.http`** para realizar pruebas manuales con la extensión [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) de VS Code.

### Uso del archivo .http

1. Instala la extensión **REST Client** en VS Code
2. Abre el archivo `src/DevContainersRagnarok.API/DevContainersRagnarok.API.http`
3. Haz clic en "Send Request" sobre cada endpoint para probarlo
4. Los ejemplos incluyen todos los endpoints CRUD y de consultas

**Variable de configuración**:
```http
@DevContainersRagnarok_API_HostAddress = http://localhost:5148
```

## 📁 Estructura del Proyecto

```
DevContainersRagnarok/
├── src/
│   └── DevContainersRagnarok.API/
│       ├── Data/
│       │   └── RagnarokDbContext.cs      # DbContext con seed data
│       ├── Endpoints/
│       │   ├── CharacterEndpoints.cs     # Endpoints CRUD
│       │   └── QueryEndpoints.cs         # Endpoints de consultas
│       ├── Migrations/                    # Migraciones de EF Core
│       ├── Models/
│       │   └── Character.cs              # Entidad Character
│       ├── Properties/
│       │   └── launchSettings.json       # Configuración de lanzamiento
│       ├── appsettings.json              # Configuración (producción)
│       ├── appsettings.Development.json  # Configuración (desarrollo)
│       ├── DevContainersRagnarok.API.csproj   # Archivo de proyecto
│       ├── DevContainersRagnarok.API.http     # Pruebas REST Client
│       └── Program.cs                    # Punto de entrada
├── .gitignore
├── DevContainersRagnarok.sln             # Solución de Visual Studio
└── README.md                             # Este archivo
```

## 📊 Modelo de Datos

### Entidad `Character`

| Propiedad        | Tipo      | Requerido | Descripción                                    |
|------------------|-----------|-----------|------------------------------------------------|
| `Id`             | `int`     | ✅        | Identificador único (clave primaria)           |
| `Name`           | `string`  | ✅        | Nombre del personaje (max 100 caracteres)      |
| `Side`           | `string`  | ✅        | Bando: "Human" o "God" (case-sensitive)        |
| `Mythology`      | `string`  | ✅        | Mitología de origen (max 50 caracteres)        |
| `Title`          | `string?` | ❌        | Título o apodo (max 200 caracteres)            |
| `Round`          | `int?`    | ❌        | Ronda del torneo en la que participa           |
| `Description`    | `string?` | ❌        | Descripción del personaje (max 500 caracteres) |
| `PowerLevel`     | `int`     | ✅        | Nivel de poder (rango típico: 85-100)          |
| `IsWinner`       | `bool`    | ✅        | Indica si ganó su combate                      |
| `WeaponOrAbility`| `string?` | ❌        | Arma o habilidad característica                |

### Convenciones del Modelo

- **Side**: Debe ser exactamente `"Human"` o `"God"` (case-sensitive en seed data)
- **PowerLevel**: Los dioses típicamente tienen 95-100, humanos 85-98
- **Mythology**: Ejemplos: "Norse", "Greek", "Japanese", "Chinese", "Hindu", "Egyptian", "Biblical"
- **Nullable Reference Types**: Habilitado en el proyecto (`<Nullable>enable</Nullable>`)

## 🌱 Seed Data

La base de datos viene precargada con **más de 100 personajes** de diversas mitologías:

### Ejemplos de personajes incluidos

**Humanos**:
- **Lu Bu** (Chinese) - "The Flying General"
- **Adam** (Biblical) - "The Father of Humanity"
- **Kojiro Sasaki** (Japanese) - "History's Greatest Loser"
- **Jack the Ripper** (British) - "The Infamous Serial Killer"

**Dioses**:
- **Thor** (Norse) - "God of Thunder"
- **Zeus** (Greek) - "King of the Gods"
- **Poseidon** (Greek) - "God of the Seas"
- **Shiva** (Hindu) - "The Destroyer"

Todos los personajes se definen en el método `OnModelCreating` del archivo [`Data/RagnarokDbContext.cs`](src/DevContainersRagnarok.API/Data/RagnarokDbContext.cs).

## 📖 Documentación Swagger

La API cuenta con documentación interactiva generada automáticamente con **Swagger UI**.

### Acceder a Swagger

1. Ejecuta la aplicación en modo Development:
   ```bash
   dotnet run --environment Development
   ```

2. Navega a: `https://localhost:7116/swagger`

3. Explora los endpoints organizados por tags:
   - **CRUD**: Operaciones básicas
   - **Consultas**: Filtros y búsquedas

### Características de Swagger

- ✅ Todos los endpoints documentados con nombres descriptivos (`.WithName()`)
- ✅ Agrupación por tags (`"CRUD"` y `"Consultas"`)
- ✅ Schemas automáticos del modelo `Character`
- ✅ Pruebas interactivas directamente desde el navegador

## 🔧 Ejecución

### Ejecutar en modo Development

```bash
dotnet run --project src/DevContainersRagnarok.API/DevContainersRagnarok.API.csproj --environment Development
```

### Ejecutar en modo Production

```bash
dotnet run --project src/DevContainersRagnarok.API/DevContainersRagnarok.API.csproj --environment Production
```

### Compilar el proyecto

```bash
dotnet build
```

### Limpiar artefactos de compilación

```bash
dotnet clean
```

### Publicar para despliegue

```bash
dotnet publish -c Release -o ./publish
```

## 🐛 Solución de Problemas

### Error: "Cannot connect to SQL Server"

**Solución**:
1. Verifica que SQL Server esté ejecutándose
2. Confirma la cadena de conexión en `appsettings.json`
3. Para LocalDB usa: `Server=(localdb)\\mssqllocaldb;Database=RagnarokDB;Trusted_Connection=true;`

### Error: "The entity type 'Character' requires a primary key"

**Solución**:
- Asegúrate de ejecutar las migraciones: `dotnet ef database update`

### Swagger no aparece

**Solución**:
- Verifica que estés ejecutando en modo Development
- Confirma que `app.UseSwagger()` y `app.UseSwaggerUI()` estén en `Program.cs`

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Haz un fork del proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📝 Convenciones de Código

- **Namespace**: Usa guión bajo `minimal_api` (definido en `RootNamespace`)
- **Variables**: Tipado explícito preferido sobre `var`
- **Comparaciones de strings**: Usa `StringComparison.CurrentCultureIgnoreCase`
- **Null handling**: Patrón `value is not null ? Results.Ok(value) : Results.NotFound()`
- **Comentarios**: Preferiblemente en español para mantener consistencia con seed data

## 📄 Licencia

Este proyecto es de código abierto y está disponible bajo la [Licencia MIT](LICENSE).

## 👥 Autores

- Proyecto desarrollado como ejemplo de **ASP.NET Core 8.0 Minimal API**
- Basado en el universo del manga/anime **Record of Ragnarok (Shuumatsu no Valkyrie)**

---

⚡ **Desarrollado con ASP.NET Core 8.0 Minimal API** ⚡
