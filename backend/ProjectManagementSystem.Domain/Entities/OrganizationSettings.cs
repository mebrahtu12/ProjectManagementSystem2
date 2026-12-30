namespace ProjectManagementSystem.Domain.Entities;

public class OrganizationSettings
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrganizationId { get; set; }

    // Workspace defaults (Owner/Admin edit, members view).
    public string Timezone { get; set; } = "Africa/Addis_Ababa";
    public string WeekStart { get; set; } = "Monday";
    public string WorkingDays { get; set; } = "Monday,Tuesday,Wednesday,Thursday,Friday";
    public int DefaultSprintLengthDays { get; set; } = 14;

    // Project defaults applied to every newly created project.
    // One item per line: Name|Category|SortOrder for statuses,
    // Name|Color for priorities and labels.
    public string DefaultTaskStatuses { get; set; } =
        "To do|ToDo|1\nIn progress|InProgress|2\nDone|Done|3";
    public string DefaultTaskPriorities { get; set; } =
        "Low|#64748b\nNormal|#6366f1\nHigh|#f59e0b\nUrgent|#ef4444";
    public string DefaultLabels { get; set; } =
        "Bug|#ef4444\nFeature|#22c55e\nImprovement|#38bdf8";

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
