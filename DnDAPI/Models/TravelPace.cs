namespace DnDAPI.Models;

public class TravelPace
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int FeetPerMinute { get; set; }
    public int MilesPerHour { get; set; }
    public int MilesPerDay { get; set; }
    public string Description { get; set; } = string.Empty;
}
