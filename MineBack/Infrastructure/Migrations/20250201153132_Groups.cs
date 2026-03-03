using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Groups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdMeal",
                table: "MealPreparationSteps",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "MealInDays",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdGroup",
                table: "MealInDays",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MealInDays_GroupId",
                table: "MealInDays",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Groups_GroupId",
                table: "MealInDays",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Groups_GroupId",
                table: "MealInDays");

            migrationBuilder.DropIndex(
                name: "IX_MealInDays_GroupId",
                table: "MealInDays");

            migrationBuilder.DropColumn(
                name: "IdMeal",
                table: "MealPreparationSteps");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "MealInDays");

            migrationBuilder.DropColumn(
                name: "IdGroup",
                table: "MealInDays");
        }
    }
}
