
using ProjectManagement.Application.DTOs.Labels;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class LabelService(
    ILabelRepository labelRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ILabelService
{
    public async Task<LabelResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateLabelDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        if (await labelRepository.ExistsByNameAsync(
            projectId, dto.Name))
        {
            throw new InvalidOperationException(
                "A label with this name already exists in the project.");
        }

        var label = new Label
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Name = dto.Name.Trim(),
            Color = dto.Color.Trim()
        };

        await labelRepository.AddAsync(label);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(label);
    }

    public async Task<IReadOnlyList<LabelResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var labels = await labelRepository.GetByProjectIdAsync(projectId);

        return labels.Select(MapToResponse).ToList();
    }

    public async Task<LabelResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid labelId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var label = await labelRepository.GetByIdAndProjectAsync(
            projectId, labelId);

        if (label is null)
        {
            throw new KeyNotFoundException("Label was not found.");
        }

        return MapToResponse(label);
    }

    public async Task<LabelResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid labelId,
        UpdateLabelDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var label = await labelRepository.GetByIdAndProjectAsync(
            projectId, labelId);

        if (label is null)
        {
            throw new KeyNotFoundException("Label was not found.");
        }

        if (await labelRepository.ExistsByNameAsync(
            projectId, dto.Name, labelId))
        {
            throw new InvalidOperationException(
                "Another label already uses this name.");
        }

        label.Name = dto.Name.Trim();
        label.Color = dto.Color.Trim();

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(label);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid labelId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var label = await labelRepository.GetByIdAndProjectAsync(
            projectId, labelId);

        if (label is null)
        {
            throw new KeyNotFoundException("Label was not found.");
        }

        if (await labelRepository.HasAssignmentsAsync(labelId))
        {
            throw new InvalidOperationException(
                "This label is assigned to tasks. Remove its assignments first.");
        }

        await labelRepository.RemoveAsync(label);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId, projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project was not found.");
        }
    }

    private static LabelResponseDto MapToResponse(Label label)
    {
        return new LabelResponseDto
        {
            Id = label.Id,
            ProjectId = label.ProjectId,
            Name = label.Name,
            Color = label.Color
        };
    }
}

