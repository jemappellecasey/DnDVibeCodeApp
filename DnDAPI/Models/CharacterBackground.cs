namespace DnDAPI.Models;

public class CharacterBackground
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? FeatId { get; set; }
    public Feat? Feat { get; set; }
    public string? AbilityScoreImprovement { get; set; }
    public string? Equipment { get; set; }

    public ICollection<BackgroundSkillProficiency> SkillProficiencies { get; set; } = new List<BackgroundSkillProficiency>();
    public ICollection<BackgroundToolProficiency> ToolProficiencies { get; set; } = new List<BackgroundToolProficiency>();
}

public class BackgroundSkillProficiency
{
    public int Id { get; set; }
    public int BackgroundId { get; set; }
    public CharacterBackground Background { get; set; } = null!;
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
}

public class BackgroundToolProficiency
{
    public int Id { get; set; }
    public int BackgroundId { get; set; }
    public CharacterBackground Background { get; set; } = null!;
    public string ToolName { get; set; } = string.Empty;
}
