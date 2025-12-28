---
applyTo: '**/Data/*DbContext.cs, **/Models/*.cs, **/Migrations/*.cs'
---

# Entity Configuration - Ragnarok API

## Model Definition

### Use Required Keyword
For non-nullable reference types, use `required` keyword:

```csharp
public class Character
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Side { get; set; }
    public required string Mythology { get; set; }
    
    // Optional fields don't use 'required'
    public string? Title { get; set; }
    public string? Description { get; set; }
}
```

### Nullable vs Required
- **Required** (`required string`): Must be provided, cannot be null
- **Optional** (`string?`): Can be null or omitted
- **Non-nullable** (`string`): Should have value but without compile-time check

## Fluent API Configuration (MANDATORY)

All entity configuration MUST be done in `OnModelCreating` using Fluent API, NOT data annotations.

❌ **Don't use Data Annotations**:
```csharp
public class Character
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }  // ❌ Wrong approach
}
```

✅ **Use Fluent API**:
```csharp
public class Character
{
    public int Id { get; set; }
    public required string Name { get; set; }  // ✅ Correct
}

// In DbContext OnModelCreating:
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Character>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
    });
}
```

## DbContext Pattern

### Use Primary Constructor
Use C# 12 primary constructor syntax:

```csharp
public class RagnarokDbContext(DbContextOptions<RagnarokDbContext> options) 
    : DbContext(options)
{
    public DbSet<Character> Characters { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Configuration here
    }
}
```

❌ **Don't use traditional constructor**:
```csharp
public class RagnarokDbContext : DbContext
{
    public RagnarokDbContext(DbContextOptions<RagnarokDbContext> options) 
        : base(options)
    {
    }
}
```

## Field Constraints - Ragnarok Specific

### Side Property
MUST be exactly "Human" or "God" (case-sensitive):

```csharp
entity.Property(e => e.Side)
    .IsRequired()
    .HasMaxLength(50);
```

**Valid values**:
- ✅ `"Human"`
- ✅ `"God"`
- ❌ `"human"`, `"god"`, `"Demon"`, `"Valkyrie"`, etc.

### PowerLevel Property
MUST be in range 85-100:
- Humans: typically 85-98
- Gods: typically 95-100

```csharp
entity.Property(e => e.PowerLevel)
    .IsRequired();
    
// Consider adding check constraint in future:
// entity.HasCheckConstraint("CK_PowerLevel", "[PowerLevel] >= 85 AND [PowerLevel] <= 100");
```

### String Length Constraints
Apply consistent max lengths:

```csharp
modelBuilder.Entity<Character>(entity =>
{
    entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
    entity.Property(e => e.Side).IsRequired().HasMaxLength(50);
    entity.Property(e => e.Mythology).IsRequired().HasMaxLength(50);
    entity.Property(e => e.Title).HasMaxLength(200);
    entity.Property(e => e.Description).HasMaxLength(500);
    entity.Property(e => e.WeaponOrAbility).HasMaxLength(200);
});
```

## Seed Data

### ID Sequencing
Continue existing ID sequence (current max: 16+):

```csharp
modelBuilder.Entity<Character>().HasData(
    new Character
    {
        Id = 17,  // ✅ Next sequential ID
        Name = "Buddha",
        Side = "Human",
        // ...
    }
);
```

❌ **Don't**:
```csharp
new Character
{
    Id = 1,  // ❌ Conflicts with existing seed data
    // ...
}
```

### Seed Data Conventions

1. **Spanish Descriptions**: Use Spanish for descriptions
   ```csharp
   Description = "El iluminado que traicionó a los dioses"  // ✅
   Description = "The enlightened one who betrayed the gods"  // ❌
   ```

2. **Case-Sensitive Side**: Exactly "Human" or "God"
   ```csharp
   Side = "Human"  // ✅
   Side = "human"  // ❌
   ```

3. **PowerLevel Ranges**: Respect character type ranges
   ```csharp
   // Human characters
   PowerLevel = 95  // ✅ High for human
   PowerLevel = 100 // ❌ Too high for typical human
   
   // God characters
   PowerLevel = 99  // ✅ Appropriate for god
   PowerLevel = 85  // ❌ Too low for god
   ```

