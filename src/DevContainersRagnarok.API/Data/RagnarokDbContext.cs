using Microsoft.EntityFrameworkCore;
using DevContainersRagnarok.API.Models;

namespace DevContainersRagnarok.API.Data
{
    public class RagnarokDbContext(DbContextOptions<RagnarokDbContext> options) : DbContext(options)
    {
        public DbSet<Character> Characters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración del modelo
            modelBuilder.Entity<Character>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Side).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Mythology).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Title).HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.WeaponOrAbility).HasMaxLength(200);
            });

            // Datos seed
            modelBuilder.Entity<Character>().HasData(
                // Humanos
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
                new Character
                {
                    Id = 2,
                    Name = "Adam",
                    Side = "Human",
                    Mythology = "Biblical",
                    Title = "The Father of Humanity",
                    Round = 2,
                    Description = "El primer humano creado a imagen de Dios",
                    PowerLevel = 98,
                    IsWinner = false,
                    WeaponOrAbility = "Eyes of the Lord"
                },
                new Character
                {
                    Id = 3,
                    Name = "Kojiro Sasaki",
                    Side = "Human",
                    Mythology = "Japanese",
                    Title = "History's Greatest Loser",
                    Round = 3,
                    Description = "El espadachín que alcanzó la perfección a través de la derrota",
                    PowerLevel = 92,
                    IsWinner = true,
                    WeaponOrAbility = "Tsubame Gaeshi"
                },
                new Character
                {
                    Id = 4,
                    Name = "Jack the Ripper",
                    Side = "Human",
                    Mythology = "British",
                    Title = "The Infamous Serial Killer",
                    Round = 4,
                    Description = "El asesino en serie más infame de Londres",
                    PowerLevel = 85,
                    IsWinner = true,
                    WeaponOrAbility = "Dear God"
                },
                new Character
                {
                    Id = 5,
                    Name = "Raiden Tameemon",
                    Side = "Human",
                    Mythology = "Japanese",
                    Title = "The Peerless Rikishi",
                    Round = 5,
                    Description = "El luchador de sumo más fuerte de la historia",
                    PowerLevel = 94,
                    IsWinner = false,
                    WeaponOrAbility = "Yatagarasu"
                },
                new Character
                {
                    Id = 6,
                    Name = "Nikola Tesla",
                    Side = "Human",
                    Mythology = "Serbian",
                    Title = "The Man Who Gave Light to the World",
                    Round = 8,
                    Description = "El genio de la electricidad",
                    PowerLevel = 90,
                    IsWinner = true,
                    WeaponOrAbility = "Super Automaton β"
                },
                new Character
                {
                    Id = 7,
                    Name = "Leonidas",
                    Side = "Human",
                    Mythology = "Greek",
                    Title = "King of Sparta",
                    Round = 9,
                    Description = "El rey espartano que lideró a los 300",
                    PowerLevel = 93,
                    IsWinner = true,
                    WeaponOrAbility = "Phalanx Lambda"
                },
                // Dioses
                new Character
                {
                    Id = 8,
                    Name = "Thor",
                    Side = "God",
                    Mythology = "Norse",
                    Title = "God of Thunder",
                    Round = 1,
                    Description = "El dios del trueno más poderoso de Asgard",
                    PowerLevel = 99,
                    IsWinner = true,
                    WeaponOrAbility = "Mjölnir"
                },
                new Character
                {
                    Id = 9,
                    Name = "Zeus",
                    Side = "God",
                    Mythology = "Greek",
                    Title = "The Godfather of Cosmos",
                    Round = 2,
                    Description = "El rey de los dioses griegos",
                    PowerLevel = 100,
                    IsWinner = true,
                    WeaponOrAbility = "Adamas"
                },
                new Character
                {
                    Id = 10,
                    Name = "Poseidon",
                    Side = "God",
                    Mythology = "Greek",
                    Title = "God of the Sea",
                    Round = 3,
                    Description = "El dios tirano de los mares",
                    PowerLevel = 97,
                    IsWinner = false,
                    WeaponOrAbility = "Amphitrite"
                },
                new Character
                {
                    Id = 11,
                    Name = "Heracles",
                    Side = "God",
                    Mythology = "Greek",
                    Title = "The God of Fortitude",
                    Round = 4,
                    Description = "El héroe que se convirtió en dios",
                    PowerLevel = 93,
                    IsWinner = false,
                    WeaponOrAbility = "Twelve Labors"
                },
                new Character
                {
                    Id = 12,
                    Name = "Shiva",
                    Side = "God",
                    Mythology = "Hindu",
                    Title = "The God of Destruction",
                    Round = 5,
                    Description = "El dios supremo de la destrucción y la creación",
                    PowerLevel = 98,
                    IsWinner = true,
                    WeaponOrAbility = "Tandava Karma"
                },
                new Character
                {
                    Id = 13,
                    Name = "Beelzebub",
                    Side = "God",
                    Mythology = "Biblical",
                    Title = "Lord of the Flies",
                    Round = 8,
                    Description = "El demonio científico",
                    PowerLevel = 96,
                    IsWinner = false,
                    WeaponOrAbility = "Chaos"
                },
                new Character
                {
                    Id = 14,
                    Name = "Apollo",
                    Side = "God",
                    Mythology = "Greek",
                    Title = "God of the Sun",
                    Round = 9,
                    Description = "El dios más hermoso del Olimpo",
                    PowerLevel = 95,
                    IsWinner = false,
                    WeaponOrAbility = "Divine Bow"
                },
                // Valquirias
                new Character
                {
                    Id = 15,
                    Name = "Brunhilde",
                    Side = "Human",
                    Mythology = "Norse",
                    Title = "Eldest Valkyrie",
                    Round = null,
                    Description = "La valquiria mayor que organiza el Ragnarok",
                    PowerLevel = 88,
                    IsWinner = false,
                    WeaponOrAbility = "Volund"
                },
                new Character
                {
                    Id = 16,
                    Name = "Göll",
                    Side = "Human",
                    Mythology = "Norse",
                    Title = "Youngest Valkyrie",
                    Round = null,
                    Description = "La hermana menor de Brunhilde",
                    PowerLevel = 70,
                    IsWinner = false,
                    WeaponOrAbility = "Support"
                }
            );
        }
    }
}
