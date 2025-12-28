namespace DevContainersRagnarok.API.Models
{
    public class Character
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Side { get; set; } // "Human" o "God"
        public required string Mythology { get; set; } // Norse, Greek, Japanese, etc.
        public string? Title { get; set; }
        public int? Round { get; set; } // Ronda en la que pelea
        public string? Description { get; set; }
        public int PowerLevel { get; set; }
        public bool IsWinner { get; set; }
        public string? WeaponOrAbility { get; set; }
    }
}
