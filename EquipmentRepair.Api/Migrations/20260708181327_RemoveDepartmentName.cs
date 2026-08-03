using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquipmentRepairApi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDepartmentName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentName",
                table: "Equipments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DepartmentName",
                table: "Equipments",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
