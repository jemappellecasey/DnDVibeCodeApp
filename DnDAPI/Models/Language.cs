namespace DnDAPI.Models;

public class Language
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Rarity { get; set; } = string.Empty;
    public decimal? D12Weight { get; set; }
}
