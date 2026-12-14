using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectronicSchedule.Api.Migrations
{
    public partial class AddChangedByToHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangedBy",
                table: "LessonHistories",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "LessonHistories");
        }
    }
}
