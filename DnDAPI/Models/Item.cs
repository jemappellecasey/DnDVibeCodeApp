namespace DnDAPI.Models;

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Weight { get; set; }
    public string? WeightUnit { get; set; }
    public decimal? CostGP { get; set; }
    public string? StealthEffect { get; set; }
    public int? AC { get; set; }
    public int? HP { get; set; }
    public int? DamageThreshold { get; set; }
    public int? StrengthRequirement { get; set; }
    public int? DexRequirement { get; set; }
    public int? ConRequirement { get; set; }
    public int? IntRequirement { get; set; }
    public int? WisRequirement { get; set; }
    public int? ChaRequirement { get; set; }
    public string? Capacity { get; set; }
    public string? CapacityUnit { get; set; }
    public int? LandSpeed { get; set; }
    public int? SeaSpeed { get; set; }
    public int? AirSpeed { get; set; }
    public int? ClimbSpeed { get; set; }
    public string? SpeedUnit { get; set; }
    public int? Crew { get; set; }
    public int? Passengers { get; set; }
    public string? Ability { get; set; }
    public string? ItemType { get; set; }
    public string? Mastery { get; set; }
    public int? NormalRange { get; set; }
    public int? LongRange { get; set; }
    public string? AmmunitionType { get; set; }
    public bool IsAmmunition { get; set; }
    public bool IsFinesse { get; set; }
    public bool IsHeavy { get; set; }
    public bool IsLight { get; set; }
    public bool IsLoading { get; set; }
    public bool IsRange { get; set; }
    public bool IsReach { get; set; }
    public bool IsThrown { get; set; }
    public bool IsTwoHanded { get; set; }
    public bool IsVersatile { get; set; }

    public ICollection<ItemDamage> Damages { get; set; } = new List<ItemDamage>();
    public ICollection<ItemWeaponProperty> WeaponProperties { get; set; } = new List<ItemWeaponProperty>();
    public ICollection<ItemWeaponMastery> WeaponMasteries { get; set; } = new List<ItemWeaponMastery>();
}

public class ItemDamage
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public int DamageTypeId { get; set; }
    public DamageType DamageType { get; set; } = null!;
    public string DiceType { get; set; } = string.Empty;
    public int DiceCount { get; set; }
}

public class ItemWeaponProperty
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public int WeaponPropertyId { get; set; }
    public WeaponProperty WeaponProperty { get; set; } = null!;
}

public class ItemWeaponMastery
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public int WeaponMasteryId { get; set; }
    public WeaponMastery WeaponMastery { get; set; } = null!;
}
