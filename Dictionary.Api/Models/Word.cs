namespace Dictionary.Api.Models;

public class Word
{
        public int Id { get; set; }
        public string WordText { get; set; } = null!;
        public string? Phonetic { get; set; }
        public string Meaning { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}