using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFitnessPlanVariants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VariantName",
                table: "OrderItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VariantID",
                table: "CartItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FitnessPlanVariants",
                columns: table => new
                {
                    VariantID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DurationInWeeks = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FitnessPlanVariants", x => x.VariantID);
                    table.ForeignKey(
                        name: "FK_FitnessPlanVariants_FitnessPlans_PlanID",
                        column: x => x.PlanID,
                        principalTable: "FitnessPlans",
                        principalColumn: "PlanID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_VariantID",
                table: "CartItems",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_FitnessPlanVariants_PlanID",
                table: "FitnessPlanVariants",
                column: "PlanID");

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_FitnessPlanVariants_VariantID",
                table: "CartItems",
                column: "VariantID",
                principalTable: "FitnessPlanVariants",
                principalColumn: "VariantID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_FitnessPlanVariants_VariantID",
                table: "CartItems");

            migrationBuilder.DropTable(
                name: "FitnessPlanVariants");

            migrationBuilder.DropIndex(
                name: "IX_CartItems_VariantID",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "VariantName",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "VariantID",
                table: "CartItems");
        }
    }
}
