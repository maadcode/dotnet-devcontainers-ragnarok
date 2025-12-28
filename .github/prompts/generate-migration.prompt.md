---
description: 'Guía para crear y aplicar migraciones de Entity Framework Core'
---

# Generate Database Migration

Genera y aplica migraciones de Entity Framework Core para el proyecto Ragnarok API.

## Proceso Completo

### 1. Análisis de Cambios

Primero, determinar qué cambios se realizaron:

**Cambios en Modelos:**
- ¿Se agregaron nuevas propiedades?
- ¿Se modificaron tipos de datos?
- ¿Se cambiaron nombres de propiedades?
- ¿Se agregaron nuevas entidades?

**Cambios en DbContext:**
- ¿Se actualizó configuración Fluent API?
- ¿Se agregó seed data?
- ¿Se modificaron relaciones?
- ¿Se agregaron constraints?

### 2. Nombrar la Migración

Usar PascalCase descriptivo:

✅ **Buenos nombres:**
- `AddWeaponPropertyToCharacter`
- `UpdatePowerLevelConstraints`
- `AddBattleEntity`
- `SeedAdditionalCharacters`
- `RenameDescriptionToDescription`

❌ **Malos nombres:**
- `Migration1`
- `Update`
- `Changes`
- `fix_db`

### 3. Generar la Migración

**Comando:**
```bash
cd src/minimal-api
dotnet ef migrations add [MigrationName]
```

**Ejemplo real:**
```bash
cd src/minimal-api
dotnet ef migrations add AddRoundNumberToCharacter
```

**Output esperado:**
```
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

### 4. Revisar Archivos Generados

Entity Framework crea 3 archivos en `Migrations/`:

1. **`[Timestamp]_[MigrationName].cs`**: La migración principal
   - Método `Up()`: Aplica cambios
   - Método `Down()`: Revierte cambios

2. **`[Timestamp]_[MigrationName].Designer.cs`**: Metadata de la migración

3. **`RagnarokDbContextModelSnapshot.cs`**: Estado actual del modelo

**Revisar el método Up():**
```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.AddColumn<string>(
        name: "WeaponOrAbility",
        table: "Characters",
        type: "nvarchar(200)",
        maxLength: 200,
        nullable: true);
}
```

### 5. Validar la Migración

Antes de aplicar, verificar:

- [ ] Los cambios reflejan lo que esperabas
- [ ] No hay pérdida de datos no intencional
- [ ] Los tipos de datos son correctos
- [ ] Las restricciones se mantienen
- [ ] Seed data está preservado

**Si hay errores, remover y recrear:**
```bash
dotnet ef migrations remove
# Corregir el código
dotnet ef migrations add [MigrationName]
```

### 6. Aplicar la Migración

**Comando:**
```bash
dotnet ef database update
```

**Output esperado:**
```
Build started...
Build succeeded.
Applying migration '[Timestamp]_[MigrationName]'.
Done.
```

### 7. Verificar Base de Datos

**Opción 1: SQL Server Management Studio**
- Conectar a `localhost`
- Ver tabla `__EFMigrationsHistory`
- Verificar estructura de tablas

**Opción 2: CLI**
```bash
# Ver migraciones aplicadas
dotnet ef migrations list
```

**Opción 3: Código**
```csharp
// En Program.cs o startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RagnarokDbContext>();
    var migrations = db.Database.GetAppliedMigrations();
    Console.WriteLine($"Applied migrations: {string.Join(", ", migrations)}");
}
```

## Escenarios Comunes

### Agregar Nueva Propiedad

**1. Modificar el modelo:**
```csharp
public class Character
{
    // ... propiedades existentes
    public string? WeaponOrAbility { get; set; }  // Nueva propiedad
}
```

**2. Actualizar configuración Fluent API:**
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Character>(entity =>
    {
        // ... configuración existente
        entity.Property(e => e.WeaponOrAbility).HasMaxLength(200);
    });
}
```

**3. Generar migración:**
```bash
dotnet ef migrations add AddWeaponProperty
```

**4. Aplicar:**
```bash
dotnet ef database update
```

### Cambiar Tipo de Dato

**1. Modificar el modelo:**
```csharp
// Antes
public int PowerLevel { get; set; }

// Después
public double PowerLevel { get; set; }
```

**2. Migración:**
```bash
dotnet ef migrations add ChangePowerLevelToDouble
```

**⚠️ Advertencia:** Esto puede causar pérdida de precisión o datos.

### Agregar Seed Data

