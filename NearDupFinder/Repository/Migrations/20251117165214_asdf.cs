using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations
{
    /// <inheritdoc />
    public partial class asdf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cluster_CanonicalItemId",
                table: "Cluster");

            migrationBuilder.AlterColumn<int>(
                name: "CanonicalItemId",
                table: "Cluster",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Cluster_CanonicalItemId",
                table: "Cluster",
                column: "CanonicalItemId",
                unique: true,
                filter: "[CanonicalItemId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cluster_CanonicalItemId",
                table: "Cluster");

            migrationBuilder.AlterColumn<int>(
                name: "CanonicalItemId",
                table: "Cluster",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cluster_CanonicalItemId",
                table: "Cluster",
                column: "CanonicalItemId",
                unique: true);
        }
    }
}
