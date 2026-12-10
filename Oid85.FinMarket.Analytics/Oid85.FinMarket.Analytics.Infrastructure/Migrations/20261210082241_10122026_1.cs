using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Oid85.FinMarket.Analytics.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _10122026_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                schema: "public",
                table: "ShareLifePositionEntities");

            migrationBuilder.DropColumn(
                name: "Weight",
                schema: "public",
                table: "ShareLifePositionEntities");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Price",
                schema: "public",
                table: "ShareLifePositionEntities",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Weight",
                schema: "public",
                table: "ShareLifePositionEntities",
                type: "double precision",
                nullable: true);
        }
    }
}