**1. Agregar en OnModelCreating:**
```csharp
modelBuilder.Entity<Character>().HasData(
    new Character
    {
        Id = 17,  // Siguiente ID secuencial
        Name = "Buddha",
        Side = "Human",
        Mythology = "Buddhist",
        Title = "The Enlightened One",
        Round = 6,
        Description = "El iluminado que traicionó a los dioses",
        PowerLevel = 96,
        IsWinner = true,
        WeaponOrAbility = "Future Vision"
    }
);
```

**2. Generar migración:**
```bash
dotnet ef migrations add AddBuddhaCharacter
```

**3. La migración incluirá INSERT:**
```csharp
migrationBuilder.InsertData(
    table: "Characters",
    columns: new[] { "Id", "Name", "Side", /* ... */ },
    values: new object[] { 17, "Buddha", "Human", /* ... */ });
```

### Crear Nueva Entidad

**1. Crear el modelo:**
```csharp
public class Battle
{
    public int Id { get; set; }
    public required int Round { get; set; }
    public required int CharacterId1 { get; set; }
    public required int CharacterId2 { get; set; }
    public int? WinnerId { get; set; }
}
```

**2. Agregar DbSet:**
```csharp
public DbSet<Battle> Battles { get; set; }
```

**3. Configurar en OnModelCreating:**
```csharp
modelBuilder.Entity<Battle>(entity =>
{
    entity.HasKey(e => e.Id);
    entity.Property(e => e.Round).IsRequired();
    // ... más configuración
});
```

**4. Generar migración:**
```bash
dotnet ef migrations add AddBattleEntity
```

## Revertir Migraciones

### Remover Última Migración (No Aplicada)

```bash
dotnet ef migrations remove
```

### Revertir a Migración Anterior (Ya Aplicada)

**1. Listar migraciones:**
```bash
dotnet ef migrations list
```

**Output:**
```
20251220232737_InitialCreate (Applied)
20251221094521_AddWeaponProperty (Applied)
20251221105633_AddRoundNumber (Applied)
```

**2. Revertir a migración específica:**
```bash
dotnet ef database update InitialCreate
```

**3. Remover archivos de migración no deseados:**
```bash
dotnet ef migrations remove
```

### Revertir Todo

```bash
# Revertir todas las migraciones
dotnet ef database update 0

# Recrear desde cero
dotnet ef database update
```

## Troubleshooting

### Error: "Build failed"

```bash
# Limpiar y reconstruir
dotnet clean
dotnet build
```

### Error: "A migration has already been applied to the database"

La base de datos está fuera de sync:

```bash
# Opción 1: Forzar actualización
dotnet ef database update --force

# Opción 2: Eliminar y recrear DB
dotnet ef database drop
dotnet ef database update
```

### Error: "Introducing FOREIGN KEY constraint may cause cycles"

Hay relaciones circulares. Revisar y ajustar configuración:

```csharp
entity.HasOne(e => e.RelatedEntity)
    .WithMany()
    .OnDelete(DeleteBehavior.NoAction);  // En lugar de Cascade
```

### Error: Connection String

Verificar que apunta a servidor correcto:

**Local:**
```json
"Server=localhost;Database=RagnarokDB;Integrated Security=true;TrustServerCertificate=true;"
```

**Docker:**
```json
"Server=db;Database=RagnarokDB;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
```

## Checklist Final

Antes de confirmar cambios:

- [ ] Migración tiene nombre descriptivo
- [ ] Método `Up()` aplica cambios correctos
- [ ] Método `Down()` revierte correctamente
- [ ] Seed data está preservado
- [ ] IDs de seed data son secuenciales (17, 18, 19...)
- [ ] Constraints de negocio se mantienen (PowerLevel 85-100, Side Human/God)
- [ ] Migración aplicada exitosamente
- [ ] Base de datos verificada
- [ ] Tests siguen pasando

## Comandos Útiles Adicionales

```bash
# Ver historial de migraciones
dotnet ef migrations list

# Generar script SQL (sin aplicar)
dotnet ef migrations script

# Generar script SQL de última migración
dotnet ef migrations script InitialCreate AddWeaponProperty

# Ver información de la conexión
dotnet ef dbcontext info

# Validar el contexto
dotnet ef dbcontext validate
```

## Convenciones del Proyecto Ragnarok

1. **IDs secuenciales**: Seed data continúa desde 16 (17, 18, 19...)
2. **Descripciones en español**: Mantener consistencia
3. **Side case-sensitive**: "Human" o "God" exactamente
4. **PowerLevel**: Rango 85-100
5. **Fluent API**: Toda configuración en `OnModelCreating`
