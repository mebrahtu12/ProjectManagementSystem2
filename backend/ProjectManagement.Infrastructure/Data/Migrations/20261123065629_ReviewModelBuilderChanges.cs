using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectManagement.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReviewModelBuilderChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_task_watchers_TaskId",
                table: "task_watchers");

            migrationBuilder.DropIndex(
                name: "IX_task_assignees_TaskId",
                table: "task_assignees");

            migrationBuilder.DropIndex(
                name: "IX_saved_views_ProjectId",
                table: "saved_views");

            migrationBuilder.DropIndex(
                name: "IX_goal_task_links_GoalId",
                table: "goal_task_links");

            migrationBuilder.DropIndex(
                name: "IX_custom_field_values_TaskId",
                table: "custom_field_values");

            migrationBuilder.DropIndex(
                name: "IX_custom_field_definitions_ProjectId",
                table: "custom_field_definitions");

            migrationBuilder.DropIndex(
                name: "IX_boards_ProjectId",
                table: "boards");

            migrationBuilder.DropIndex(
                name: "IX_board_tasks_BoardId",
                table: "board_tasks");

            migrationBuilder.DropIndex(
                name: "IX_board_tasks_ColumnId",
                table: "board_tasks");

            migrationBuilder.DropIndex(
                name: "IX_board_columns_BoardId",
                table: "board_columns");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_board_columns_Id_BoardId",
                table: "board_columns",
                columns: new[] { "Id", "BoardId" });

            migrationBuilder.CreateIndex(
                name: "IX_task_watchers_TaskId_UserId",
                table: "task_watchers",
                columns: new[] { "TaskId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_task_assignees_TaskId_ProjectMemberId",
                table: "task_assignees",
                columns: new[] { "TaskId", "ProjectMemberId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_saved_views_ProjectId_OwnerId",
                table: "saved_views",
                columns: new[] { "ProjectId", "OwnerId" });

            migrationBuilder.CreateIndex(
                name: "IX_goal_task_links_GoalId_TaskId",
                table: "goal_task_links",
                columns: new[] { "GoalId", "TaskId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_custom_field_values_TaskId_FieldDefinitionId",
                table: "custom_field_values",
                columns: new[] { "TaskId", "FieldDefinitionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_custom_field_definitions_ProjectId_Name",
                table: "custom_field_definitions",
                columns: new[] { "ProjectId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_boards_ProjectId_Name",
                table: "boards",
                columns: new[] { "ProjectId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_board_tasks_BoardId_ColumnId_Rank",
                table: "board_tasks",
                columns: new[] { "BoardId", "ColumnId", "Rank" });

            migrationBuilder.CreateIndex(
                name: "IX_board_tasks_BoardId_TaskId",
                table: "board_tasks",
                columns: new[] { "BoardId", "TaskId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_board_tasks_ColumnId_BoardId",
                table: "board_tasks",
                columns: new[] { "ColumnId", "BoardId" });

            migrationBuilder.CreateIndex(
                name: "IX_board_columns_BoardId_SortOrder",
                table: "board_columns",
                columns: new[] { "BoardId", "SortOrder" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_board_tasks_board_columns_ColumnId_BoardId",
                table: "board_tasks",
                columns: new[] { "ColumnId", "BoardId" },
                principalTable: "board_columns",
                principalColumns: new[] { "Id", "BoardId" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_board_tasks_board_columns_ColumnId_BoardId",
                table: "board_tasks");

            migrationBuilder.DropIndex(
                name: "IX_task_watchers_TaskId_UserId",
                table: "task_watchers");

            migrationBuilder.DropIndex(
                name: "IX_task_assignees_TaskId_ProjectMemberId",
                table: "task_assignees");

            migrationBuilder.DropIndex(
                name: "IX_saved_views_ProjectId_OwnerId",
                table: "saved_views");

            migrationBuilder.DropIndex(
                name: "IX_goal_task_links_GoalId_TaskId",
                table: "goal_task_links");

            migrationBuilder.DropIndex(
                name: "IX_custom_field_values_TaskId_FieldDefinitionId",
                table: "custom_field_values");

            migrationBuilder.DropIndex(
                name: "IX_custom_field_definitions_ProjectId_Name",
                table: "custom_field_definitions");

            migrationBuilder.DropIndex(
                name: "IX_boards_ProjectId_Name",
                table: "boards");

            migrationBuilder.DropIndex(
                name: "IX_board_tasks_BoardId_ColumnId_Rank",
                table: "board_tasks");

            migrationBuilder.DropIndex(
                name: "IX_board_tasks_BoardId_TaskId",
                table: "board_tasks");

            migrationBuilder.DropIndex(
                name: "IX_board_tasks_ColumnId_BoardId",
                table: "board_tasks");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_board_columns_Id_BoardId",
                table: "board_columns");

            migrationBuilder.DropIndex(
                name: "IX_board_columns_BoardId_SortOrder",
                table: "board_columns");

            migrationBuilder.CreateIndex(
                name: "IX_task_watchers_TaskId",
                table: "task_watchers",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_task_assignees_TaskId",
                table: "task_assignees",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_saved_views_ProjectId",
                table: "saved_views",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_goal_task_links_GoalId",
                table: "goal_task_links",
                column: "GoalId");

            migrationBuilder.CreateIndex(
                name: "IX_custom_field_values_TaskId",
                table: "custom_field_values",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_custom_field_definitions_ProjectId",
                table: "custom_field_definitions",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_boards_ProjectId",
                table: "boards",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_board_tasks_BoardId",
                table: "board_tasks",
                column: "BoardId");

            migrationBuilder.CreateIndex(
                name: "IX_board_tasks_ColumnId",
                table: "board_tasks",
                column: "ColumnId");

            migrationBuilder.CreateIndex(
                name: "IX_board_columns_BoardId",
                table: "board_columns",
                column: "BoardId");
        }
    }
}
