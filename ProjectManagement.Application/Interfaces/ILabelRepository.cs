
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ILabelRepository
{
    Task AddAsync(Label label);

    Task<IReadOnlyList<Label>> GetByProjectIdAsync(Guid projectId);

    Task<Label?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid labelId);

    Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeLabelId = null);

    Task<bool> HasAssignmentsAsync(Guid labelId);

    Task RemoveAsync(Label label);
}

