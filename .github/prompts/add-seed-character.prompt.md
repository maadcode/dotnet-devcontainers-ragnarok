---
description: 'Agrega un nuevo personaje a los datos seed del DbContext'
---

# Add Seed Character

Agrega un nuevo personaje a los datos iniciales (seed data) del `RagnarokDbContext` siguiendo las convenciones del proyecto.

## Información Requerida

Solicitar al usuario:

1. **Name**: Nombre del personaje
2. **Side**: "Human" o "God" (case-sensitive)
3. **Mythology**: Mitología de origen
4. **Title**: Título o apodo (opcional)
5. **Round**: Número de ronda (null si no ha peleado)
6. **Description**: Descripción en español
7. **PowerLevel**: 85-100 (humans 85-98, gods 95-100)
8. **IsWinner**: true/false
9. **WeaponOrAbility**: Arma o habilidad característica

## Proceso

### 1. Determinar Próximo ID

Verificar último ID usado en seed data actual:

```csharp
// Último ID actual: 16 (Göll)
// Próximo ID disponible: 17
```

**Regla**: Continuar secuencia numérica sin saltos.

### 2. Validar Datos

Antes de agregar, validar:

**Side (MANDATORY)**:
- ✅ Exactamente "Human"
- ✅ Exactamente "God"
- ❌ "human", "god", "Demon", "Valkyrie", etc.

**PowerLevel (MANDATORY)**:
- Humans: típicamente 85-98
- Gods: típicamente 95-100
- Rango absoluto: 85-100

**Mythology (MANDATORY)**:
Valores comunes:
- Chinese, Biblical, Japanese, British, Serbian
- Greek, Norse, Hindu, Buddhist
- Egyptian, Celtic, Aztec, Mayan (para expansión futura)

**Description**:
- Debe estar en español
- Entre 50-500 caracteres
- Describe brevemente al personaje

### 3. Agregar a OnModelCreating

