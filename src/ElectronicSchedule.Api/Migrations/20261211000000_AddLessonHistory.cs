using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectronicSchedule.Api.Migrations
{
    public partial class AddLessonHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LessonHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LessonId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    OldStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    NewStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    OldDate = table.Column<string>(type: "text", nullable: true),
                    NewDate = table.Column<string>(type: "text", nullable: true),
                    OldRoomId = table.Column<string>(type: "text", nullable: true),
                    NewRoomId = table.Column<string>(type: "text", nullable: true),
                    OldTeacherId = table.Column<string>(type: "text", nullable: true),
                    NewTeacherId = table.Column<string>(type: "text", nullable: true),
                    OldGroupId = table.Column<string>(type: "text", nullable: true),
                    NewGroupId = table.Column<string>(type: "text", nullable: true),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonHistories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LessonHistories_ChangedAt",
                table: "LessonHistories",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LessonHistories_LessonId",
                table: "LessonHistories",
                column: "LessonId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LessonHistories");
        }
    }
}
