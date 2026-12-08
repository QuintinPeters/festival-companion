namespace Festivalcompanion.Models;

public class Festival
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string FestivalImage { get; set; } = null!;
    
    public ICollection<FestivalUser> FestivalUsers { get; set; } = new List<FestivalUser>();

}