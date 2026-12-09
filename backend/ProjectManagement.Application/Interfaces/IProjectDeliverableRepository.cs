
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectDeliverableRepository
{
    Task AddAsync(ProjectDeliverable deliverable);

    Task<IReadOnlyList<ProjectDeliverable>> GetByMilestoneIdAsync(
        Guid milestoneId);

    Task<ProjectDeliverable?> GetByIdAndMilestoneAsync(
        Guid milestoneId,
        Guid deliverableId);

    Task RemoveAsync(ProjectDeliverable deliverable);
}
