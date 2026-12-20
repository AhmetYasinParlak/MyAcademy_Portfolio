using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyAcademy_Portfolio.Migrations
{
    /// <inheritdoc />
    public partial class mig7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GroupName",
                table: "Skills");

            migrationBuilder.AddColumn<int>(
                name: "SkillGroupId",
                table: "Skills",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SkillGroups",
                columns: table => new
                {
                    SkillGroupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ColorClass = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillGroups", x => x.SkillGroupId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Skills_SkillGroupId",
                table: "Skills",
                column: "SkillGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Skills_SkillGroups_SkillGroupId",
                table: "Skills",
                column: "SkillGroupId",
                principalTable: "SkillGroups",
                principalColumn: "SkillGroupId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Skills_SkillGroups_SkillGroupId",
                table: "Skills");

            migrationBuilder.DropTable(
                name: "SkillGroups");

            migrationBuilder.DropIndex(
                name: "IX_Skills_SkillGroupId",
                table: "Skills");

            migrationBuilder.DropColumn(
                name: "SkillGroupId",
                table: "Skills");

            migrationBuilder.AddColumn<string>(
                name: "GroupName",
                table: "Skills",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
