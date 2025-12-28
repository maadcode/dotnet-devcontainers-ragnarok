# Dev Containers Ragnarok

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=.net)
![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat&logo=csharp)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core%208.0-512BD4?style=flat)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?style=flat&logo=microsoftsqlserver)

API RESTful desarrollada con **ASP.NET Core 8.0 Minimal API** que implementa un sistema CRUD completo para gestionar una base de datos de personajes del universo **Ragnarok**, basada en la épica mitológica de batallas entre humanos y dioses.

## 📋 Descripción del Proyecto

El objetivo principal de este proyecto es **explorar el potencial completo del desarrollo moderno en VS Code** mediante la integración de DevContainers, MCP (Model Context Protocol), instrucciones de Copilot, agentes personalizados, archivos HTTP y Podman - todo en un proyecto cohesivo.

Para demostrar estas capacidades, se ha creado una **API RESTful con ASP.NET Core 8.0 Minimal API** que implementa un sistema CRUD completo para gestionar personajes del universo Ragnarok, basada en la épica mitológica de batallas entre humanos y dioses de diferentes mitologías (nórdica, griega, japonesa, china, entre otras).

### Características principales

- 🐳 **DevContainers**: Entorno de desarrollo completamente containerizado con configuración predefinida
- 🤖 **MCP Integration**: Model Context Protocol para interacciones avanzadas con IA
- 📝 **Copilot Instructions**: Instrucciones contextuales específicas del proyecto para GitHub Copilot
- 🧑‍💻 **Custom Agents**: Agentes especializados (Testing, Analista, Documentador) en `.github/agents/`
- 📡 **HTTP Files**: Archivos `.http` para pruebas y documentación de endpoints
- ⚙️ **EditorConfig**: Configuración unificada de formato y reglas de análisis de código
- 🔄 **CRUD completo de personajes** con Entity Framework Core
- 🔍 **Consultas avanzadas** con filtros múltiples
- 📊 **Swagger UI** para documentación interactiva

## 🛠️ Tecnologías Utilizadas

- **ASP.NET Core 8.0** - Framework para Minimal APIs
- **Entity Framework Core 8.0.11** - ORM para acceso a datos
- **SQL Server** - Sistema de gestión de base de datos
- **Swashbuckle.AspNetCore 6.5.0** - Generación de documentación OpenAPI/Swagger
- **C# 12.0** - Lenguaje de programación con nullable reference types

## 📦 Instalación y Configuración

### Prerrequisitos

- [Visual Studio Code](https://code.visualstudio.com/) - **Requerido** (el proyecto está optimizado para VS Code)
- [Docker](https://www.docker.com/get-started) o [Podman](https://podman.io/) - Para ejecutar el DevContainer
- [SQL Server](https://www.microsoft.com/sql-server) con una base de datos disponible

### Pasos de instalación

1. **Clonar el repositorio**

```bash
git clone <repository-url>
cd dotnet-devcontainers-ragnarok
```

2. **Abrir en VS Code con DevContainer**

Abre el proyecto en VS Code. Se te pedirá reabrir en DevContainer - acepta para obtener el entorno completo configurado automáticamente.

> **Nota**: Si algunas extensiones de VS Code no se instalan automáticamente al levantar el DevContainer, instálalas manualmente desde el panel de extensiones.

3. **Configurar la cadena de conexión**

Configura tu conexión a SQL Server en `src/DevContainersRagnarok.API/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RagnarokDB;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

4. **Aplicar migraciones**

```bash
cd src/DevContainersRagnarok.API
dotnet ef database update
```

5. **Ejecutar la aplicación**

```bash
dotnet run
```

La API estará disponible en:
- **HTTP**: `http://localhost:5148`
- **HTTPS**: `https://localhost:7116`
- **Swagger UI**: `https://localhost:7116/swagger`



## 🧪 Pruebas y Documentación

### Archivos HTTP para Testing

El proyecto incluye archivos `.http` para realizar pruebas manuales y documentar los endpoints:

- **Ubicación**: `src/DevContainersRagnarok.API/DevContainersRagnarok.API.http`
- **Extensión requerida**: [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) para VS Code

**Uso**:
1. La extensión REST Client se instala automáticamente con el DevContainer
2. Abre el archivo `.http` y haz clic en "Send Request" sobre cada endpoint
3. Los ejemplos incluyen todos los endpoints CRUD y de consultas

**Variable de configuración**:
```http
@DevContainersRagnarok_API_HostAddress = http://localhost:5148
```

## 📁 Estructura del Proyecto

```
dotnet-devcontainers-ragnarok/
├── .devcontainer/
│   └── devcontainer.json                 # Configuración del Dev Container
├── .github/
│   ├── agents/                           # Agentes personalizados (Testing, Analista, Documentador)
│   ├── instructions/                     # Instrucciones contextuales por tipo de archivo
│   ├── prompts/                          # Plantillas reutilizables de prompts
│   ├── copilot-instructions.md           # Instrucciones principales de Copilot
│   └── dependabot.yml                    # Configuración de Dependabot
├── .vscode/                              # Configuraciones de VS Code (si existen)
├── src/
│   └── DevContainersRagnarok.API/
│       ├── Data/
│       │   └── RagnarokDbContext.cs      # DbContext con seed data
│       ├── Endpoints/
│       │   ├── CharacterEndpoints.cs     # Endpoints CRUD
│       │   └── QueryEndpoints.cs         # Endpoints de consultas
│       ├── Migrations/                   # Migraciones de EF Core
│       ├── Models/
│       │   └── Character.cs              # Entidad Character
│       ├── DevContainersRagnarok.API.http # Archivo HTTP para pruebas
│       └── Program.cs                    # Punto de entrada
├── .editorconfig                         # Configuración de formato y análisis de código
├── .gitignore
├── DevContainersRagnarok.sln             # Solución de Visual Studio
└── README.md                             # Este archivo
```

## 🌱 Seed Data

La base de datos viene precargada con **16 personajes** de diversas mitologías que participan en el torneo Ragnarok. Los personajes se definen en el método `OnModelCreating` del archivo `Data/RagnarokDbContext.cs`.

## 🤝 Contribuciones

Las contribuciones son bienvenidas siguiendo el flujo estándar de GitHub (fork, feature branch, pull request).

## 📄 Licencia

Este proyecto es de código abierto y está disponible bajo la Licencia MIT.

---

⚡ **Desarrollado con ASP.NET Core 8.0 Minimal API** ⚡
