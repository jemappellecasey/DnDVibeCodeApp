namespace DnDAPI.Models;

public class Feat
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Prerequisite { get; set; }
    public string? Benefit { get; set; }
    public bool IsRepeatable { get; set; }

    public ICollection<FeatPrerequisite> Prerequisites { get; set; } = new List<FeatPrerequisite>();
}

public class FeatPrerequisite
{
    public int Id { get; set; }
    public int FeatId { get; set; }
    public Feat Feat { get; set; } = null!;
    public string PrerequisiteType { get; set; } = string.Empty;
    public string? Value { get; set; }
}
