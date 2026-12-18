

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Services;
using ProjectManagement.Infrastructure.Data;
using ProjectManagement.Infrastructure.Repositories;
using ProjectManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ProjectManagement.Api.Authorization;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.Interfaces.Repositories;
using ProjectManagement.Application.Interfaces.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string was not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrganizationRepository, OrganizationRepository>();
builder.Services.AddScoped<IOrganizationMemberRepository,OrganizationMemberRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IMemberRoleRepository,MemberRoleRepository>();
builder.Services.AddScoped<IPermissionRepository,PermissionRepository>();
builder.Services.AddScoped<IRolePermissionRepository,RolePermissionRepository>();
builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<ITeamMemberRepository, TeamMemberRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

builder.Services.AddScoped<
    IBaselineItemRepository,
    BaselineItemRepository>();

builder.Services.AddScoped<
    ITaskStatusRepository,
    TaskStatusRepository>();
builder.Services.AddScoped<
    ITaskPriorityRepository,
    TaskPriorityRepository>();

builder.Services.AddScoped<
    IWorkflowTransitionRepository,
    WorkflowTransitionRepository>();
// Task Dependencies
builder.Services.AddScoped<
    ITaskDependencyRepository,
    TaskDependencyRepository>();

builder.Services.AddScoped<
    ITaskDependencyService,
    TaskDependencyService>();

// Labels
builder.Services.AddScoped<
    ILabelRepository,
    LabelRepository>();

builder.Services.AddScoped<
    ILabelService,
    LabelService>();

builder.Services.AddScoped<
    ISprintReportRepository,
    SprintReportRepository>();

builder.Services.AddScoped<
    ISprintReportService,
    SprintReportService>();

// Task Labels
builder.Services.AddScoped<
    ITaskLabelRepository,
    TaskLabelRepository>();

builder.Services.AddScoped<
    ITaskLabelService,
    TaskLabelService>();

builder.Services.AddScoped<
    ITaskAssigneeRepository,
    TaskAssigneeRepository>();

builder.Services.AddScoped<
    ITaskAssigneeService,
    TaskAssigneeService>();
builder.Services.AddScoped<
    ICustomFieldDefinitionRepository,
    CustomFieldDefinitionRepository>();

builder.Services.AddScoped<
    ICustomFieldDefinitionService,
    CustomFieldDefinitionService>();

builder.Services.AddScoped<
    ICustomFieldValueRepository,
    CustomFieldValueRepository>();

builder.Services.AddScoped<
    ICustomFieldValueService,
    CustomFieldValueService>();
builder.Services.AddScoped<
    IProjectRetrospectiveRepository,
    ProjectRetrospectiveRepository>();

builder.Services.AddScoped<
    IProjectRetrospectiveService,
    ProjectRetrospectiveService>();
builder.Services.AddScoped<
    IGoalTaskLinkRepository,
    GoalTaskLinkRepository>();

builder.Services.AddScoped<
    IGoalTaskLinkService,
    GoalTaskLinkService>();

builder.Services.AddScoped<
    ISavedViewRepository,
    SavedViewRepository>();

builder.Services.AddScoped<
    ISavedViewService,
    SavedViewService>();
builder.Services.AddScoped<
    IResourcePermissionRepository,
    ResourcePermissionRepository>();

builder.Services.AddScoped<
    IResourcePermissionService,
    ResourcePermissionService>();

builder.Services.AddScoped<
    IApiKeyRepository,
    ApiKeyRepository>();

builder.Services.AddScoped<
    IApiKeyService,
    ApiKeyService>();
// SSO Connections

builder.Services.AddScoped<
    ISsoConnectionRepository,
    SsoConnectionRepository>();

builder.Services.AddScoped<
    ISsoConnectionService,
    SsoConnectionService>();

// Audit Logs
builder.Services.AddScoped<
    IAuditLogRepository,
    AuditLogRepository>();

builder.Services.AddScoped<
    IAuditLogService,
    AuditLogService>();

// Project Phases
builder.Services.AddScoped<
    IProjectPhaseRepository,
    ProjectPhaseRepository>();

builder.Services.AddScoped<
    IProjectPhaseService,
    ProjectPhaseService>();


builder.Services.AddScoped<ITaskWatcherRepository, TaskWatcherRepository>();
builder.Services.AddScoped<ITaskWatcherService, TaskWatcherService>();
// Board repositories
builder.Services.AddScoped<IBoardRepository, BoardRepository>();
builder.Services.AddScoped<IBoardColumnRepository, BoardColumnRepository>();
builder.Services.AddScoped<IBoardTaskRepository, BoardTaskRepository>();

