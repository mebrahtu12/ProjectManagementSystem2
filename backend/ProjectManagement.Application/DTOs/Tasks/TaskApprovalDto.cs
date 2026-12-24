using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Tasks;

public class TaskApprovalActionDto
{
    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;
}

public class NotificationDto
{
    public Guid Id { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? TaskId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
