using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositories.Migrations
{
    /// <inheritdoc />
    public partial class MigrationDuplicate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Duplicates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Item1Id = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Item2Id = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Score = table.Column<double>(type: "float", nullable: false),
                    JaccardTitle = table.Column<double>(type: "float", nullable: false),
                    JaccardDescription = table.Column<double>(type: "float", nullable: false),
                    BrandEq = table.Column<int>(type: "int", nullable: false),
                    ModelEq = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duplicates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Duplicates_Items_Item1Id",
                        column: x => x.Item1Id,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Duplicates_Items_Item2Id",
                        column: x => x.Item2Id,
                        principalTable: "Items",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Duplicates_Item1Id",
                table: "Duplicates",
                column: "Item1Id");

            migrationBuilder.CreateIndex(
                name: "IX_Duplicates_Item2Id",
                table: "Duplicates",
                column: "Item2Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Duplicates");
        }
    }
}
