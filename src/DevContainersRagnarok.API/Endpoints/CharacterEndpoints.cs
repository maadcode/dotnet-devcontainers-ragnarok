using Microsoft.EntityFrameworkCore;
using DevContainersRagnarok.API.Data;
using DevContainersRagnarok.API.Models;

namespace DevContainersRagnarok.API.Endpoints
{
    public static class CharacterEndpoints
    {
        public static void MapCharacterEndpoints(this WebApplication app)
        {
            // GET: Obtener todos los personajes
            app.MapGet("/api/characters", async (RagnarokDbContext db) =>
            {
                return await db.Characters.ToListAsync();
            })
            .WithName("GetAllCharacters")
            .WithTags("CRUD");

            // GET: Obtener un personaje por ID
            app.MapGet("/api/characters/{id}", async (int id, RagnarokDbContext db) =>
            {
                Character? character = await db.Characters.FindAsync(id);
                return character is not null ? Results.Ok(character) : Results.NotFound();
            })
            .WithName("GetCharacterById")
            .WithTags("CRUD");

            // POST: Crear un nuevo personaje
            app.MapPost("/api/characters", async (Character character, RagnarokDbContext db) =>
            {
                db.Characters.Add(character);
                await db.SaveChangesAsync();
                return Results.Created($"/api/characters/{character.Id}", character);
            })
            .WithName("CreateCharacter")
            .WithTags("CRUD");

            // PUT: Actualizar un personaje existente
            app.MapPut("/api/characters/{id}", async (int id, Character updatedCharacter, RagnarokDbContext db) =>
            {
                Character? character = await db.Characters.FindAsync(id);
                if (character is null)
                {
                    return Results.NotFound();
                }

                character.Name = updatedCharacter.Name;
                character.Side = updatedCharacter.Side;
                character.Mythology = updatedCharacter.Mythology;
                character.Title = updatedCharacter.Title;
                character.Round = updatedCharacter.Round;
                character.Description = updatedCharacter.Description;
                character.PowerLevel = updatedCharacter.PowerLevel;
                character.IsWinner = updatedCharacter.IsWinner;
                character.WeaponOrAbility = updatedCharacter.WeaponOrAbility;

                await db.SaveChangesAsync();
                return Results.Ok(character);
            })
            .WithName("UpdateCharacter")
            .WithTags("CRUD");

            // DELETE: Eliminar un personaje
            app.MapDelete("/api/characters/{id}", async (int id, RagnarokDbContext db) =>
            {
                Character? character = await db.Characters.FindAsync(id);
                if (character is null)
                {
                    return Results.NotFound();
                }

                db.Characters.Remove(character);
                await db.SaveChangesAsync();
                return Results.NoContent();
            })
            .WithName("DeleteCharacter")
            .WithTags("CRUD");
        }
    }
}
