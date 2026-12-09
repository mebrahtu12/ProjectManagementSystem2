
namespace ProjectManagement.Application.Constants;

public static class DefaultPermissions
{
    public static readonly IReadOnlyDictionary<string, string> All =
        new Dictionary<string, string>
        {
            [PermissionCodes.OrganizationRead] =
                "View organization information",

            [PermissionCodes.OrganizationUpdate] =
                "Update organization information",

            [PermissionCodes.OrganizationDelete] =
                "Delete the organization",

            [PermissionCodes.MembersRead] =
                "View organization members",

            [PermissionCodes.MembersManage] =
                "Add, update, and remove organization members",

            [PermissionCodes.TeamsRead] =
                "View organization teams",

            [PermissionCodes.TeamsManage] =
                "Create, update, and delete teams",

            [PermissionCodes.ProjectsRead] =
                "View organization projects",

            [PermissionCodes.ProjectsManage] =
                "Create, update, and delete projects",

            [PermissionCodes.TasksRead] =
                "View project tasks",

            [PermissionCodes.TasksManage] =
                "Create, update, and delete tasks"
        };
}
