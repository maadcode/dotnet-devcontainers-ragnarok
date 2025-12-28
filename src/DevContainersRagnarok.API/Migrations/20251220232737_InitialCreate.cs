using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DevContainersRagnarok.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Characters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Side = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Mythology = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Round = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PowerLevel = table.Column<int>(type: "int", nullable: false),
                    IsWinner = table.Column<bool>(type: "bit", nullable: false),
                    WeaponOrAbility = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Characters", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: ["Id", "Description", "IsWinner", "Mythology", "Name", "PowerLevel", "Round", "Side", "Title", "WeaponOrAbility"],
                values: new object[,]
                {
                    { 1, "El guerrero más fuerte de los Tres Reinos", false, "Chinese", "Lu Bu", 95, 1, "Human", "The Flying General", "Sky Piercer" },
                    { 2, "El primer humano creado a imagen de Dios", false, "Biblical", "Adam", 98, 2, "Human", "The Father of Humanity", "Eyes of the Lord" },
                    { 3, "El espadachín que alcanzó la perfección a través de la derrota", true, "Japanese", "Kojiro Sasaki", 92, 3, "Human", "History's Greatest Loser", "Tsubame Gaeshi" },
                    { 4, "El asesino en serie más infame de Londres", true, "British", "Jack the Ripper", 85, 4, "Human", "The Infamous Serial Killer", "Dear God" },
                    { 5, "El luchador de sumo más fuerte de la historia", false, "Japanese", "Raiden Tameemon", 94, 5, "Human", "The Peerless Rikishi", "Yatagarasu" },
                    { 6, "El genio de la electricidad", true, "Serbian", "Nikola Tesla", 90, 8, "Human", "The Man Who Gave Light to the World", "Super Automaton β" },
                    { 7, "El rey espartano que lideró a los 300", true, "Greek", "Leonidas", 93, 9, "Human", "King of Sparta", "Phalanx Lambda" },
                    { 8, "El dios del trueno más poderoso de Asgard", true, "Norse", "Thor", 99, 1, "God", "God of Thunder", "Mjölnir" },
                    { 9, "El rey de los dioses griegos", true, "Greek", "Zeus", 100, 2, "God", "The Godfather of Cosmos", "Adamas" },
                    { 10, "El dios tirano de los mares", false, "Greek", "Poseidon", 97, 3, "God", "God of the Sea", "Amphitrite" },
                    { 11, "El héroe que se convirtió en dios", false, "Greek", "Heracles", 93, 4, "God", "The God of Fortitude", "Twelve Labors" },
                    { 12, "El dios supremo de la destrucción y la creación", true, "Hindu", "Shiva", 98, 5, "God", "The God of Destruction", "Tandava Karma" },
                    { 13, "El demonio científico", false, "Biblical", "Beelzebub", 96, 8, "God", "Lord of the Flies", "Chaos" },
                    { 14, "El dios más hermoso del Olimpo", false, "Greek", "Apollo", 95, 9, "God", "God of the Sun", "Divine Bow" },
                    { 15, "La valquiria mayor que organiza el Ragnarok", false, "Norse", "Brunhilde", 88, null, "Human", "Eldest Valkyrie", "Volund" },
                    { 16, "La hermana menor de Brunhilde", false, "Norse", "Göll", 70, null, "Human", "Youngest Valkyrie", "Support" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Characters");
        }
    }
}
