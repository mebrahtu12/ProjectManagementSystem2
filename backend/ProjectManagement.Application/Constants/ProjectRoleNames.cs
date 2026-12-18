namespace ProjectManagement.Application.Constants;

public static class ProjectRoleNames
{
    public const string ProjectManager = "ProjectManager";
    public const string TeamLead = "TeamLead";
    public const string Member = "Member";

    public static string Normalize(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new InvalidOperationException(
                "A project role is required.");

        var normalized = role.Trim();

        if (string.Equals(
                normalized, ProjectManager,
                StringComparison.OrdinalIgnoreCase))
            return ProjectManager;

        if (string.Equals(
                normalized, TeamLead,
                StringComparison.OrdinalIgnoreCase))
            return TeamLead;

        if (string.Equals(
                normalized, Member,
                StringComparison.OrdinalIgnoreCase))
            return Member;

        throw new InvalidOperationException(
            $"Invalid project role '{role}'. " +
            $"Allowed roles: {ProjectManager}, {TeamLead}, {Member}.");
    }
}