Ubicar el método en `RagnarokDbContext.cs`:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Configuración del modelo
    modelBuilder.Entity<Character>(entity =>
    {
        // ... configuración existente
    });

    // Datos seed
    modelBuilder.Entity<Character>().HasData(
        // ... personajes existentes (IDs 1-16)
        
        // AGREGAR NUEVO PERSONAJE AQUÍ:
        new Character
        {
            Id = 17,  // Próximo ID secuencial
            Name = "[Nombre]",
            Side = "[Human|God]",
            Mythology = "[Mitología]",
            Title = "[Título]",
            Round = [número o null],
            Description = "[Descripción en español]",
            PowerLevel = [85-100],
            IsWinner = [true|false],
            WeaponOrAbility = "[Arma o Habilidad]"
        }
    );
}
```

### 4. Generar Migración

Después de agregar el seed data:

```bash
cd src/minimal-api
dotnet ef migrations add AddCharacter[NombrePersonaje]
```

Ejemplos:
- `dotnet ef migrations add AddCharacterBuddha`
- `dotnet ef migrations add AddCharacterQinShiHuang`
- `dotnet ef migrations add AddCharacterHades`

### 5. Aplicar Migración

```bash
dotnet ef database update
```

### 6. Verificar

**Opción 1: Query directo**
```csharp
var character = await db.Characters.FindAsync(17);
Console.WriteLine($"Added: {character.Name}");
```

**Opción 2: HTTP Request**
```http
GET http://localhost:5148/api/characters/17
```

## Plantilla de Código

```csharp
new Character
{
    Id = [PRÓXIMO_ID],
    Name = "[Nombre del Personaje]",
    Side = "[Human o God]",  // Case-sensitive!
    Mythology = "[Mitología]",
    Title = "[Título o Apodo]",
    Round = [null o número],
    Description = "[Descripción completa en español]",
    PowerLevel = [85-100],
    IsWinner = [true o false],
    WeaponOrAbility = "[Arma o Habilidad Distintiva]"
}
```

## Ejemplos Completos

### Ejemplo 1: Personaje Humano Ganador

```csharp
new Character
{
    Id = 17,
    Name = "Buddha",
    Side = "Human",
    Mythology = "Buddhist",
    Title = "The Enlightened One",
    Round = 6,
    Description = "El iluminado que traicionó a los dioses para proteger a la humanidad. Antiguo dios que se unió al bando humano.",
    PowerLevel = 96,
    IsWinner = true,
    WeaponOrAbility = "Future Vision"
},
```

### Ejemplo 2: Dios sin Batalla Asignada

```csharp
new Character
{
    Id = 18,
    Name = "Hades",
    Side = "God",
    Mythology = "Greek",
    Title = "King of the Underworld",
    Round = null,  // No ha peleado aún
    Description = "Rey del inframundo y hermano mayor de Zeus y Poseidón. El dios griego más temido.",
    PowerLevel = 98,
    IsWinner = false,
    WeaponOrAbility = "Ichor: Elden"
},
```

### Ejemplo 3: Humano Perdedor

```csharp
new Character
{
    Id = 19,
    Name = "Qin Shi Huang",
    Side = "Human",
    Mythology = "Chinese",
    Title = "The First Emperor of China",
    Round = 7,
    Description = "El primer emperador de China que unificó el país. Rey que alcanzó la inmortalidad en vida.",
    PowerLevel = 94,
    IsWinner = false,
    WeaponOrAbility = "Chi You Armor"
},
```

### Ejemplo 4: Valquiria (Soporte)

```csharp
new Character
{
    Id = 20,
    Name = "Hlökk",
    Side = "Human",
    Mythology = "Norse",
    Title = "Fourth Sister Valkyrie",
    Round = null,
    Description = "La cuarta hermana valquiria de la familia de Brunhilde. Experta en combate cuerpo a cuerpo.",
    PowerLevel = 75,  // Valquirias pueden estar por debajo de 85
    IsWinner = false,
    WeaponOrAbility = "Volund Transformation"
},
```

## Guías por Mitología

### Chinese (China)
Personajes: Lu Bu, Qin Shi Huang
- Énfasis en artes marciales y estrategia
- PowerLevel humans: 90-95

### Greek (Griega)
Personajes: Zeus, Poseidon, Heracles, Apollo, Leonidas
- Mitología más representada
- PowerLevel gods: 95-100
- PowerLevel humans: 90-95

### Norse (Nórdica)
Personajes: Thor, Brunhilde, Göll, (Odin, Loki)
- Dioses guerreros poderosos
- Valquirias como soporte
- PowerLevel gods: 98-100

### Hindu (Hindú)
Personajes: Shiva
- Dioses de múltiples brazos/formas
- PowerLevel: 98-100

### Japanese (Japonesa)
Personajes: Kojiro Sasaki, Raiden
- Énfasis en disciplina y técnica
- PowerLevel humans: 90-95

### Biblical (Bíblica)
Personajes: Adam, Beelzebub
- Seres primordiales
- PowerLevel: 95-100

### Buddhist (Budista)
Personajes: Buddha
- Ex-dioses que se unen a humanos
- PowerLevel: 95-98

## Convenciones de Escritura

### Nombres
- Usar nombre completo o más conocido
- Mantener ortografía original

### Titles
- En inglés
- Descriptivo del rol o característica

### Descriptions
- **SIEMPRE en español**
- Entre 50-200 caracteres
- Incluir contexto histórico/mitológico relevante

### WeaponOrAbility
- Nombre de arma o técnica característica
- En inglés o idioma original
- Ejemplos: "Mjölnir", "Tsubame Gaeshi", "Eyes of the Lord"

## Validation Checklist

Antes de generar la migración:

- [ ] ID es el siguiente en la secuencia
- [ ] Side es exactamente "Human" o "God"
- [ ] PowerLevel está entre 85-100
- [ ] PowerLevel es apropiado para el Side (humans <98, gods >94)
- [ ] Mythology es válida y consistente
- [ ] Description está en español
- [ ] Name es único (no duplicado)
- [ ] Todos los campos requeridos están presentes

## Errores Comunes a Evitar

❌ **ID duplicado**:
```csharp
Id = 1  // Ya existe
```

❌ **Side incorrecto**:
```csharp
Side = "human"  // Debe ser "Human"
Side = "Demon"  // No válido
```

❌ **PowerLevel fuera de rango**:
```csharp
PowerLevel = 120  // Máximo es 100
PowerLevel = 50   // Mínimo es 85 (excepto Valquirias soporte)
```

❌ **Description en inglés**:
```csharp
Description = "The strongest warrior"  // Debe estar en español
```

❌ **Mythology incorrecta**:
```csharp
Mythology = "greece"   // Debe ser "Greek"
Mythology = "Norse mythology"  // Solo "Norse"
```

## Workflow Completo Ejemplo

**User input:**
> "Agrega a Hades, dios griego del inframundo, que peleará en la ronda 7 contra Qin Shi Huang"

**Step 1: Validar datos**
- Name: Hades ✅
- Side: God ✅
- Mythology: Greek ✅
- Round: 7 ✅
- PowerLevel: 98 (appropriate for god) ✅

**Step 2: Agregar código**
```csharp
new Character
{
    Id = 18,
    Name = "Hades",
    Side = "God",
    Mythology = "Greek",
    Title = "King of the Underworld",
    Round = 7,
    Description = "Rey del inframundo y hermano mayor de Zeus y Poseidón. El dios más temido del Olimpo.",
    PowerLevel = 98,
    IsWinner = false,  // Asumiendo que aún no se determina
    WeaponOrAbility = "Ichor: Elden"
},
```

**Step 3: Migración**
```bash
cd src/minimal-api
dotnet ef migrations add AddCharacterHades
dotnet ef database update
```

**Step 4: Verificar**
```http
GET http://localhost:5148/api/characters/18
```

## Notas Finales

- Mantener consistencia con personajes existentes
- Respetar la lore del manga/anime Record of Ragnarok
- PowerLevel debe ser balanceado con otros personajes
- Valquirias pueden tener PowerLevel <85 (son soporte, no combatientes principales)
- Round puede ser null si el personaje no ha sido asignado a batalla
