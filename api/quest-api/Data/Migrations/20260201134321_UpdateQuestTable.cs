using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quest_api.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateQuestTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "Quests",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Progress",
                table: "Quests",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "Quests");

            migrationBuilder.DropColumn(
                name: "Progress",
                table: "Quests");
        }
    }
}
