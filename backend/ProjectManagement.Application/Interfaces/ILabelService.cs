
using ProjectManagement.Application.DTOs.Labels;

namespace ProjectManagement.Application.Interfaces;

public interface ILabelService
{
    Task<LabelResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateLabelDto dto);

    Task<IReadOnlyList<LabelResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<LabelResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid labelId);

    Task<LabelResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid labelId,
        UpdateLabelDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid labelId);
}