4. **Complete Data**: Provide all required fields
   ```csharp
   new Character
   {
       Id = 17,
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
   ```

### Mythologies Available
Valid mythology values (expand as needed):
- Chinese
- Biblical
- Japanese
- British
- Serbian
- Greek
- Norse
- Hindu
- Buddhist
- Egyptian (future)
- Celtic (future)

## Migrations

### Naming Convention
Use descriptive PascalCase names:
- ✅ `InitialCreate`
- ✅ `AddWeaponProperty`
- ✅ `UpdateCharacterConstraints`
- ❌ `Migration1`
- ❌ `update_db`

### Creating Migrations
Always run from project directory:
```bash
cd src/minimal-api
dotnet ef migrations add MigrationName
```

### Applying Migrations
```bash
dotnet ef database update
```

### Reverting Migrations
```bash
# Remove last migration (if not applied)
dotnet ef migrations remove

# Revert to specific migration
dotnet ef database update PreviousMigrationName
```

## Connection Strings

### Development (Local SQL Server)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RagnarokDB;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

### Development (Docker Container)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=db;Database=RagnarokDB;User Id=sa;Password=YourPassword123;TrustServerCertificate=true;"
  }
}
```

Keep sensitive connection strings in `appsettings.Development.json` (gitignored).

## Complete Entity Configuration Example

```csharp
public class RagnarokDbContext(DbContextOptions<RagnarokDbContext> options) 
    : DbContext(options)
{
    public DbSet<Character> Characters { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration
        modelBuilder.Entity<Character>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Side).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Mythology).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.WeaponOrAbility).HasMaxLength(200);
            
            // Future: Add check constraints
            // entity.HasCheckConstraint("CK_Side", "[Side] IN ('Human', 'God')");
            // entity.HasCheckConstraint("CK_PowerLevel", "[PowerLevel] >= 85 AND [PowerLevel] <= 100");
        });

        // Seed data
        modelBuilder.Entity<Character>().HasData(
            new Character
            {
                Id = 1,
                Name = "Lu Bu",
                Side = "Human",
                Mythology = "Chinese",
                Title = "The Flying General",
                Round = 1,
                Description = "El guerrero más fuerte de los Tres Reinos",
                PowerLevel = 95,
                IsWinner = false,
                WeaponOrAbility = "Sky Piercer"
            },
            // ... more seed data
        );
    }
}
```

## Common Mistakes to Avoid

❌ **Using data annotations for configuration**:
```csharp
[Required, MaxLength(100)]
public string Name { get; set; }  // Use Fluent API instead
```

❌ **Inconsistent Side casing**:
```csharp
Side = "human"  // Must be "Human"
```

❌ **PowerLevel out of range**:
```csharp
PowerLevel = 120  // Max is 100
PowerLevel = 50   // Min is 85
```

❌ **Non-sequential seed IDs**:
```csharp
Id = 100  // Should continue from last (16, 17, 18...)
```

❌ **Missing required fields in seed data**:
```csharp
new Character { Id = 17, Name = "Test" }  // Missing Side, Mythology, etc.
```

❌ **Traditional constructor instead of primary**:
```csharp
public RagnarokDbContext(DbContextOptions<RagnarokDbContext> options) : base(options) { }
// Use primary constructor instead
```

## Validation Best Practices

While Fluent API defines database constraints, consider adding validation:

### Option 1: FluentValidation (Recommended)
```csharp
public class CharacterValidator : AbstractValidator<Character>
{
    public CharacterValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Side).Must(s => s == "Human" || s == "God");
        RuleFor(x => x.PowerLevel).InclusiveBetween(85, 100);
    }
}
```

### Option 2: Manual Validation in Endpoint
```csharp
app.MapPost("/api/characters", async (Character character, RagnarokDbContext db) =>
{
    if (character.Side != "Human" && character.Side != "God")
        return Results.BadRequest(new { error = "Side must be 'Human' or 'God'" });
    
    if (character.PowerLevel < 85 || character.PowerLevel > 100)
        return Results.BadRequest(new { error = "PowerLevel must be between 85 and 100" });
    
    db.Characters.Add(character);
    await db.SaveChangesAsync();
    return Results.Created($"/api/characters/{character.Id}", character);
});
```
