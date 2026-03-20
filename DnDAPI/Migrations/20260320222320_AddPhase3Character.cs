using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DnDAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase3Character : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add new columns first
            migrationBuilder.AddColumn<int>(
                name: "AC",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AlignmentId",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BackgroundId",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ChaSaveProf",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Charisma",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ConSaveProf",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Constitution",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentHP",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "DexSaveProf",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Dexterity",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IntSaveProf",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Intelligence",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxHP",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProficiencyBonus",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TempHP",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SpeciesId",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SpellAttackBonus",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SpellSaveDC",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "StrSaveProf",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Strength",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Wisdom",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WisSaveProf",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            // Migrate data from old columns
            migrationBuilder.Sql(@"
                UPDATE Characters SET
                    AC = ArmorClass,
                    MaxHP = HitPoints,
                    CurrentHP = HitPoints,
                    TempHP = 0,
                    ProficiencyBonus = CASE
                        WHEN Level <= 4 THEN 2
                        WHEN Level <= 8 THEN 3
                        WHEN Level <= 12 THEN 4
                        WHEN Level <= 16 THEN 5
                        ELSE 6
                    END
                WHERE ArmorClass IS NOT NULL AND HitPoints IS NOT NULL
            ");

            // Drop old columns
            migrationBuilder.DropColumn(name: "CharacterClass", table: "Characters");
            migrationBuilder.DropColumn(name: "ArmorClass", table: "Characters");
            migrationBuilder.DropColumn(name: "HitPoints", table: "Characters");

            migrationBuilder.CreateTable(
                name: "CharacterClassLevels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CharacterId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClassId = table.Column<int>(type: "INTEGER", nullable: false),
                    Level = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterClassLevels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharacterClassLevels_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CharacterClassLevels_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CharacterFeats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CharacterId = table.Column<int>(type: "INTEGER", nullable: false),
                    FeatId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterFeats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharacterFeats_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CharacterFeats_Feats_FeatId",
                        column: x => x.FeatId,
                        principalTable: "Feats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CharacterItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CharacterId = table.Column<int>(type: "INTEGER", nullable: false),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharacterItems_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CharacterItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CharacterLanguageProficiencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CharacterId = table.Column<int>(type: "INTEGER", nullable: false),
                    LanguageId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterLanguageProficiencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharacterLanguageProficiencies_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CharacterLanguageProficiencies_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CharacterSkillProficiencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CharacterId = table.Column<int>(type: "INTEGER", nullable: false),
                    SkillId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterSkillProficiencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharacterSkillProficiencies_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CharacterSkillProficiencies_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CharacterToolProficiencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CharacterId = table.Column<int>(type: "INTEGER", nullable: false),
                    ToolName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterToolProficiencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharacterToolProficiencies_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CharacterWeaponProficiencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CharacterId = table.Column<int>(type: "INTEGER", nullable: false),
                    WeaponCategory = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterWeaponProficiencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharacterWeaponProficiencies_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // CharacterClassLevel seed data is applied via SeedData.SeedAsync to avoid FK ordering issues

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AC", "AlignmentId", "BackgroundId", "ChaSaveProf", "Charisma", "ConSaveProf", "Constitution", "CurrentHP", "DexSaveProf", "Dexterity", "IntSaveProf", "Intelligence", "MaxHP", "ProficiencyBonus", "SpeciesId", "SpellAttackBonus", "SpellSaveDC", "StrSaveProf", "Strength", "TempHP", "WisSaveProf", "Wisdom" },
                values: new object[] { 18, null, null, false, null, false, null, 45, false, null, false, null, 45, 3, null, null, null, false, null, 0, false, null });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AC", "AlignmentId", "BackgroundId", "ChaSaveProf", "Charisma", "ConSaveProf", "Constitution", "CurrentHP", "DexSaveProf", "Dexterity", "IntSaveProf", "Intelligence", "MaxHP", "ProficiencyBonus", "SpeciesId", "SpellAttackBonus", "SpellSaveDC", "StrSaveProf", "Strength", "TempHP", "WisSaveProf", "Wisdom" },
                values: new object[] { 12, null, null, false, null, false, null, 22, false, null, false, null, 22, 2, null, null, null, false, null, 0, false, null });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AC", "AlignmentId", "BackgroundId", "ChaSaveProf", "Charisma", "ConSaveProf", "Constitution", "CurrentHP", "DexSaveProf", "Dexterity", "IntSaveProf", "Intelligence", "MaxHP", "ProficiencyBonus", "SpeciesId", "SpellAttackBonus", "SpellSaveDC", "StrSaveProf", "Strength", "TempHP", "WisSaveProf", "Wisdom" },
                values: new object[] { 16, null, null, false, null, false, null, 48, false, null, false, null, 48, 3, null, null, null, false, null, 0, false, null });

            migrationBuilder.CreateIndex(
                name: "IX_Characters_AlignmentId",
                table: "Characters",
                column: "AlignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Characters_BackgroundId",
                table: "Characters",
                column: "BackgroundId");

            migrationBuilder.CreateIndex(
                name: "IX_Characters_SpeciesId",
                table: "Characters",
                column: "SpeciesId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterClassLevels_CharacterId",
                table: "CharacterClassLevels",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterClassLevels_ClassId",
                table: "CharacterClassLevels",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterFeats_CharacterId",
                table: "CharacterFeats",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterFeats_FeatId",
                table: "CharacterFeats",
                column: "FeatId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterItems_CharacterId",
                table: "CharacterItems",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterItems_ItemId",
                table: "CharacterItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterLanguageProficiencies_CharacterId",
                table: "CharacterLanguageProficiencies",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterLanguageProficiencies_LanguageId",
                table: "CharacterLanguageProficiencies",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterSkillProficiencies_CharacterId",
                table: "CharacterSkillProficiencies",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterSkillProficiencies_SkillId",
                table: "CharacterSkillProficiencies",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterToolProficiencies_CharacterId",
                table: "CharacterToolProficiencies",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterWeaponProficiencies_CharacterId",
                table: "CharacterWeaponProficiencies",
                column: "CharacterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Alignments_AlignmentId",
                table: "Characters",
                column: "AlignmentId",
                principalTable: "Alignments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_CharacterBackgrounds_BackgroundId",
                table: "Characters",
                column: "BackgroundId",
                principalTable: "CharacterBackgrounds",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Species_SpeciesId",
                table: "Characters",
                column: "SpeciesId",
                principalTable: "Species",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Alignments_AlignmentId",
                table: "Characters");

            migrationBuilder.DropForeignKey(
                name: "FK_Characters_CharacterBackgrounds_BackgroundId",
                table: "Characters");

            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Species_SpeciesId",
                table: "Characters");

            migrationBuilder.DropTable(
                name: "CharacterClassLevels");

            migrationBuilder.DropTable(
                name: "CharacterFeats");

            migrationBuilder.DropTable(
                name: "CharacterItems");

            migrationBuilder.DropTable(
                name: "CharacterLanguageProficiencies");

            migrationBuilder.DropTable(
                name: "CharacterSkillProficiencies");

            migrationBuilder.DropTable(
                name: "CharacterToolProficiencies");

            migrationBuilder.DropTable(
                name: "CharacterWeaponProficiencies");

            migrationBuilder.DropIndex(
                name: "IX_Characters_AlignmentId",
                table: "Characters");

            migrationBuilder.DropIndex(
                name: "IX_Characters_BackgroundId",
                table: "Characters");

            migrationBuilder.DropIndex(
                name: "IX_Characters_SpeciesId",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "AC",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "AlignmentId",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "BackgroundId",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "ChaSaveProf",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "Charisma",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "ConSaveProf",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "Constitution",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "CurrentHP",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "DexSaveProf",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "Dexterity",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "IntSaveProf",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "Intelligence",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "MaxHP",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "ProficiencyBonus",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "SpeciesId",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "SpellAttackBonus",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "SpellSaveDC",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "StrSaveProf",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "Strength",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "Wisdom",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "WisSaveProf",
                table: "Characters");

            migrationBuilder.AddColumn<string>(
                name: "CharacterClass",
                table: "Characters",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ArmorClass",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HitPoints",
                table: "Characters",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("UPDATE Characters SET ArmorClass = AC, HitPoints = MaxHP");
            migrationBuilder.Sql("UPDATE Characters SET CharacterClass = 'Fighter' WHERE Id = 1");
            migrationBuilder.Sql("UPDATE Characters SET CharacterClass = 'Wizard' WHERE Id = 2");
            migrationBuilder.Sql("UPDATE Characters SET CharacterClass = 'Cleric' WHERE Id = 3");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ArmorClass", "CharacterClass", "HitPoints" },
                values: new object[] { 18, "Fighter", 45 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ArmorClass", "CharacterClass", "HitPoints" },
                values: new object[] { 12, "Wizard", 22 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ArmorClass", "CharacterClass", "HitPoints" },
                values: new object[] { 16, "Cleric", 48 });
        }
    }
}
