using Microsoft.EntityFrameworkCore;
using DnDAPI.Models;

namespace DnDAPI.Data;

public class DnDContext(DbContextOptions<DnDContext> options) : DbContext(options)
{
    public DbSet<Character> Characters { get; set; } = null!;
    public DbSet<Alignment> Alignments { get; set; } = null!;
    public DbSet<Condition> Conditions { get; set; } = null!;
    public DbSet<CreatureSize> CreatureSizes { get; set; } = null!;
    public DbSet<TravelPace> TravelPaces { get; set; } = null!;
    public DbSet<LightLevel> LightLevels { get; set; } = null!;
    public DbSet<CombatAction> Actions { get; set; } = null!;
    public DbSet<Skill> Skills { get; set; } = null!;
    public DbSet<Class> Classes { get; set; } = null!;
    public DbSet<DamageType> DamageTypes { get; set; } = null!;
    public DbSet<WeaponProperty> WeaponProperties { get; set; } = null!;
    public DbSet<WeaponMastery> WeaponMasteries { get; set; } = null!;
    public DbSet<Language> Languages { get; set; } = null!;
    public DbSet<CharacterAdvancement> CharacterAdvancements { get; set; } = null!;
    public DbSet<SpellSlotsFullCaster> SpellSlotsFullCasters { get; set; } = null!;
    public DbSet<Species> Species { get; set; } = null!;
    public DbSet<SpeciesTrait> SpeciesTraits { get; set; } = null!;
    public DbSet<CharacterBackground> CharacterBackgrounds { get; set; } = null!;
    public DbSet<BackgroundSkillProficiency> BackgroundSkillProficiencies { get; set; } = null!;
    public DbSet<BackgroundToolProficiency> BackgroundToolProficiencies { get; set; } = null!;
    public DbSet<CharacterOrigin> CharacterOrigins { get; set; } = null!;
    public DbSet<OriginBackground> OriginBackgrounds { get; set; } = null!;
    public DbSet<OriginSpecies> OriginSpecies { get; set; } = null!;
    public DbSet<OriginLanguage> OriginLanguages { get; set; } = null!;
    public DbSet<Feat> Feats { get; set; } = null!;
    public DbSet<FeatPrerequisite> FeatPrerequisites { get; set; } = null!;
    public DbSet<Item> Items { get; set; } = null!;
    public DbSet<ItemDamage> ItemDamages { get; set; } = null!;
    public DbSet<ItemWeaponProperty> ItemWeaponProperties { get; set; } = null!;
    public DbSet<ItemWeaponMastery> ItemWeaponMasteries { get; set; } = null!;
    public DbSet<CharacterClassLevel> CharacterClassLevels { get; set; } = null!;
    public DbSet<CharacterSkillProficiency> CharacterSkillProficiencies { get; set; } = null!;
    public DbSet<CharacterToolProficiency> CharacterToolProficiencies { get; set; } = null!;
    public DbSet<CharacterLanguageProficiency> CharacterLanguageProficiencies { get; set; } = null!;
    public DbSet<CharacterWeaponProficiency> CharacterWeaponProficiencies { get; set; } = null!;
    public DbSet<CharacterFeat> CharacterFeats { get; set; } = null!;
    public DbSet<CharacterItem> CharacterItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Phase 3: Character
        modelBuilder.Entity<Character>(e =>
        {
            e.ToTable("Characters");
            e.HasKey(c => c.Id);
            e.HasOne(c => c.Species).WithMany().HasForeignKey(c => c.SpeciesId);
            e.HasOne(c => c.Background).WithMany().HasForeignKey(c => c.BackgroundId);
            e.HasOne(c => c.Alignment).WithMany().HasForeignKey(c => c.AlignmentId);
            e.HasMany(c => c.ClassLevels).WithOne(cl => cl.Character).HasForeignKey(cl => cl.CharacterId);
            e.HasMany(c => c.SkillProficiencies).WithOne(s => s.Character).HasForeignKey(s => s.CharacterId);
            e.HasMany(c => c.ToolProficiencies).WithOne(t => t.Character).HasForeignKey(t => t.CharacterId);
            e.HasMany(c => c.LanguageProficiencies).WithOne(l => l.Character).HasForeignKey(l => l.CharacterId);
            e.HasMany(c => c.WeaponProficiencies).WithOne(w => w.Character).HasForeignKey(w => w.CharacterId);
            e.HasMany(c => c.Feats).WithOne(f => f.Character).HasForeignKey(f => f.CharacterId);
            e.HasMany(c => c.Items).WithOne(i => i.Character).HasForeignKey(i => i.CharacterId);
        });
        modelBuilder.Entity<CharacterClassLevel>(e =>
        {
            e.ToTable("CharacterClassLevels");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Class).WithMany().HasForeignKey(x => x.ClassId);
        });
        modelBuilder.Entity<CharacterSkillProficiency>(e =>
        {
            e.ToTable("CharacterSkillProficiencies");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId);
        });
        modelBuilder.Entity<CharacterToolProficiency>(e => { e.ToTable("CharacterToolProficiencies"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<CharacterLanguageProficiency>(e =>
        {
            e.ToTable("CharacterLanguageProficiencies");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Language).WithMany().HasForeignKey(x => x.LanguageId);
        });
        modelBuilder.Entity<CharacterWeaponProficiency>(e => { e.ToTable("CharacterWeaponProficiencies"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<CharacterFeat>(e =>
        {
            e.ToTable("CharacterFeats");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Feat).WithMany().HasForeignKey(x => x.FeatId);
        });
        modelBuilder.Entity<CharacterItem>(e =>
        {
            e.ToTable("CharacterItems");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Item).WithMany().HasForeignKey(x => x.ItemId);
        });

        modelBuilder.Entity<Alignment>(e => { e.ToTable("Alignments"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<Condition>(e => { e.ToTable("Conditions"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<CreatureSize>(e => { e.ToTable("CreatureSizes"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<TravelPace>(e => { e.ToTable("TravelPaces"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<LightLevel>(e => { e.ToTable("LightLevels"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<CombatAction>(e => { e.ToTable("Actions"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<Skill>(e => { e.ToTable("Skills"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<Class>(e => { e.ToTable("Classes"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<DamageType>(e => { e.ToTable("DamageTypes"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<WeaponProperty>(e => { e.ToTable("WeaponProperties"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<WeaponMastery>(e => { e.ToTable("WeaponMasteries"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<Language>(e => { e.ToTable("Languages"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<CharacterAdvancement>(e => { e.ToTable("CharacterAdvancements"); e.HasKey(x => x.Id); });
        modelBuilder.Entity<SpellSlotsFullCaster>(e => { e.ToTable("SpellSlotsFullCasters"); e.HasKey(x => x.Id); });

        // Phase 2: Species
        modelBuilder.Entity<Species>(e =>
        {
            e.ToTable("Species");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Size).WithMany().HasForeignKey(x => x.SizeId);
            e.HasMany(x => x.Traits).WithOne(t => t.Species).HasForeignKey(t => t.SpeciesId);
        });
        modelBuilder.Entity<SpeciesTrait>(e => { e.ToTable("SpeciesTraits"); e.HasKey(x => x.Id); });

        // Phase 2: CharacterBackground
        modelBuilder.Entity<CharacterBackground>(e =>
        {
            e.ToTable("CharacterBackgrounds");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Feat).WithMany().HasForeignKey(x => x.FeatId);
            e.HasMany(x => x.SkillProficiencies).WithOne(s => s.Background).HasForeignKey(s => s.BackgroundId);
            e.HasMany(x => x.ToolProficiencies).WithOne(t => t.Background).HasForeignKey(t => t.BackgroundId);
        });
        modelBuilder.Entity<BackgroundSkillProficiency>(e =>
        {
            e.ToTable("BackgroundSkillProficiencies");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId);
        });
        modelBuilder.Entity<BackgroundToolProficiency>(e => { e.ToTable("BackgroundToolProficiencies"); e.HasKey(x => x.Id); });

        // Phase 2: CharacterOrigin (junction tables)
        modelBuilder.Entity<CharacterOrigin>(e =>
        {
            e.ToTable("CharacterOrigins");
            e.HasKey(x => x.Id);
            e.HasMany(x => x.Backgrounds).WithOne(o => o.Origin).HasForeignKey(o => o.OriginId);
            e.HasMany(x => x.Species).WithOne(s => s.Origin).HasForeignKey(s => s.OriginId);
            e.HasMany(x => x.Languages).WithOne(l => l.Origin).HasForeignKey(l => l.OriginId);
        });
        modelBuilder.Entity<OriginBackground>(e =>
        {
            e.ToTable("OriginBackgrounds");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Background).WithMany().HasForeignKey(x => x.BackgroundId);
        });
        modelBuilder.Entity<OriginSpecies>(e =>
        {
            e.ToTable("OriginSpecies");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Species).WithMany().HasForeignKey(x => x.SpeciesId);
        });
        modelBuilder.Entity<OriginLanguage>(e =>
        {
            e.ToTable("OriginLanguages");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Language).WithMany().HasForeignKey(x => x.LanguageId);
        });

        // Phase 2: Feat
        modelBuilder.Entity<Feat>(e =>
        {
            e.ToTable("Feats");
            e.HasKey(x => x.Id);
            e.HasMany(x => x.Prerequisites).WithOne(p => p.Feat).HasForeignKey(p => p.FeatId);
        });
        modelBuilder.Entity<FeatPrerequisite>(e => { e.ToTable("FeatPrerequisites"); e.HasKey(x => x.Id); });

        // Phase 2: Item
        modelBuilder.Entity<Item>(e =>
        {
            e.ToTable("Items");
            e.HasKey(x => x.Id);
            e.HasMany(x => x.Damages).WithOne(d => d.Item).HasForeignKey(d => d.ItemId);
            e.HasMany(x => x.WeaponProperties).WithOne(w => w.Item).HasForeignKey(w => w.ItemId);
            e.HasMany(x => x.WeaponMasteries).WithOne(w => w.Item).HasForeignKey(w => w.ItemId);
        });
        modelBuilder.Entity<ItemDamage>(e =>
        {
            e.ToTable("ItemDamages");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.DamageType).WithMany().HasForeignKey(x => x.DamageTypeId);
        });
        modelBuilder.Entity<ItemWeaponProperty>(e =>
        {
            e.ToTable("ItemWeaponProperties");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.WeaponProperty).WithMany().HasForeignKey(x => x.WeaponPropertyId);
        });
        modelBuilder.Entity<ItemWeaponMastery>(e =>
        {
            e.ToTable("ItemWeaponMasteries");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.WeaponMastery).WithMany().HasForeignKey(x => x.WeaponMasteryId);
        });

        // Seed sample data (Classes: Fighter=6, Wizard=13, Cleric=4)
        modelBuilder.Entity<Character>().HasData(
            new Character { Id = 1, Name = "Thorin Ironforge", Level = 5, ProficiencyBonus = 3, MaxHP = 45, CurrentHP = 45, TempHP = 0, AC = 18 },
            new Character { Id = 2, Name = "Lyra Moonwhisper", Level = 4, ProficiencyBonus = 2, MaxHP = 22, CurrentHP = 22, TempHP = 0, AC = 12 },
            new Character { Id = 3, Name = "Grimble Shortbeard", Level = 6, ProficiencyBonus = 3, MaxHP = 48, CurrentHP = 48, TempHP = 0, AC = 16 }
        );
        modelBuilder.Entity<CharacterClassLevel>().HasData(
            new CharacterClassLevel { Id = 1, CharacterId = 1, ClassId = 6, Level = 5 },
            new CharacterClassLevel { Id = 2, CharacterId = 2, ClassId = 13, Level = 4 },
            new CharacterClassLevel { Id = 3, CharacterId = 3, ClassId = 4, Level = 6 }
        );
    }
}
