namespace Festivalcompanion.Models;

public class Wallet
{
    public int Id { get; set; }
    public float Balance { get; set; }
    public int FestivalUserId { get; set; }
    public FestivalUser FestivalUser { get; set; } = null!;
}