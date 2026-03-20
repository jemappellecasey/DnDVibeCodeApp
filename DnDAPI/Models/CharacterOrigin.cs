namespace DnDAPI.Models;

public class CharacterOrigin
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<OriginBackground> Backgrounds { get; set; } = new List<OriginBackground>();
    public ICollection<OriginSpecies> Species { get; set; } = new List<OriginSpecies>();
    public ICollection<OriginLanguage> Languages { get; set; } = new List<OriginLanguage>();
}

public class OriginBackground
{
    public int Id { get; set; }
    public int OriginId { get; set; }
    public CharacterOrigin Origin { get; set; } = null!;
    public int BackgroundId { get; set; }
    public CharacterBackground Background { get; set; } = null!;
}

public class OriginSpecies
{
    public int Id { get; set; }
    public int OriginId { get; set; }
    public CharacterOrigin Origin { get; set; } = null!;
    public int SpeciesId { get; set; }
    public Species Species { get; set; } = null!;
}

public class OriginLanguage
{
    public int Id { get; set; }
    public int OriginId { get; set; }
    public CharacterOrigin Origin { get; set; } = null!;
    public int LanguageId { get; set; }
    public Language Language { get; set; } = null!;
}
