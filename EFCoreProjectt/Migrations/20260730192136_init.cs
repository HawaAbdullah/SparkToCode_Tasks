using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreProjectt.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "employees",
                newName: "EmployeeID");

            migrationBuilder.RenameColumn(
                name: "DeptId",
                table: "departments",
                newName: "DeptID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmployeeID",
                table: "employees",
                newName: "EmployeeId");

            migrationBuilder.RenameColumn(
                name: "DeptID",
                table: "departments",
                newName: "DeptId");
        }
    }
}
