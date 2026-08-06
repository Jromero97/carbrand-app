using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarBrand.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexOnCarBrandName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CarBrand_Name",
                table: "CarBrand",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CarBrand_Name",
                table: "CarBrand");
        }
    }
}
