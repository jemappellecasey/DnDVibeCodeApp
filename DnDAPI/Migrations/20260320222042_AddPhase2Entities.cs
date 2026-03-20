using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DnDAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase2Entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CharacterOrigins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterOrigins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Feats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    Prerequisite = table.Column<string>(type: "TEXT", nullable: true),
                    Benefit = table.Column<string>(type: "TEXT", nullable: true),
                    IsRepeatable = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Weight = table.Column<decimal>(type: "TEXT", nullable: true),
                    WeightUnit = table.Column<string>(type: "TEXT", nullable: true),
                    CostGP = table.Column<decimal>(type: "TEXT", nullable: true),
                    StealthEffect = table.Column<string>(type: "TEXT", nullable: true),
                    AC = table.Column<int>(type: "INTEGER", nullable: true),
                    HP = table.Column<int>(type: "INTEGER", nullable: true),
                    DamageThreshold = table.Column<int>(type: "INTEGER", nullable: true),
                    StrengthRequirement = table.Column<int>(type: "INTEGER", nullable: true),
                    DexRequirement = table.Column<int>(type: "INTEGER", nullable: true),
                    ConRequirement = table.Column<int>(type: "INTEGER", nullable: true),
                    IntRequirement = table.Column<int>(type: "INTEGER", nullable: true),
                    WisRequirement = table.Column<int>(type: "INTEGER", nullable: true),
                    ChaRequirement = table.Column<int>(type: "INTEGER", nullable: true),
                    Capacity = table.Column<string>(type: "TEXT", nullable: true),
                    CapacityUnit = table.Column<string>(type: "TEXT", nullable: true),
                    LandSpeed = table.Column<int>(type: "INTEGER", nullable: true),
                    SeaSpeed = table.Column<int>(type: "INTEGER", nullable: true),
                    AirSpeed = table.Column<int>(type: "INTEGER", nullable: true),
                    ClimbSpeed = table.Column<int>(type: "INTEGER", nullable: true),
                    SpeedUnit = table.Column<string>(type: "TEXT", nullable: true),
                    Crew = table.Column<int>(type: "INTEGER", nullable: true),
                    Passengers = table.Column<int>(type: "INTEGER", nullable: true),
                    Ability = table.Column<string>(type: "TEXT", nullable: true),
                    ItemType = table.Column<string>(type: "TEXT", nullable: true),
                    Mastery = table.Column<string>(type: "TEXT", nullable: true),
                    NormalRange = table.Column<int>(type: "INTEGER", nullable: true),
                    LongRange = table.Column<int>(type: "INTEGER", nullable: true),
                    AmmunitionType = table.Column<string>(type: "TEXT", nullable: true),
                    IsAmmunition = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsFinesse = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsHeavy = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsLight = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsLoading = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsRange = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsReach = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsThrown = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsTwoHanded = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsVersatile = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Species",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    CreatureType = table.Column<string>(type: "TEXT", nullable: false),
                    SizeId = table.Column<int>(type: "INTEGER", nullable: true),
                    LandSpeed = table.Column<int>(type: "INTEGER", nullable: true),
                    SeaSpeed = table.Column<int>(type: "INTEGER", nullable: true),
                    AirSpeed = table.Column<int>(type: "INTEGER", nullable: true),
                    ClimbSpeed = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Species", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Species_CreatureSizes_SizeId",
                        column: x => x.SizeId,
                        principalTable: "CreatureSizes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OriginLanguages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OriginId = table.Column<int>(type: "INTEGER", nullable: false),
                    LanguageId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OriginLanguages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OriginLanguages_CharacterOrigins_OriginId",
                        column: x => x.OriginId,
                        principalTable: "CharacterOrigins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OriginLanguages_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CharacterBackgrounds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    FeatId = table.Column<int>(type: "INTEGER", nullable: true),
                    AbilityScoreImprovement = table.Column<string>(type: "TEXT", nullable: true),
                    Equipment = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterBackgrounds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharacterBackgrounds_Feats_FeatId",
                        column: x => x.FeatId,
                        principalTable: "Feats",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FeatPrerequisites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FeatId = table.Column<int>(type: "INTEGER", nullable: false),
                    PrerequisiteType = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatPrerequisites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeatPrerequisites_Feats_FeatId",
                        column: x => x.FeatId,
                        principalTable: "Feats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemDamages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    DamageTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    DiceType = table.Column<string>(type: "TEXT", nullable: false),
                    DiceCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemDamages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemDamages_DamageTypes_DamageTypeId",
                        column: x => x.DamageTypeId,
                        principalTable: "DamageTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemDamages_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemWeaponMasteries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    WeaponMasteryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemWeaponMasteries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemWeaponMasteries_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemWeaponMasteries_WeaponMasteries_WeaponMasteryId",
                        column: x => x.WeaponMasteryId,
                        principalTable: "WeaponMasteries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemWeaponProperties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    WeaponPropertyId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemWeaponProperties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemWeaponProperties_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemWeaponProperties_WeaponProperties_WeaponPropertyId",
                        column: x => x.WeaponPropertyId,
                        principalTable: "WeaponProperties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OriginSpecies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OriginId = table.Column<int>(type: "INTEGER", nullable: false),
                    SpeciesId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OriginSpecies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OriginSpecies_CharacterOrigins_OriginId",
                        column: x => x.OriginId,
                        principalTable: "CharacterOrigins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OriginSpecies_Species_SpeciesId",
                        column: x => x.SpeciesId,
                        principalTable: "Species",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpeciesTraits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SpeciesId = table.Column<int>(type: "INTEGER", nullable: false),
                    TraitName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeciesTraits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpeciesTraits_Species_SpeciesId",
                        column: x => x.SpeciesId,
                        principalTable: "Species",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BackgroundSkillProficiencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BackgroundId = table.Column<int>(type: "INTEGER", nullable: false),
                    SkillId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BackgroundSkillProficiencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BackgroundSkillProficiencies_CharacterBackgrounds_BackgroundId",
                        column: x => x.BackgroundId,
                        principalTable: "CharacterBackgrounds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BackgroundSkillProficiencies_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BackgroundToolProficiencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BackgroundId = table.Column<int>(type: "INTEGER", nullable: false),
                    ToolName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BackgroundToolProficiencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BackgroundToolProficiencies_CharacterBackgrounds_BackgroundId",
                        column: x => x.BackgroundId,
                        principalTable: "CharacterBackgrounds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OriginBackgrounds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OriginId = table.Column<int>(type: "INTEGER", nullable: false),
                    BackgroundId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OriginBackgrounds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OriginBackgrounds_CharacterBackgrounds_BackgroundId",
                        column: x => x.BackgroundId,
                        principalTable: "CharacterBackgrounds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OriginBackgrounds_CharacterOrigins_OriginId",
                        column: x => x.OriginId,
                        principalTable: "CharacterOrigins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundSkillProficiencies_BackgroundId",
                table: "BackgroundSkillProficiencies",
                column: "BackgroundId");

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundSkillProficiencies_SkillId",
                table: "BackgroundSkillProficiencies",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundToolProficiencies_BackgroundId",
                table: "BackgroundToolProficiencies",
                column: "BackgroundId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterBackgrounds_FeatId",
                table: "CharacterBackgrounds",
                column: "FeatId");

            migrationBuilder.CreateIndex(
                name: "IX_FeatPrerequisites_FeatId",
                table: "FeatPrerequisites",
                column: "FeatId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemDamages_DamageTypeId",
                table: "ItemDamages",
                column: "DamageTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemDamages_ItemId",
                table: "ItemDamages",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemWeaponMasteries_ItemId",
                table: "ItemWeaponMasteries",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemWeaponMasteries_WeaponMasteryId",
                table: "ItemWeaponMasteries",
                column: "WeaponMasteryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemWeaponProperties_ItemId",
                table: "ItemWeaponProperties",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemWeaponProperties_WeaponPropertyId",
                table: "ItemWeaponProperties",
                column: "WeaponPropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_OriginBackgrounds_BackgroundId",
                table: "OriginBackgrounds",
                column: "BackgroundId");

            migrationBuilder.CreateIndex(
                name: "IX_OriginBackgrounds_OriginId",
                table: "OriginBackgrounds",
                column: "OriginId");

            migrationBuilder.CreateIndex(
                name: "IX_OriginLanguages_LanguageId",
                table: "OriginLanguages",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_OriginLanguages_OriginId",
                table: "OriginLanguages",
                column: "OriginId");

            migrationBuilder.CreateIndex(
                name: "IX_OriginSpecies_OriginId",
                table: "OriginSpecies",
                column: "OriginId");

            migrationBuilder.CreateIndex(
                name: "IX_OriginSpecies_SpeciesId",
                table: "OriginSpecies",
                column: "SpeciesId");

            migrationBuilder.CreateIndex(
                name: "IX_Species_SizeId",
                table: "Species",
                column: "SizeId");

            migrationBuilder.CreateIndex(
                name: "IX_SpeciesTraits_SpeciesId",
                table: "SpeciesTraits",
                column: "SpeciesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BackgroundSkillProficiencies");

            migrationBuilder.DropTable(
                name: "BackgroundToolProficiencies");

            migrationBuilder.DropTable(
                name: "FeatPrerequisites");

            migrationBuilder.DropTable(
                name: "ItemDamages");

            migrationBuilder.DropTable(
                name: "ItemWeaponMasteries");

            migrationBuilder.DropTable(
                name: "ItemWeaponProperties");

            migrationBuilder.DropTable(
                name: "OriginBackgrounds");

            migrationBuilder.DropTable(
                name: "OriginLanguages");

            migrationBuilder.DropTable(
                name: "OriginSpecies");

            migrationBuilder.DropTable(
                name: "SpeciesTraits");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "CharacterBackgrounds");

            migrationBuilder.DropTable(
                name: "CharacterOrigins");

            migrationBuilder.DropTable(
                name: "Species");

            migrationBuilder.DropTable(
                name: "Feats");
        }
    }
}
