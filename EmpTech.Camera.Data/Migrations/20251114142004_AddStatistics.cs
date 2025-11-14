using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmpTech.Camera.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStatistics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BusinessFlows",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false, comment: "系统设置表唯一识别ID")
                        .Annotation("Sqlite:Autoincrement", true),
                    AuthType = table.Column<int>(type: "INTEGER", nullable: false, comment: "认证方式"),
                    BusinessType = table.Column<int>(type: "INTEGER", nullable: false, comment: "业务类型"),
                    StartTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "开始时间"),
                    EndTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "结束时间"),
                    Duration = table.Column<double>(type: "REAL", nullable: false, comment: "持续时长"),
                    FlowState = table.Column<int>(type: "INTEGER", nullable: false, comment: "流程状态"),
                    InvalidState = table.Column<bool>(type: "INTEGER", nullable: false, comment: "失效状态，ture：已失效，false 未失效"),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "创建时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessFlows", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PageVisits",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false, comment: "系统设置表唯一识别ID")
                        .Annotation("Sqlite:Autoincrement", true),
                    PageName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, comment: "页面名称"),
                    EnterTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "进入时间"),
                    LeaveTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "离开时间"),
                    Duration = table.Column<double>(type: "REAL", nullable: false, comment: "持续时长"),
                    FlowId = table.Column<long>(type: "INTEGER", nullable: false, comment: "流程ID"),
                    InvalidState = table.Column<bool>(type: "INTEGER", nullable: false, comment: "失效状态，ture：已失效，false 未失效"),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "创建时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PageVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PageVisits_BusinessFlows_FlowId",
                        column: x => x.FlowId,
                        principalTable: "BusinessFlows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PageEvents",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false, comment: "系统设置表唯一识别ID")
                        .Annotation("Sqlite:Autoincrement", true),
                    EventName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, comment: "事件名称"),
                    EventStartTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "开始时间"),
                    EventEndTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "结束时间"),
                    EventState = table.Column<int>(type: "INTEGER", nullable: false, comment: "事件状态"),
                    Duration = table.Column<double>(type: "REAL", nullable: false, comment: "事件时长"),
                    PageId = table.Column<long>(type: "INTEGER", nullable: false, comment: "页面ID"),
                    InvalidState = table.Column<bool>(type: "INTEGER", nullable: false, comment: "失效状态，ture：已失效，false 未失效"),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "创建时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PageEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PageEvents_PageVisits_PageId",
                        column: x => x.PageId,
                        principalTable: "PageVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PageEvents_PageId",
                table: "PageEvents",
                column: "PageId");

            migrationBuilder.CreateIndex(
                name: "IX_PageVisits_FlowId",
                table: "PageVisits",
                column: "FlowId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PageEvents");

            migrationBuilder.DropTable(
                name: "PageVisits");

            migrationBuilder.DropTable(
                name: "BusinessFlows");
        }
    }
}
