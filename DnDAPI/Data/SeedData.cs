using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using Microsoft.EntityFrameworkCore;
using DnDAPI.Models;

namespace DnDAPI.Data;

internal class SpellSlotRow
{
    public int CharacterLevel { get; set; }
    [Name("1stLevelSlots")] public double? FirstLevelSlots { get; set; }
    [Name("2ndLevelSlots")] public double? SecondLevelSlots { get; set; }
    [Name("3rdLevelSlots")] public double? ThirdLevelSlots { get; set; }
    [Name("4thLevelSlots")] public double? FourthLevelSlots { get; set; }
    [Name("5thLevelSlots")] public double? FifthLevelSlots { get; set; }
    [Name("6thLevelSlots")] public double? SixthLevelSlots { get; set; }
    [Name("7thLevelSlots")] public double? SeventhLevelSlots { get; set; }
    [Name("8thLevelSlots")] public double? EighthLevelSlots { get; set; }
    [Name("9thLevelSlots")] public double? NinthLevelSlots { get; set; }
}

public static class SeedData
{
    private static string GetCsvPath(IHostEnvironment env)
    {
        return Path.Combine(env.ContentRootPath, "..", "Resources", "DndAppDBInProgress");
    }

    public static async Task SeedAsync(DnDContext context, IHostEnvironment env)
    {
        var csvPath = GetCsvPath(env);
        if (!Directory.Exists(csvPath))
            return;

        await SeedAlignments(context, csvPath);
        await SeedConditions(context, csvPath);
        await SeedCreatureSizes(context, csvPath);
        await SeedTravelPaces(context, csvPath);
        await SeedLightLevels(context, csvPath);
        await SeedActions(context, csvPath);
        await SeedSkills(context, csvPath);
        await SeedClasses(context, csvPath);
        await SeedDamageTypes(context, csvPath);
        await SeedWeaponProperties(context, csvPath);
        await SeedWeaponMasteries(context, csvPath);
        await SeedLanguages(context, csvPath);
        await SeedCharacterAdvancements(context, csvPath);
        await SeedSpellSlotsFullCasters(context, csvPath);
        await SeedFeats(context, csvPath);
        await SeedCharacterClassLevels(context);

        await context.SaveChangesAsync();
    }

    private static CsvConfiguration CsvConfig => new(CultureInfo.InvariantCulture)
    {
        HasHeaderRecord = true,
        MissingFieldFound = null,
        BadDataFound = null
    };

