using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectManagement.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DateFormat",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "yyyy-MM-dd");

            migrationBuilder.AddColumn<string>(
                name: "DefaultLandingPage",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "Projects");

            migrationBuilder.AddColumn<bool>(
                name: "NotifyApprovalRequests",
                table: "users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "NotifyConfirmed",
                table: "users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "NotifySentBack",
                table: "users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PasswordChangedAt",
                table: "users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SessionVersion",
                table: "users",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "TimeFormat",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "24h");

            migrationBuilder.CreateTable(
                name: "organization_settings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Timezone = table.Column<string>(type: "text", nullable: false),
                    WeekStart = table.Column<string>(type: "text", nullable: false),
                    WorkingDays = table.Column<string>(type: "text", nullable: false),
                    DefaultSprintLengthDays = table.Column<int>(type: "integer", nullable: false),
                    DefaultTaskStatuses = table.Column<string>(type: "text", nullable: false),
                    DefaultTaskPriorities = table.Column<string>(type: "text", nullable: false),
                    DefaultLabels = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization_settings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_organization_settings_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_organization_settings_OrganizationId",
                table: "organization_settings",
                column: "OrganizationId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "organization_settings");

            migrationBuilder.DropColumn(
                name: "DateFormat",
                table: "users");

            migrationBuilder.DropColumn(
                name: "DefaultLandingPage",
                table: "users");

            migrationBuilder.DropColumn(
                name: "NotifyApprovalRequests",
                table: "users");

            migrationBuilder.DropColumn(
                name: "NotifyConfirmed",
                table: "users");

            migrationBuilder.DropColumn(
                name: "NotifySentBack",
                table: "users");

            migrationBuilder.DropColumn(
                name: "PasswordChangedAt",
                table: "users");

            migrationBuilder.DropColumn(
                name: "SessionVersion",
                table: "users");

            migrationBuilder.DropColumn(
                name: "TimeFormat",
                table: "users");
        }
    }
}
