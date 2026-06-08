using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeteorologicalHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedAtToInterpolatedRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_measurements_equipments_EquipmentId",
                table: "measurements",
                column: "EquipmentId",
                principalTable: "equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_measurements_equipments_EquipmentId",
                table: "measurements");
        }
    }
}
