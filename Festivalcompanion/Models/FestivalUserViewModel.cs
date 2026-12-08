namespace Festivalcompanion.Models;

public class FestivalUserViewModel
{
    public IEnumerable<FestivalUser> FestivalUsers { get; set; } = new List<FestivalUser>();
    public IEnumerable<Festival> Festivals { get; set; } = new List<Festival>();
    public IEnumerable<Wallet> Wallet { get; set; } = new List<Wallet>();
}