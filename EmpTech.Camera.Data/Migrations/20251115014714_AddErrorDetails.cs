using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmpTech.Camera.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddErrorDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                table: "PageEvents",
                type: "TEXT",
                maxLength: 50,
                nullable: true,
                comment: "错误码");

            migrationBuilder.AddColumn<string>(
                name: "ErrorMessage",
                table: "PageEvents",
                type: "TEXT",
                nullable: true,
                comment: "错误信息");

            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                table: "BusinessFlows",
                type: "TEXT",
                maxLength: 50,
                nullable: true,
                comment: "错误码");

            migrationBuilder.AddColumn<string>(
                name: "ErrorMessage",
                table: "BusinessFlows",
                type: "TEXT",
                nullable: true,
                comment: "错误信息");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ErrorCode",
                table: "PageEvents");

            migrationBuilder.DropColumn(
                name: "ErrorMessage",
                table: "PageEvents");

            migrationBuilder.DropColumn(
                name: "ErrorCode",
                table: "BusinessFlows");

            migrationBuilder.DropColumn(
                name: "ErrorMessage",
                table: "BusinessFlows");
        }
    }
}
