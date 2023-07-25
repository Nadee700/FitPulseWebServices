using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WorkoutService.Migrations
{
    public partial class ini : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WorkoutSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Distance = table.Column<double>(nullable: false),
                    Duration = table.Column<double>(nullable: false),
                    CaloryPerMinute = table.Column<double>(nullable: false),
                    ModeID = table.Column<int>(nullable: false),
                    Mode = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkoutSessions", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkoutSessions");
        }
    }
}
