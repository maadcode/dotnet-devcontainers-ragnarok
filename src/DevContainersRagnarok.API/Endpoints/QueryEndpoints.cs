using Microsoft.EntityFrameworkCore;
using DevContainersRagnarok.API.Data;
using DevContainersRagnarok.API.Models;

namespace DevContainersRagnarok.API.Endpoints
{
    public static class QueryEndpoints
    {
        public static void MapQueryEndpoints(this WebApplication app)
        {
            // GET: Obtener personajes por bando (Human o God)
            app.MapGet("/api/characters/side/{side}", async (string side, RagnarokDbContext db) =>
            {
                List<Character> characters = await db.Characters
                    .Where(c => c.Side.Equals(side, StringComparison.CurrentCultureIgnoreCase))
                    .ToListAsync();
                return characters.Count != 0 ? Results.Ok(characters) : Results.NotFound();
            })
            .WithName("GetCharactersBySide")
            .WithTags("Consultas");

            // GET: Obtener personajes por mitología
            app.MapGet("/api/characters/mythology/{mythology}", async (string mythology, RagnarokDbContext db) =>
            {
                List<Character> characters = await db.Characters
                    .Where(c => c.Mythology.Equals(mythology, StringComparison.CurrentCultureIgnoreCase))
                    .ToListAsync();
                return characters.Count != 0 ? Results.Ok(characters) : Results.NotFound();
            })
            .WithName("GetCharactersByMythology")
            .WithTags("Consultas");

            // GET: Obtener personajes por ronda
            app.MapGet("/api/characters/round/{round}", async (int round, RagnarokDbContext db) =>
            {
                List<Character> characters = await db.Characters
                    .Where(c => c.Round == round)
                    .ToListAsync();
                return characters.Count != 0 ? Results.Ok(characters) : Results.NotFound();
            })
            .WithName("GetCharactersByRound")
            .WithTags("Consultas");

            // GET: Obtener ganadores
            app.MapGet("/api/characters/winners", async (RagnarokDbContext db) =>
            {
                List<Character> winners = await db.Characters
                    .Where(c => c.IsWinner)
                    .ToListAsync();
                return Results.Ok(winners);
            })
            .WithName("GetWinners")
            .WithTags("Consultas");

            // GET: Obtener personajes por nivel de poder mínimo
            app.MapGet("/api/characters/power/{minPower}", async (int minPower, RagnarokDbContext db) =>
            {
                List<Character> characters = await db.Characters
                    .Where(c => c.PowerLevel >= minPower)
                    .OrderByDescending(c => c.PowerLevel)
                    .ToListAsync();
                return Results.Ok(characters);
            })
            .WithName("GetCharactersByPowerLevel")
            .WithTags("Consultas");

            // GET: Buscar personajes por nombre
            app.MapGet("/api/characters/search/{name}", async (string name, RagnarokDbContext db) =>
            {
                List<Character> characters = await db.Characters
                    .Where(c => c.Name.ToLower(System.Globalization.CultureInfo.CurrentCulture).Contains(name.ToLower(System.Globalization.CultureInfo.CurrentCulture)))
                    .ToListAsync();
                return characters.Count != 0 ? Results.Ok(characters) : Results.NotFound();
            })
            .WithName("SearchCharactersByName")
            .WithTags("Consultas");

            // GET: Obtener estadísticas del Ragnarok
            app.MapGet("/api/statistics", async (RagnarokDbContext db) =>
            {
                var totalCharacters = await db.Characters.CountAsync();
                var humans = await db.Characters.CountAsync(c => c.Side == "Human");
                var gods = await db.Characters.CountAsync(c => c.Side == "God");
                var humanWins = await db.Characters.CountAsync(c => c.Side == "Human" && c.IsWinner);
                var godWins = await db.Characters.CountAsync(c => c.Side == "God" && c.IsWinner);
                var avgPowerLevel = await db.Characters.AverageAsync(c => c.PowerLevel);

                var statistics = new
                {
                    TotalCharacters = totalCharacters,
                    Humans = humans,
                    Gods = gods,
                    HumanWins = humanWins,
                    GodWins = godWins,
                    AveragePowerLevel = Math.Round(avgPowerLevel, 2),
                    CurrentScore = $"Humans: {humanWins} - Gods: {godWins}"
                };

                return Results.Ok(statistics);
            })
            .WithName("GetStatistics")
            .WithTags("Consultas");

            // GET: Obtener todas las mitologías disponibles
            app.MapGet("/api/mythologies", async (RagnarokDbContext db) =>
            {
                List<string> mythologies = await db.Characters
                    .Select(c => c.Mythology)
                    .Distinct()
                    .OrderBy(m => m)
                    .ToListAsync();
                return Results.Ok(mythologies);
            })
            .WithName("GetMythologies")
            .WithTags("Consultas");
        }
    }
}
