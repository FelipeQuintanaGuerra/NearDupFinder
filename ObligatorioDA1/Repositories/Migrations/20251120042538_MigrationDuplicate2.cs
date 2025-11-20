using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositories.Migrations
{
    /// <inheritdoc />
    public partial class MigrationDuplicate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CatalogId",
                table: "Duplicates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Duplicates_CatalogId",
                table: "Duplicates",
                column: "CatalogId");

            migrationBuilder.AddForeignKey(
                name: "FK_Duplicates_Catalogs_CatalogId",
                table: "Duplicates",
                column: "CatalogId",
                principalTable: "Catalogs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Duplicates_Catalogs_CatalogId",
                table: "Duplicates");

            migrationBuilder.DropIndex(
                name: "IX_Duplicates_CatalogId",
                table: "Duplicates");

            migrationBuilder.DropColumn(
                name: "CatalogId",
                table: "Duplicates");
        }
    }
}
