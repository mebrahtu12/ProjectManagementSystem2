using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ProjectTeams;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

// Teams that live inside one assigned project only.
// Owner/Admin/ProjectManager manage them (ProjectsManage policy);
// assigned TeamLead/Member can view them (ProjectsRead policy).
public class ProjectTeamService(
    ITeamRepository teamRepository,
    ITeamMemberRepository teamMemberRepository,
    IProjectRepository projectRepository,
    IProjectMemberRepository projectMemberRepository,
    IResourcePermissionRepository permissionRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : IProjectTeamService
{
    public async Task<IReadOnlyList<ProjectTeamDto>> GetAllAsync(
        Guid organizationId, Guid projectId)
    {
        await EnsureProjectAsync(organizationId, projectId);
        var teams = (await teamRepository.GetByOrganizationIdAsync(organizationId))
            .Where(team => team.ProjectId == projectId && team.Status == "Active")
            .ToList();
        var result = new List<ProjectTeamDto>();
        foreach (var team in teams)
            result.Add(await MapAsync(organizationId, projectId, team));
        return result;
    }

    public async Task<ProjectTeamDto> CreateAsync(
        Guid organizationId, Guid projectId, CreateProjectTeamDto dto)
    {
        await EnsureProjectAsync(organizationId, projectId);
        var name = dto.Name.Trim();
        var existing = await teamRepository.GetByOrganizationIdAsync(organizationId);
        var sameName = existing.Where(team => team.ProjectId == projectId &&
            string.Equals(team.Name, name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (sameName.Any(team => team.Status == "Active"))
            throw new InvalidOperationException("A team with this name already exists in this project.");
        // Deleted project teams used to stay in the database as Inactive and
        // block reusing the name. Remove those leftover rows for real so the
        // name can be created again cleanly (old members/permissions go too).
        foreach (var deleted in sameName)
            await RemoveTeamRowsAsync(organizationId, deleted);
        var team = new Team
        {
            OrganizationId = organizationId,
            ProjectId = projectId,
            Name = name,
            Description = dto.Description.Trim(),
            Status = "Active",
            CreatedAt = DateTimeOffset.UtcNow
        };
        await teamRepository.AddAsync(team);
        await unitOfWork.SaveChangesAsync();
        return await MapAsync(organizationId, projectId, team);
    }

    public async Task<ProjectTeamDto> UpdateAsync(
        Guid organizationId, Guid projectId, Guid teamId, CreateProjectTeamDto dto)
    {
        var team = await GetTeamAsync(organizationId, projectId, teamId);
        var name = dto.Name.Trim();
        var existing = await teamRepository.GetByOrganizationIdAsync(organizationId);
        if (existing.Any(other => other.Id != teamId &&
            other.ProjectId == projectId && other.Status == "Active" &&
            string.Equals(other.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("A team with this name already exists in this project.");
        team.Name = name;
        team.Description = dto.Description.Trim();
        await unitOfWork.SaveChangesAsync();
        return await MapAsync(organizationId, projectId, team);
    }

    public async Task DeleteAsync(Guid organizationId, Guid projectId, Guid teamId)
    {
        var team = await GetTeamAsync(organizationId, projectId, teamId);
        // Real delete: remove the team row from the database (with its team
        // members and team permissions), not just hide it as Inactive.
        // Otherwise the name stays reserved and cannot be created again.
        await RemoveTeamRowsAsync(organizationId, team);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task RemoveTeamRowsAsync(Guid organizationId, Team team)
    {
        var members = await teamMemberRepository.GetByTeamIdAsync(organizationId, team.Id);
        foreach (var member in members)
            await teamMemberRepository.RemoveAsync(member);
        var permissions = await permissionRepository.GetByOrganizationIdAsync(organizationId);
        foreach (var permission in permissions.Where(p => p.TeamId == team.Id))
            await permissionRepository.RemoveAsync(permission);
        await teamRepository.RemoveAsync(team);
    }

    public async Task<ProjectTeamDto> AddMemberAsync(
        Guid organizationId, Guid projectId, Guid teamId, AddProjectTeamMemberDto dto)
    {
        var team = await GetTeamAsync(organizationId, projectId, teamId);
        var projectMember = await projectMemberRepository
            .GetByProjectAndUserAsync(projectId, dto.UserId);
        if (projectMember is null)
            throw new InvalidOperationException("Add this person to the project first, then to the team.");
        var projectRole = ProjectRoleNames.Normalize(projectMember.Role);
        if (projectRole == ProjectRoleNames.ProjectManager)
            throw new InvalidOperationException("Project Manager manages the team and is not a team member.");
        if (await teamMemberRepository.GetByTeamAndUserAsync(teamId, dto.UserId) is not null)
            throw new InvalidOperationException("This person is already in this team.");
        if (dto.Role == "Lead")
        {
            var currentLead = await teamMemberRepository.GetActiveLeadByTeamIdAsync(teamId);
            if (currentLead is not null) currentLead.Role = "Member";
        }
        await teamMemberRepository.AddAsync(new TeamMember
        {
            TeamId = teamId,
            OrganizationId = organizationId,
            UserId = dto.UserId,
            Role = dto.Role,
            Status = "Active",
            JoinedAt = DateTimeOffset.UtcNow
        });
        await unitOfWork.SaveChangesAsync();
        return await MapAsync(organizationId, projectId, team);
    }

    public async Task<ProjectTeamDto> RemoveMemberAsync(
        Guid organizationId, Guid projectId, Guid teamId, Guid memberId)
    {
        var team = await GetTeamAsync(organizationId, projectId, teamId);
        var member = await teamMemberRepository.GetByIdAndTeamAsync(organizationId, teamId, memberId);
        if (member is null) throw new KeyNotFoundException("Team member not found.");
        await teamMemberRepository.RemoveAsync(member);
        await unitOfWork.SaveChangesAsync();
        return await MapAsync(organizationId, projectId, team);
    }

    public async Task<ProjectTeamDto> SetPermissionAsync(
        Guid organizationId, Guid projectId, Guid teamId, SetProjectTeamPermissionDto dto)
    {
        var team = await GetTeamAsync(organizationId, projectId, teamId);
        var permissions = await permissionRepository.GetByOrganizationIdAsync(organizationId);
        var matching = permissions.Where(permission =>
            permission.TeamId == teamId &&
            permission.ResourceId == projectId &&
            permission.ResourceType == dto.ResourceType).ToList();
        var existing = matching.FirstOrDefault();
        if (existing is null)
        {
            await permissionRepository.AddAsync(new ResourcePermission
            {
                OrganizationId = organizationId,
                ResourceType = dto.ResourceType,
                ResourceId = projectId,
                AccessLevel = dto.AccessLevel,
                UserId = Guid.Empty,
                TeamId = teamId
            });
        }
        else
        {
            // The row came from an AsNoTracking query: changing the property
            // alone never reaches the database (this is why Read could not
            // be changed back to Write/Delete). Attach it as modified.
            existing.AccessLevel = dto.AccessLevel;
            await permissionRepository.UpdateAsync(existing);
            // Keep one row per team/area so a stale duplicate cannot win.
            foreach (var duplicate in matching.Skip(1))
                await permissionRepository.RemoveAsync(duplicate);
        }
        await unitOfWork.SaveChangesAsync();
        return await MapAsync(organizationId, projectId, team);
    }

    private async Task EnsureProjectAsync(Guid organizationId, Guid projectId)
    {
        if (await projectRepository.GetByIdAndOrganizationAsync(organizationId, projectId) is null)
            throw new KeyNotFoundException("Project not found.");
    }

    private async Task<Team> GetTeamAsync(Guid organizationId, Guid projectId, Guid teamId)
    {
        await EnsureProjectAsync(organizationId, projectId);
        var team = await teamRepository.GetByIdAndOrganizationAsync(organizationId, teamId);
        if (team is null || team.ProjectId != projectId)
            throw new KeyNotFoundException("Project team not found.");
        return team;
    }

    private async Task<ProjectTeamDto> MapAsync(Guid organizationId, Guid projectId, Team team)
    {
        var members = await teamMemberRepository.GetByTeamIdAsync(organizationId, team.Id);
        var memberDtos = new List<ProjectTeamMemberDto>();
        foreach (var member in members.Where(m => m.Status == "Active"))
        {
            var user = await userRepository.GetByIdAsync(member.UserId);
            var projectMember = await projectMemberRepository.GetByProjectAndUserAsync(projectId, member.UserId);
            memberDtos.Add(new ProjectTeamMemberDto
            {
                Id = member.Id,
                UserId = member.UserId,
                FullName = user?.FullName ?? string.Empty,
                Email = user?.Email ?? string.Empty,
                Role = member.Role,
                ProjectRole = projectMember is null ? string.Empty : ProjectRoleNames.Normalize(projectMember.Role)
            });
        }
        var permissions = (await permissionRepository.GetByOrganizationIdAsync(organizationId))
            .Where(p => p.TeamId == team.Id && p.ResourceId == projectId)
            .Select(p => new ProjectTeamPermissionDto { Id = p.Id, ResourceType = p.ResourceType, AccessLevel = p.AccessLevel })
            .ToList();
        return new ProjectTeamDto
        {
            Id = team.Id,
            OrganizationId = organizationId,
            ProjectId = projectId,
            Name = team.Name,
            Description = team.Description,
            Status = team.Status,
            Members = memberDtos,
            Permissions = permissions
        };
    }
}
