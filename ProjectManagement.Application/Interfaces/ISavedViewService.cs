using ProjectManagement.Application.DTOs.SavedViews;

namespace ProjectManagement.Application.Interfaces;

public interface ISavedViewService
{
    Task<SavedViewResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CreateSavedViewDto dto);

    Task<IReadOnlyList<SavedViewResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId);

    Task<SavedViewResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        Guid savedViewId);

    Task<SavedViewResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        Guid savedViewId,
        UpdateSavedViewDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        Guid savedViewId);
}
