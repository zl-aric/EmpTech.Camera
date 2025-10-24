using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmpTech.Camera.Data.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BusinessNoRecords",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false, comment: "系统设置表唯一识别ID")
                        .Annotation("Sqlite:Autoincrement", true),
                    Key = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, comment: "关键字,可以是日期yyyyMMdd格式或者是证件号码"),
                    Value = table.Column<int>(type: "INTEGER", maxLength: 50, nullable: false, comment: "自增序列号"),
                    InvalidState = table.Column<bool>(type: "INTEGER", nullable: false, comment: "失效状态，ture：已失效，false 未失效"),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "创建时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessNoRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TakePhotoRecords",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false, comment: "系统设置表唯一识别ID")
                        .Annotation("Sqlite:Autoincrement", true),
                    DocumentNo = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, comment: "证件号码"),
                    InvalidState = table.Column<bool>(type: "INTEGER", nullable: false, comment: "失效状态，ture：已失效，false 未失效"),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "创建时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakePhotoRecords", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessNoRecords");

            migrationBuilder.DropTable(
                name: "TakePhotoRecords");
        }
    }
}
