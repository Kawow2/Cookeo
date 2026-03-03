using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMealAndMealPreparationStepRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MealInDays",
                table: "MealInDays");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MealInDays",
                table: "MealInDays",
                column: "Day");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MealInDays",
                table: "MealInDays");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MealInDays",
                table: "MealInDays",
                column: "Id");
        }
    }
}
