namespace Festivalcompanion.Models;

public class Quest
{
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Reward { get; set; }
        public string Color { get; set; } = "blue";
}