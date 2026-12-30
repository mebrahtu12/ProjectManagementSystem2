
using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {

    }

    // Organization, identity and access
    public DbSet<User> Users => Set<User>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<OrganizationMember> OrganizationMembers => Set<OrganizationMember>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<MemberRole> MemberRoles => Set<MemberRole>();
    public DbSet<ResourcePermission> ResourcePermissions => Set<ResourcePermission>();
    public DbSet<SsoConnection> SsoConnections => Set<SsoConnection>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // Project planning
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<ProjectPhase> ProjectPhases => Set<ProjectPhase>();
    public DbSet<ProjectMilestone> ProjectMilestones => Set<ProjectMilestone>();
    public DbSet<ProjectDeliverable> ProjectDeliverables => Set<ProjectDeliverable>();
    public DbSet<ProjectGoal> ProjectGoals => Set<ProjectGoal>();

    // Tasks and workflows
    public DbSet<taskStatus> TaskStatuses => Set<taskStatus>();
    public DbSet<TaskPriority> TaskPriorities => Set<TaskPriority>();
    public DbSet<WorkflowTransition> WorkflowTransitions => Set<WorkflowTransition>();
    public DbSet<Tasks> Tasks => Set<Tasks>();
    public DbSet<TaskDependency> TaskDependencies => Set<TaskDependency>();
    public DbSet<Label> Labels => Set<Label>();
    public DbSet<TaskLabel> TaskLabels => Set<TaskLabel>();
    public DbSet<TaskWatcher> TaskWatchers => Set<TaskWatcher>();
    public DbSet<CustomFieldDefinition> CustomFieldDefinitions => Set<CustomFieldDefinition>();
    public DbSet<CustomFieldValue> CustomFieldValues => Set<CustomFieldValue>();
    public DbSet<Board> Boards => Set<Board>();
    public DbSet<BoardColumn> BoardColumns => Set<BoardColumn>();
    public DbSet<BoardTask> BoardTasks => Set<BoardTask>();
    public DbSet<Sprint> Sprints => Set<Sprint>();
    public DbSet<SprintTask> SprintTasks => Set<SprintTask>();
    public DbSet<SprintReport> SprintReports => Set<SprintReport>();
    public DbSet<ProjectRetrospective> ProjectRetrospectives => Set<ProjectRetrospective>();
    public DbSet<GoalTaskLink> GoalTaskLinks => Set<GoalTaskLink>();
    public DbSet<ProjectBaseline> ProjectBaselines => Set<ProjectBaseline>();
    public DbSet<BaselineItem> BaselineItems => Set<BaselineItem>();
    public DbSet<SavedView> SavedViews => Set<SavedView>();
    public DbSet<TaskAssignee> TaskAssignees => Set<TaskAssignee>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<OrganizationSettings> OrganizationSettings => Set<OrganizationSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
        typeof(AppDbContext).Assembly);

        // Match the table names in the ER diagram.
        modelBuilder.Entity<User>().ToTable("users");
        // Settings columns: database defaults so existing users keep
        // notifications on and valid preferences after the migration
        // (EF would otherwise default booleans to false, strings to "").
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(x => x.SessionVersion).HasDefaultValue(1);
            entity.Property(x => x.NotifyApprovalRequests).HasDefaultValue(true);
            entity.Property(x => x.NotifySentBack).HasDefaultValue(true);
            entity.Property(x => x.NotifyConfirmed).HasDefaultValue(true);
            entity.Property(x => x.DefaultLandingPage).HasDefaultValue("Projects");
            entity.Property(x => x.DateFormat).HasDefaultValue("yyyy-MM-dd");
            entity.Property(x => x.TimeFormat).HasDefaultValue("24h");
        });
        modelBuilder.Entity<Organization>().ToTable("organizations");
        modelBuilder.Entity<OrganizationSettings>(entity =>
        {
            entity.ToTable("organization_settings");
            entity.HasIndex(x => x.OrganizationId).IsUnique();
            entity.HasOne<Organization>().WithMany()
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<OrganizationMember>().ToTable("organization_members");
        modelBuilder.Entity<Team>().ToTable("teams");
        modelBuilder.Entity<Team>()
                                .HasAlternateKey(team => new
                                {
                                    team.Id,
                                    team.OrganizationId
                                });
        modelBuilder.Entity<TeamMember>().ToTable("team_members");

        modelBuilder.Entity<TeamMember>(entity =>
        {
            entity.HasKey(member => member.Id);

            // Organization relationship
            entity.HasOne<Organization>()
                .WithMany()
                .HasForeignKey(member => member.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // User relationship
            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(member => member.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Team relationship: ensure the team belongs to this organization
            entity.HasOne<Team>()
                .WithMany()
                .HasForeignKey(member => new
                {
                    member.TeamId,
                    member.OrganizationId
                })
                .HasPrincipalKey(team => new
                {
                    team.Id,
                    team.OrganizationId
                })
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(member => new
            {
                member.TeamId,
                member.UserId
            }).IsUnique();

            entity.HasIndex(member => member.OrganizationId);
        });
        modelBuilder.Entity<TaskAssignee>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.HasOne<Tasks>()
                .WithMany()
                .HasForeignKey(a => a.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<ProjectMember>()
                .WithMany()
                .HasForeignKey(a => a.ProjectMemberId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(a => new
            {
                a.TaskId,
                a.ProjectMemberId
            }).IsUnique();
        });
        modelBuilder.Entity<TaskWatcher>(entity =>
        {
            entity.HasKey(w => w.Id);

            entity.HasOne<Tasks>()
                .WithMany()
                .HasForeignKey(w => w.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(w => new
            {
                w.TaskId,
                w.UserId
            }).IsUnique();
        });
        modelBuilder.Entity<CustomFieldDefinition>(entity =>
        {
            entity.HasKey(d => d.Id);

            entity.HasOne<Project>()
                .WithMany()
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(d => new
            {
                d.ProjectId,
                d.Name
            }).IsUnique();
        });
        // Board configuration
        modelBuilder.Entity<Board>(entity =>
        {
            entity.HasKey(b => b.Id);

            entity.HasOne<Project>()
                .WithMany()
                .HasForeignKey(b => b.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(b => new
            {
                b.ProjectId,
                b.Name
            }).IsUnique();
        });

        // BoardColumn configuration
        modelBuilder.Entity<BoardColumn>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.HasOne<Board>()
                .WithMany()
                .HasForeignKey(c => c.BoardId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<taskStatus>()
                .WithMany()
                .HasForeignKey(c => c.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Required to enforce that a board task's column
            // belongs to the same board.
            entity.HasAlternateKey(c => new
            {
                c.Id,
                c.BoardId
            });

            entity.HasIndex(c => new
            {
                c.BoardId,
                c.SortOrder
            }).IsUnique();
        });

        // BoardTask configuration
        modelBuilder.Entity<BoardTask>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.HasOne<Board>()
                .WithMany()
                .HasForeignKey(t => t.BoardId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Tasks>()
                .WithMany()
                .HasForeignKey(t => t.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ensures the selected column belongs to the same board.
            entity.HasOne<BoardColumn>()
                .WithMany()
                .HasForeignKey(t => new
                {
                    t.ColumnId,
                    t.BoardId
                })
                .HasPrincipalKey(c => new
                {
                    c.Id,
                    c.BoardId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // A task can appear only once on the same board.
            entity.HasIndex(t => new
            {
                t.BoardId,
                t.TaskId
            }).IsUnique();

            entity.HasIndex(t => new
            {
                t.BoardId,
                t.ColumnId,
                t.Rank
            });
        });

        modelBuilder.Entity<CustomFieldValue>(entity =>
        {
            entity.HasKey(v => v.Id);

            entity.HasOne<Tasks>()
                .WithMany()
                .HasForeignKey(v => v.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<CustomFieldDefinition>()
                .WithMany()
                .HasForeignKey(v => v.FieldDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(v => new
            {
                v.TaskId,
                v.FieldDefinitionId
            }).IsUnique();
        });
        modelBuilder.Entity<ProjectRetrospective>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.HasOne<Project>()
                .WithMany()
                .HasForeignKey(r => r.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Sprint>()
                .WithMany()
                .HasForeignKey(r => r.SprintId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(r => r.ProjectId);

            entity.HasIndex(r => r.SprintId);
        });
        modelBuilder.Entity<GoalTaskLink>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne<ProjectGoal>()
                .WithMany()
                .HasForeignKey(x => x.GoalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Tasks>()
                .WithMany()
                .HasForeignKey(x => x.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new
            {
                x.GoalId,
                x.TaskId
            }).IsUnique();
        });
        modelBuilder.Entity<SavedView>(entity =>
        {
            entity.HasKey(v => v.Id);

            entity.HasOne<Project>()
                .WithMany()
                .HasForeignKey(v => v.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(v => v.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(v => new
            {
                v.ProjectId,
                v.OwnerId
            });
        });
        modelBuilder.Entity<Role>().ToTable("roles");
        modelBuilder.Entity<Permission>().ToTable("permissions");
        modelBuilder.Entity<RolePermission>().ToTable("role_permissions");
        modelBuilder.Entity<MemberRole>().ToTable("member_roles");
        modelBuilder.Entity<ResourcePermission>().ToTable("resource_permissions");
        modelBuilder.Entity<SsoConnection>().ToTable("sso_connections");
        modelBuilder.Entity<ApiKey>().ToTable("api_keys");
        modelBuilder.Entity<AuditLog>().ToTable("audit_logs");

        modelBuilder.Entity<Project>().ToTable("projects");
        modelBuilder.Entity<ProjectMember>().ToTable("project_members");
        modelBuilder.Entity<ProjectPhase>().ToTable("project_phases");
        modelBuilder.Entity<ProjectMilestone>().ToTable("project_milestones");
        modelBuilder.Entity<ProjectDeliverable>().ToTable("project_deliverables");
        modelBuilder.Entity<ProjectGoal>().ToTable("project_goals");

        modelBuilder.Entity<taskStatus>().ToTable("task_statuses");
        modelBuilder.Entity<TaskPriority>().ToTable("task_priorities");
        modelBuilder.Entity<WorkflowTransition>().ToTable("workflow_transitions");
        modelBuilder.Entity<Tasks>().ToTable("tasks");
        modelBuilder.Entity<TaskDependency>().ToTable("task_dependencies");
        modelBuilder.Entity<Label>().ToTable("labels");
        modelBuilder.Entity<TaskLabel>().ToTable("task_labels");
        modelBuilder.Entity<TaskWatcher>().ToTable("task_watchers");
        modelBuilder.Entity<CustomFieldDefinition>().ToTable("custom_field_definitions");
        modelBuilder.Entity<CustomFieldValue>().ToTable("custom_field_values");
        modelBuilder.Entity<Board>().ToTable("boards");
        modelBuilder.Entity<BoardColumn>().ToTable("board_columns");
        modelBuilder.Entity<BoardTask>().ToTable("board_tasks");
        modelBuilder.Entity<Sprint>().ToTable("sprints");
        modelBuilder.Entity<SprintTask>().ToTable("sprint_tasks");
        modelBuilder.Entity<SprintReport>().ToTable("sprint_reports");
        modelBuilder.Entity<ProjectRetrospective>().ToTable("project_retrospectives");
        modelBuilder.Entity<GoalTaskLink>().ToTable("goal_task_links");
        modelBuilder.Entity<ProjectBaseline>().ToTable("project_baselines");
        modelBuilder.Entity<BaselineItem>().ToTable("baseline_items");
        modelBuilder.Entity<SavedView>().ToTable("saved_views");
        modelBuilder.Entity<TaskAssignee>().ToTable("task_assignees");

        // PostgreSQL JSONB columns from the ER diagram.
        modelBuilder.Entity<SsoConnection>()
            .Property(x => x.Config).HasColumnType("jsonb");

        modelBuilder.Entity<ApiKey>()
            .Property(x => x.Scopes).HasColumnType("jsonb");

        modelBuilder.Entity<AuditLog>()
            .Property(x => x.Metadata).HasColumnType("jsonb");

        modelBuilder.Entity<WorkflowTransition>()
            .Property(x => x.Conditions).HasColumnType("jsonb");

        modelBuilder.Entity<CustomFieldDefinition>()
            .Property(x => x.Options).HasColumnType("jsonb");

        modelBuilder.Entity<CustomFieldValue>()
            .Property(x => x.Value).HasColumnType("jsonb");

        modelBuilder.Entity<SavedView>()
            .Property(x => x.FilterJson).HasColumnType("jsonb");
    }
}
