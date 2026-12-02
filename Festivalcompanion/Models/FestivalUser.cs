namespace Festivalcompanion.Models;

public class FestivalUser
{
    public int Id { get; set; }
    public int FestivalId { get; set; }
    public required Festival Festival { get; set; }
    public int UserId { get; set; }
    public required User User { get; set; }
}