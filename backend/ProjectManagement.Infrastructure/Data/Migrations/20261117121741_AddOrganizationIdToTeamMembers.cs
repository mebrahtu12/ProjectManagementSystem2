using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectManagement.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationIdToTeamMembers : Migration
    {
        /// <inheritdoc />
           protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "team_members",
                type: "uuid",
                nullable: false);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_teams_Id_OrganizationId",
                table: "teams",
                columns: new[] { "Id", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_team_members_OrganizationId",
                table: "team_members",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_team_members_TeamId_OrganizationId",
                table: "team_members",
                columns: new[] { "TeamId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_team_members_TeamId_UserId",
                table: "team_members",
                columns: new[] { "TeamId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_team_members_UserId",
                table: "team_members",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_team_members_organizations_OrganizationId",
                table: "team_members",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_team_members_teams_TeamId_OrganizationId",
                table: "team_members",
                columns: new[] { "TeamId", "OrganizationId" },
                principalTable: "teams",
                principalColumns: new[] { "Id", "OrganizationId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_team_members_users_UserId",
                table: "team_members",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_team_members_organizations_OrganizationId",
                table: "team_members");

            migrationBuilder.DropForeignKey(
                name: "FK_team_members_teams_TeamId_OrganizationId",
                table: "team_members");

            migrationBuilder.DropForeignKey(
                name: "FK_team_members_users_UserId",
                table: "team_members");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_teams_Id_OrganizationId",
                table: "teams");

            migrationBuilder.DropIndex(
                name: "IX_team_members_OrganizationId",
                table: "team_members");

            migrationBuilder.DropIndex(
                name: "IX_team_members_TeamId_OrganizationId",
                table: "team_members");

            migrationBuilder.DropIndex(
                name: "IX_team_members_TeamId_UserId",
                table: "team_members");

            migrationBuilder.DropIndex(
                name: "IX_team_members_UserId",
                table: "team_members");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "team_members");
        }
    }
}
