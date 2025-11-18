using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Product_Configurator_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddUserEmailAndRoleToInternalDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "InternalDomains",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "UserRole",
                table: "InternalDomains",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "InternalDomains");

            migrationBuilder.DropColumn(
                name: "UserRole",
                table: "InternalDomains");
        }
    }
}