    private static StreamReader SkipLinesAndReturnReader(string filePath, int linesToSkip)
    {
        var lines = File.ReadAllLines(filePath);
        var content = string.Join(Environment.NewLine, lines.Skip(linesToSkip));
        return new StreamReader(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content)));
    }

    private static async Task SeedAlignments(DnDContext context, string csvPath)
    {
        if (await context.Alignments.AnyAsync()) return;

        var file = Path.Combine(csvPath, "Allignment.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string name = r.AlignmentName?.ToString() ?? "";
            string desc = r.AllignmentDescription?.ToString() ?? "";
            string example = r.AllignmentExample?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(name)) continue;

            context.Alignments.Add(new Alignment
            {
                Id = id++,
                Name = name,
                Description = desc,
                Example = example
            });
        }
    }

    private static async Task SeedConditions(DnDContext context, string csvPath)
    {
        if (await context.Conditions.AnyAsync()) return;

        var file = Path.Combine(csvPath, "Conditions.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string name = r.ConditionName?.ToString() ?? "";
            string desc = r.ConditionDescription?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(name)) continue;

            context.Conditions.Add(new Condition
            {
                Id = id++,
                Name = name,
                Description = string.IsNullOrWhiteSpace(desc) ? null : desc
            });
        }
    }

    private static async Task SeedCreatureSizes(DnDContext context, string csvPath)
    {
        if (await context.CreatureSizes.AnyAsync()) return;

        var file = Path.Combine(csvPath, "CreatureSizeAndSpace.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string size = r.Size?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(size)) continue;
            if (decimal.TryParse(r.SpaceFeetSquared?.ToString(), out decimal sq))
            {
                context.CreatureSizes.Add(new CreatureSize
                {
                    Id = id++,
                    Size = size,
                    SpaceFeetSquared = sq
                });
            }
        }
    }

    private static async Task SeedTravelPaces(DnDContext context, string csvPath)
    {
        if (await context.TravelPaces.AnyAsync()) return;

        var file = Path.Combine(csvPath, "TravelPace.csv");
        if (!File.Exists(file)) return;

        using var reader = SkipLinesAndReturnReader(file, 1); // Skip unnamed header row
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string name = r.TravelPaceName?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(name)) continue;
            int fpm = int.TryParse(r.FeetPerMinute?.ToString(), out int f) ? f : 0;
            int mph = int.TryParse(r.MilesPerHour?.ToString(), out int m) ? m : 0;
            int mpd = int.TryParse(r.MilesPerDay?.ToString(), out int d) ? d : 0;
            string desc = r.TravelPaceDescription?.ToString() ?? "";

            context.TravelPaces.Add(new TravelPace
            {
                Id = id++,
                Name = name,
                FeetPerMinute = fpm,
                MilesPerHour = mph,
                MilesPerDay = mpd,
                Description = desc
            });
        }
    }

    private static async Task SeedLightLevels(DnDContext context, string csvPath)
    {
        if (await context.LightLevels.AnyAsync()) return;

        var file = Path.Combine(csvPath, "Light.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string level = r.LightLevel?.ToString() ?? "";
            string desc = r.LightDescription?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(level)) continue;

            context.LightLevels.Add(new LightLevel { Id = id++, Level = level, Description = desc });
        }
    }

    private static async Task SeedActions(DnDContext context, string csvPath)
    {
        if (await context.Actions.AnyAsync()) return;

        var file = Path.Combine(csvPath, "Actions.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string action = r.Action?.ToString() ?? "";
            string summary = r.Summary?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(action)) continue;

            // Fix typo: "ifyour" -> "if your"
            summary = summary.Replace("ifyour", "if your");

            context.Actions.Add(new CombatAction { Id = id++, Name = action, Summary = summary });
        }
    }

    private static async Task SeedSkills(DnDContext context, string csvPath)
    {
        if (await context.Skills.AnyAsync()) return;

        var file = Path.Combine(csvPath, "Skills.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string name = r.SkillName?.ToString() ?? "";
            string ability = r.SkillAbility?.ToString() ?? "";
            string example = r.SkillExampleUses?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(name)) continue;

            // Fix: "Sleight Of Hand" -> "Sleight of Hand"
            name = name.Replace("Sleight Of Hand", "Sleight of Hand");

            context.Skills.Add(new Skill { Id = id++, Name = name, Ability = ability, ExampleUses = example });
        }
    }

    private static async Task SeedClasses(DnDContext context, string csvPath)
    {
        if (await context.Classes.AnyAsync()) return;

        var file = Path.Combine(csvPath, "Classes.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string name = r.ClassName?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(name)) continue;

            context.Classes.Add(new Class { Id = id++, Name = name });
        }
    }

    private static async Task SeedDamageTypes(DnDContext context, string csvPath)
    {
        if (await context.DamageTypes.AnyAsync()) return;

        var file = Path.Combine(csvPath, "DamageTypes.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string type = r.DamageType?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(type)) continue;

            // Fix: "Ligntening" -> "Lightning"
            type = type.Replace("Ligntening", "Lightning");

            context.DamageTypes.Add(new DamageType { Id = id++, Type = type });
        }
    }

    private static async Task SeedWeaponProperties(DnDContext context, string csvPath)
    {
        if (await context.WeaponProperties.AnyAsync()) return;

        var file = Path.Combine(csvPath, "WeaponProperties.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string prop = r.Property?.ToString() ?? "";
            string desc = r.Description?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(prop)) continue;

            context.WeaponProperties.Add(new WeaponProperty { Id = id++, Property = prop, Description = desc });
        }
    }

    private static async Task SeedWeaponMasteries(DnDContext context, string csvPath)
    {
        if (await context.WeaponMasteries.AnyAsync()) return;

        var file = Path.Combine(csvPath, "WeaponMastery.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string prop = r.Property?.ToString() ?? "";
            string desc = r.Description?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(prop)) continue;

            context.WeaponMasteries.Add(new WeaponMastery { Id = id++, Property = prop, Description = desc });
        }
    }

    private static async Task SeedLanguages(DnDContext context, string csvPath)
    {
        if (await context.Languages.AnyAsync()) return;

        var file = Path.Combine(csvPath, "Languages.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            string name = r.LanguageName?.ToString() ?? "";
            string origin = r.LanguageOrigin?.ToString() ?? "";
            string rarity = r.LanguageRarity?.ToString() ?? "";
            var weightStr = r.LanguageD12Weight?.ToString();
            decimal? weight = decimal.TryParse(weightStr, out decimal w) ? w : null;
            if (string.IsNullOrWhiteSpace(name)) continue;

            context.Languages.Add(new Language
            {
                Id = id++,
                Name = name,
                Origin = origin,
                Rarity = rarity,
                D12Weight = weight
            });
        }
    }

    private static async Task SeedCharacterAdvancements(DnDContext context, string csvPath)
    {
        if (await context.CharacterAdvancements.AnyAsync()) return;

        var file = Path.Combine(csvPath, "CharacterAdvancement.csv");
        if (!File.Exists(file)) return;

        using var reader = SkipLinesAndReturnReader(file, 3); // Skip unnamed header rows
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            var levelStr = r.Level?.ToString();
            if (string.IsNullOrWhiteSpace(levelStr))
                continue;
            if (!int.TryParse(levelStr, out int parsedLevel))
                continue;

            int xp = int.TryParse(r.ExperiencePointThreshold?.ToString(), out int x) ? x : 0;
            int prof = int.TryParse(r.ProficiencyBonus?.ToString(), out int p) ? p : 0;

            context.CharacterAdvancements.Add(new CharacterAdvancement
            {
                Id = id++,
                Level = parsedLevel,
                ExperiencePointThreshold = xp,
                ProficiencyBonus = prof
            });
        }
    }

    private static async Task SeedSpellSlotsFullCasters(DnDContext context, string csvPath)
    {
        if (await context.SpellSlotsFullCasters.AnyAsync()) return;

        var file = Path.Combine(csvPath, "SpellSlotsFullCaster.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<SpellSlotRow>().ToList();
        int id = 1;
        foreach (var r in records)
        {
            if (r.CharacterLevel <= 0) continue;

            static int ToInt(double? d) => d.HasValue ? (int)d.Value : 0;

            context.SpellSlotsFullCasters.Add(new SpellSlotsFullCaster
            {
                Id = id++,
                CharacterLevel = r.CharacterLevel,
                FirstLevelSlots = ToInt(r.FirstLevelSlots),
                SecondLevelSlots = ToInt(r.SecondLevelSlots),
                ThirdLevelSlots = ToInt(r.ThirdLevelSlots),
                FourthLevelSlots = ToInt(r.FourthLevelSlots),
                FifthLevelSlots = ToInt(r.FifthLevelSlots),
                SixthLevelSlots = ToInt(r.SixthLevelSlots),
                SeventhLevelSlots = ToInt(r.SeventhLevelSlots),
                EighthLevelSlots = ToInt(r.EighthLevelSlots),
                NinthLevelSlots = ToInt(r.NinthLevelSlots)
            });
        }
    }

    private static async Task SeedFeats(DnDContext context, string csvPath)
    {
        if (await context.Feats.AnyAsync()) return;

        var file = Path.Combine(csvPath, "Feats.csv");
        if (!File.Exists(file)) return;

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, CsvConfig);

        var records = csv.GetRecords<dynamic>().ToList();
        int featId = 1;
        int prereqId = 1;

        foreach (var r in records)
        {
            string name = r.FeatName?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(name)) continue;

            bool isRepeatable = false;
            if (!string.IsNullOrWhiteSpace(r.FeatIsRepeatable?.ToString()))
            {
                if (double.TryParse(r.FeatIsRepeatable.ToString(), out double rv) && rv != 0)
                    isRepeatable = true;
            }

            var feat = new Feat
            {
                Id = featId++,
                Name = name,
                Category = r.FeatCategory?.ToString() ?? "",
                Prerequisite = r.FeatPrerequisite?.ToString(),
                Benefit = r.FeatBenefit?.ToString(),
                IsRepeatable = isRepeatable
            };
            context.Feats.Add(feat);

            void AddPrereq(string type, object? val)
            {
                if (val == null || string.IsNullOrWhiteSpace(val.ToString())) return;
                string v = val.ToString()!.Trim();
                if (v == "0" || v == "0.0") return;
                context.FeatPrerequisites.Add(new FeatPrerequisite
                {
                    Id = prereqId++,
                    FeatId = feat.Id,
                    PrerequisiteType = type,
                    Value = v
                });
            }

            AddPrereq("Spellcasting", r.FeatPrerequisiteSpellcasting);
            AddPrereq("MinLevel", r.FeatPrerequisiteMinLevel);
            AddPrereq("FightingStyleFeature", r.FeatPrerequisiteFightingStyleFeature);
            AddPrereq("HeavyArmorProf", r.FeatPrereqHeavyArmorProf);
            AddPrereq("LightArmorProf", r.FeatPrereqLightArmorProf);
            AddPrereq("MediumArmorProf", r.FeatPrereqMediumArmorProf);
            AddPrereq("MinStrScore", r.FeatPrerequisiteMinStrScore);
            AddPrereq("MinChaScore", r.FeatPrerequisiteMinChaScore);
            AddPrereq("MinConScore", r.FeatPrerequisiteMinConScore);
            AddPrereq("MinDexScore", r.FeatPrerequisiteMinDexScore);
            AddPrereq("MinIntORWisScore", r.FeatPrerequisiteMinIntORWisScore);
        }
    }

    private static async Task SeedCharacterClassLevels(DnDContext context)
    {
        if (await context.CharacterClassLevels.AnyAsync()) return;

        // Classes: Fighter=6, Wizard=13, Cleric=4 (from Phase 1 seed order)
        var classLevels = new[]
        {
            new CharacterClassLevel { Id = 1, CharacterId = 1, ClassId = 6, Level = 5 },
            new CharacterClassLevel { Id = 2, CharacterId = 2, ClassId = 13, Level = 4 },
            new CharacterClassLevel { Id = 3, CharacterId = 3, ClassId = 4, Level = 6 }
        };
        foreach (var cl in classLevels)
            context.CharacterClassLevels.Add(cl);
    }
}
