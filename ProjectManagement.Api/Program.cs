

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProjectManagement.Application.DTOs.Authentication;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Services;
using ProjectManagement.Infrastructure.Data;
using ProjectManagement.Infrastructure.Repositories;
using ProjectManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ProjectManagement.Api.Authorization;
using ProjectManagement.Application.Constants;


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

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Application Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IOrganizationMemberService, OrganizationMemberService>();
builder.Services.AddScoped< IOrganizationAuthorizationService,OrganizationAuthorizationService>();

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