// Board services
builder.Services.AddScoped<IBoardService, BoardService>();
builder.Services.AddScoped<IBoardColumnService, BoardColumnService>();
builder.Services.AddScoped<IBoardTaskService, BoardTaskService>();


// Sprints
builder.Services.AddScoped<ISprintRepository, SprintRepository>();
builder.Services.AddScoped<ISprintService, SprintService>();

// Sprint Tasks
builder.Services.AddScoped<ISprintTaskRepository, SprintTaskRepository>();
builder.Services.AddScoped<ISprintTaskService, SprintTaskService>();
// Project milestones
builder.Services.AddScoped<IProjectMilestoneRepository,ProjectMilestoneRepository>();
// Project deliverables
builder.Services.AddScoped<IProjectDeliverableRepository,ProjectDeliverableRepository>();

builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IProjectMilestoneService,ProjectMilestoneService>();
builder.Services.AddScoped<ITaskStatusService,TaskStatusService>();
builder.Services.AddScoped<ITaskPriorityService,TaskPriorityService>();
builder.Services.AddScoped<IProjectDeliverableService,ProjectDeliverableService>();

// Project management
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
// Project members
builder.Services.AddScoped<IProjectMemberRepository, ProjectMemberRepository>();
builder.Services.AddScoped<IProjectBaselineRepository,ProjectBaselineRepository>();
builder.Services.AddScoped<IProjectGoalRepository,ProjectGoalRepository>();
// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Application Services
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IOrganizationMemberService, OrganizationMemberService>();
builder.Services.AddScoped<IOrganizationAuthorizationService,OrganizationAuthorizationService>();
builder.Services.AddScoped<ITeamMemberService,TeamMemberService>();
builder.Services.AddScoped<IProjectMemberService,ProjectMemberService>();
builder.Services.AddScoped<IProjectBaselineService,ProjectBaselineService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IWorkflowTransitionService,WorkflowTransitionService>();
builder.Services.AddScoped<IProjectGoalService,ProjectGoalService>();
// Authentication service
builder.Services.AddScoped<IAuthService, AuthenticationService>();

// Password hashing
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped< IAuthorizationHandler,PermissionAuthorizationHandler>();

// JWT configuration
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("JWT secret is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT issuer is missing.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT audience is missing.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSecret)),

            ClockSkew = TimeSpan.Zero
        };
    });


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        PermissionCodes.OrganizationRead,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.OrganizationRead)));

    options.AddPolicy(
        PermissionCodes.OrganizationUpdate,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.OrganizationUpdate)));

    options.AddPolicy(
        PermissionCodes.OrganizationDelete,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.OrganizationDelete)));

    options.AddPolicy(
        PermissionCodes.MembersRead,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.MembersRead)));

    options.AddPolicy(
        PermissionCodes.MembersManage,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.MembersManage)));

    options.AddPolicy(
        PermissionCodes.TeamsRead,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.TeamsRead)));

    options.AddPolicy(
        PermissionCodes.TeamsManage,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.TeamsManage)));

    options.AddPolicy(
        PermissionCodes.ProjectsRead,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.ProjectsRead)));

    options.AddPolicy(
        PermissionCodes.ProjectsManage,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.ProjectsManage)));

    options.AddPolicy(
        PermissionCodes.TasksRead,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.TasksRead)));

    options.AddPolicy(
        PermissionCodes.TasksManage,
        policy => policy.Requirements.Add(
            new PermissionRequirement(
                PermissionCodes.TasksManage)));
});



// CORS configuration for Angular frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Convert service-level authorization failures into HTTP 403 responses.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (UnauthorizedAccessException)
    {
        if (context.Response.HasStarted)
        {
            throw;
        }

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status403Forbidden;

        await context.Response.WriteAsJsonAsync(new
        {
            status = StatusCodes.Status403Forbidden,
            title = "Forbidden",
            detail = "You do not have permission to perform this action."
        });
    }
    catch (InvalidOperationException ex)
    {
        if (context.Response.HasStarted)
        {
            throw;
        }

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status409Conflict;

        await context.Response.WriteAsJsonAsync(new
        {
            status = StatusCodes.Status409Conflict,
            title = "Conflict",
            detail = ex.Message
        });
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AngularFrontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
