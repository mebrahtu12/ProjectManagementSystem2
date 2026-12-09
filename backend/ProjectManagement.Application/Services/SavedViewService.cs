using System.Text.Json;
using ProjectManagement.Application.DTOs.SavedViews;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class SavedViewService(
    ISavedViewRepository savedViewRepository,
    IProjectRepository projectRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork)
    : ISavedViewService
{
    public async Task<SavedViewResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CreateSavedViewDto dto)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId,
            projectId);

        await EnsureUserExistsAsync(userId);

        ValidateFilterJson(dto.FilterJson);

        var name = dto.Name.Trim();

        var exists = await savedViewRepository.ExistsByNameAsync(
            projectId,
            userId,
            name);

        if (exists)
        {
            throw new InvalidOperationException(
                "You already have a saved view with this name in this project.");
        }

        var savedView = new SavedView
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            OwnerId = userId,
            Name = name,
            ViewType = dto.ViewType.Trim(),
            FilterJson = dto.FilterJson,
            IsShared = dto.IsShared
        };

        await savedViewRepository.AddAsync(savedView);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(savedView);
    }

    public async Task<IReadOnlyList<SavedViewResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var views = await savedViewRepository.GetAccessibleViewsAsync(
            projectId,
            userId);

        return views.Select(MapToResponse).ToList();
    }

    public async Task<SavedViewResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        Guid savedViewId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var savedView = await GetAccessibleSavedViewAsync(
            projectId,
            userId,
            savedViewId);

        return MapToResponse(savedView);
    }

    public async Task<SavedViewResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        Guid savedViewId,
        UpdateSavedViewDto dto)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId,
            projectId);

        var savedView = await GetOwnedSavedViewAsync(
            projectId,
            userId,
            savedViewId);

        if (dto.Name is not null)
        {
            var name = dto.Name.Trim();

            var exists = await savedViewRepository.ExistsByNameAsync(
                projectId,
                userId,
                name,
                savedViewId);

            if (exists)
            {
                throw new InvalidOperationException(
                    "You already have a saved view with this name.");
            }

            savedView.Name = name;
        }

        if (dto.ViewType is not null)
        {
            savedView.ViewType = dto.ViewType.Trim();
        }

        if (dto.FilterJson is not null)
        {
            ValidateFilterJson(dto.FilterJson);
            savedView.FilterJson = dto.FilterJson;
        }

        if (dto.IsShared.HasValue)
        {
            savedView.IsShared = dto.IsShared.Value;
        }

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(savedView);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        Guid savedViewId)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId,
            projectId);

        var savedView = await GetOwnedSavedViewAsync(
            projectId,
            userId,
            savedViewId);

        await savedViewRepository.RemoveAsync(savedView);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<SavedView> GetAccessibleSavedViewAsync(
        Guid projectId,
        Guid userId,
        Guid savedViewId)
    {
        var savedView = await savedViewRepository.GetByIdAsync(
            savedViewId);

        if (savedView is null ||
            savedView.ProjectId != projectId ||
            (savedView.OwnerId != userId && !savedView.IsShared))
        {
            throw new KeyNotFoundException(
                "Saved view not found.");
        }

        return savedView;
    }

    private async Task<SavedView> GetOwnedSavedViewAsync(
        Guid projectId,
        Guid userId,
        Guid savedViewId)
    {
        var savedView = await savedViewRepository.GetByIdAsync(
            savedViewId);

        if (savedView is null ||
            savedView.ProjectId != projectId ||
            savedView.OwnerId != userId)
        {
            throw new KeyNotFoundException(
                "Saved view not found or you do not own it.");
        }

        return savedView;
    }

    private async Task EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId,
            projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }
    }

    private async Task EnsureProjectCanBeModifiedAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId,
            projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        if (project.Status.Equals(
                "Completed",
                StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals(
                "Archived",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Saved views cannot be modified in completed or archived projects.");
        }
    }

    private async Task EnsureUserExistsAsync(Guid userId)
    {
        var user = await userRepository.GetByIdAsync(userId);

        if (user is null)
        {
            throw new KeyNotFoundException("User not found.");
        }
    }

    private static void ValidateFilterJson(string filterJson)
    {
        if (string.IsNullOrWhiteSpace(filterJson))
        {
            throw new ArgumentException(
                "Filter JSON cannot be empty.");
        }

        try
        {
            using var document = JsonDocument.Parse(filterJson);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException(
                    "Filter JSON must be a JSON object.");
            }
        }
        catch (JsonException)
        {
            throw new ArgumentException(
                "FilterJson must contain valid JSON.");
        }
    }

    private static SavedViewResponseDto MapToResponse(
        SavedView savedView)
    {
        return new SavedViewResponseDto
        {
            Id = savedView.Id,
            ProjectId = savedView.ProjectId,
            OwnerId = savedView.OwnerId,
            Name = savedView.Name,
            ViewType = savedView.ViewType,
            FilterJson = savedView.FilterJson,
            IsShared = savedView.IsShared
        };
    }
}
