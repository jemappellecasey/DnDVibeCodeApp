namespace DnDAPI.Models;

public class Character
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Core stats
    public int Level { get; set; }
    public int ProficiencyBonus { get; set; }
    public int MaxHP { get; set; }
    public int CurrentHP { get; set; }
    public int TempHP { get; set; }
    public int AC { get; set; }
    public int? SpellAttackBonus { get; set; }
    public int? SpellSaveDC { get; set; }

    // Ability scores
    public int? Strength { get; set; }
    public int? Dexterity { get; set; }
    public int? Constitution { get; set; }
    public int? Intelligence { get; set; }
    public int? Wisdom { get; set; }
    public int? Charisma { get; set; }

    // Save proficiencies
    public bool StrSaveProf { get; set; }
    public bool DexSaveProf { get; set; }
    public bool ConSaveProf { get; set; }
    public bool IntSaveProf { get; set; }
    public bool WisSaveProf { get; set; }
    public bool ChaSaveProf { get; set; }

    // References
    public int? SpeciesId { get; set; }
    public Species? Species { get; set; }
    public int? BackgroundId { get; set; }
    public CharacterBackground? Background { get; set; }
    public int? AlignmentId { get; set; }
    public Alignment? Alignment { get; set; }

    // Junction tables
    public ICollection<CharacterClassLevel> ClassLevels { get; set; } = new List<CharacterClassLevel>();
    public ICollection<CharacterSkillProficiency> SkillProficiencies { get; set; } = new List<CharacterSkillProficiency>();
    public ICollection<CharacterToolProficiency> ToolProficiencies { get; set; } = new List<CharacterToolProficiency>();
    public ICollection<CharacterLanguageProficiency> LanguageProficiencies { get; set; } = new List<CharacterLanguageProficiency>();
    public ICollection<CharacterWeaponProficiency> WeaponProficiencies { get; set; } = new List<CharacterWeaponProficiency>();
    public ICollection<CharacterFeat> Feats { get; set; } = new List<CharacterFeat>();
    public ICollection<CharacterItem> Items { get; set; } = new List<CharacterItem>();
}

public class CharacterClassLevel
{
    public int Id { get; set; }
    public int CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public int Level { get; set; }
}

public class CharacterSkillProficiency
{
    public int Id { get; set; }
    public int CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
}

public class CharacterToolProficiency
{
    public int Id { get; set; }
    public int CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public string ToolName { get; set; } = string.Empty;
}

public class CharacterLanguageProficiency
{
    public int Id { get; set; }
    public int CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public int LanguageId { get; set; }
    public Language Language { get; set; } = null!;
}

public class CharacterWeaponProficiency
{
    public int Id { get; set; }
    public int CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public string WeaponCategory { get; set; } = string.Empty;
}

public class CharacterFeat
{
    public int Id { get; set; }
    public int CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public int FeatId { get; set; }
    public Feat Feat { get; set; } = null!;
}

public class CharacterItem
{
    public int Id { get; set; }
    public int CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public int Quantity { get; set; } = 1;
}
