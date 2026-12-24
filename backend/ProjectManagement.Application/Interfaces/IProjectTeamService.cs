using ProjectManagement.Application.DTOs.ProjectTeams;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectTeamService
{
    Task<IReadOnlyList<ProjectTeamDto>> GetAllAsync(Guid organizationId, Guid projectId);
    Task<ProjectTeamDto> CreateAsync(Guid organizationId, Guid projectId, CreateProjectTeamDto dto);
    Task<ProjectTeamDto> UpdateAsync(Guid organizationId, Guid projectId, Guid teamId, CreateProjectTeamDto dto);
    Task DeleteAsync(Guid organizationId, Guid projectId, Guid teamId);
    Task<ProjectTeamDto> AddMemberAsync(Guid organizationId, Guid projectId, Guid teamId, AddProjectTeamMemberDto dto);
    Task<ProjectTeamDto> RemoveMemberAsync(Guid organizationId, Guid projectId, Guid teamId, Guid memberId);
    Task<ProjectTeamDto> SetPermissionAsync(Guid organizationId, Guid projectId, Guid teamId, SetProjectTeamPermissionDto dto);
}
