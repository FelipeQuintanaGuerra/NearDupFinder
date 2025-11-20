using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositories.Migrations
{
    /// <inheritdoc />
    public partial class MigrationCluster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cluster_Catalogs_CatalogId",
                table: "Cluster");

            migrationBuilder.DropForeignKey(
                name: "FK_Cluster_Items_CanonicalItemId",
                table: "Cluster");

            migrationBuilder.DropForeignKey(
                name: "FK_Cluster_Users_CreatorMail",
                table: "Cluster");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_Cluster_ClusterId",
                table: "Items");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cluster",
                table: "Cluster");

            migrationBuilder.RenameTable(
                name: "Cluster",
                newName: "Clusters");

            migrationBuilder.RenameIndex(
                name: "IX_Cluster_CreatorMail",
                table: "Clusters",
                newName: "IX_Clusters_CreatorMail");

            migrationBuilder.RenameIndex(
                name: "IX_Cluster_CatalogId",
                table: "Clusters",
                newName: "IX_Clusters_CatalogId");

            migrationBuilder.RenameIndex(
                name: "IX_Cluster_CanonicalItemId",
                table: "Clusters",
                newName: "IX_Clusters_CanonicalItemId");

            migrationBuilder.AlterColumn<int>(
                name: "CatalogId",
                table: "Clusters",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CanonicalItemId",
                table: "Clusters",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clusters",
                table: "Clusters",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clusters_Catalogs_CatalogId",
                table: "Clusters",
                column: "CatalogId",
                principalTable: "Catalogs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Clusters_Items_CanonicalItemId",
                table: "Clusters",
                column: "CanonicalItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clusters_Users_CreatorMail",
                table: "Clusters",
                column: "CreatorMail",
                principalTable: "Users",
                principalColumn: "Mail");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Clusters_ClusterId",
                table: "Items",
                column: "ClusterId",
                principalTable: "Clusters",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clusters_Catalogs_CatalogId",
                table: "Clusters");

            migrationBuilder.DropForeignKey(
                name: "FK_Clusters_Items_CanonicalItemId",
                table: "Clusters");

            migrationBuilder.DropForeignKey(
                name: "FK_Clusters_Users_CreatorMail",
                table: "Clusters");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_Clusters_ClusterId",
                table: "Items");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clusters",
                table: "Clusters");

            migrationBuilder.RenameTable(
                name: "Clusters",
                newName: "Cluster");

            migrationBuilder.RenameIndex(
                name: "IX_Clusters_CreatorMail",
                table: "Cluster",
                newName: "IX_Cluster_CreatorMail");

            migrationBuilder.RenameIndex(
                name: "IX_Clusters_CatalogId",
                table: "Cluster",
                newName: "IX_Cluster_CatalogId");

            migrationBuilder.RenameIndex(
                name: "IX_Clusters_CanonicalItemId",
                table: "Cluster",
                newName: "IX_Cluster_CanonicalItemId");

            migrationBuilder.AlterColumn<int>(
                name: "CatalogId",
                table: "Cluster",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "CanonicalItemId",
                table: "Cluster",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cluster",
                table: "Cluster",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cluster_Catalogs_CatalogId",
                table: "Cluster",
                column: "CatalogId",
                principalTable: "Catalogs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cluster_Items_CanonicalItemId",
                table: "Cluster",
                column: "CanonicalItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Cluster_Users_CreatorMail",
                table: "Cluster",
                column: "CreatorMail",
                principalTable: "Users",
                principalColumn: "Mail");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Cluster_ClusterId",
                table: "Items",
                column: "ClusterId",
                principalTable: "Cluster",
                principalColumn: "Id");
        }
    }
}
