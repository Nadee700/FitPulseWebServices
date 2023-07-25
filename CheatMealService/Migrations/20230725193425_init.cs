using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CheatMealService.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CheatMeals",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UId = table.Column<string>(nullable: true),
                    MealName = table.Column<string>(nullable: true),
                    MealType = table.Column<string>(nullable: true),
                    MealDescription = table.Column<string>(nullable: true),
                    MealCalory = table.Column<double>(nullable: false),
                    DateTime = table.Column<DateTime>(nullable: false),
                    ImageFilePath = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheatMeals", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CheatMeals");
        }
    }
}
