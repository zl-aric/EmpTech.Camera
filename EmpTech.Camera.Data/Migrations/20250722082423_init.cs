using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmpTech.Camera.Data.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false, comment: "系统设置表唯一识别ID")
                        .Annotation("Sqlite:Autoincrement", true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, comment: "用户名"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true, comment: "用户描述"),
                    PassWord = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false, comment: "密码"),
                    InvalidState = table.Column<bool>(type: "INTEGER", nullable: false, comment: "失效状态，ture：已失效，false 未失效")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Accounts");
        }
    }
}
