namespace Festivalcompanion.Models;

public class FestivalUser
{
    public int Id { get; set; }
    public int FestivalId { get; set; }
    public Festival Festival { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    
}