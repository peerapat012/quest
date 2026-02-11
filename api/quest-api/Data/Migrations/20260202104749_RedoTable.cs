using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quest_api.Data.Migrations
{
    /// <inheritdoc />
    public partial class RedoTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Reward",
                table: "Quests",
                newName: "TargetProgress");

            migrationBuilder.RenameColumn(
                name: "Progress",
                table: "Quests",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Quests",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "IsCompleted",
                table: "Quests",
                newName: "Status");

            migrationBuilder.AddColumn<int>(
                name: "CurrentProgress",
                table: "Quests",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RewardGold",
                table: "Quests",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentProgress",
                table: "Quests");

            migrationBuilder.DropColumn(
                name: "RewardGold",
                table: "Quests");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Quests",
                newName: "Progress");

            migrationBuilder.RenameColumn(
                name: "TargetProgress",
                table: "Quests",
                newName: "Reward");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Quests",
                newName: "IsCompleted");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Quests",
                newName: "Name");
        }
    }
}
