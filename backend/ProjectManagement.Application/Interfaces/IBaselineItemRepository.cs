using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IBaselineItemRepository
{
    Task AddRangeAsync(
        IEnumerable<BaselineItem> items);

    Task<IReadOnlyList<BaselineItem>> GetByBaselineIdAsync(
        Guid baselineId);

    Task RemoveByBaselineIdAsync(Guid baselineId);
}
