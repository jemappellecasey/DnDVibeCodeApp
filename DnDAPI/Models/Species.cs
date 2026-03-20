namespace DnDAPI.Models;

public class Species
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CreatureType { get; set; } = string.Empty;
    public int? SizeId { get; set; }
    public CreatureSize? Size { get; set; }
    public int? LandSpeed { get; set; }
    public int? SeaSpeed { get; set; }
    public int? AirSpeed { get; set; }
    public int? ClimbSpeed { get; set; }

    public ICollection<SpeciesTrait> Traits { get; set; } = new List<SpeciesTrait>();
}

public class SpeciesTrait
{
    public int Id { get; set; }
    public int SpeciesId { get; set; }
    public Species Species { get; set; } = null!;
    public string TraitName { get; set; } = string.Empty;
}
