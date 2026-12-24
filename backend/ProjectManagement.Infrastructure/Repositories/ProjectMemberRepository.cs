
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class ProjectMemberRepository(AppDbContext context)
    : IProjectMemberRepository
{
    public async Task AddAsync(ProjectMember member)
    {
        await context.ProjectMembers.AddAsync(member);
    }

    public async Task<IReadOnlyList<ProjectMember>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.ProjectMembers
            .AsNoTracking()
            .Where(m => m.ProjectId == projectId)
            .OrderBy(m => m.JoinedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ProjectMember>> GetByUserIdAsync(
        Guid userId)
    {
        return await context.ProjectMembers
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .ToListAsync();
    }

    public async Task<ProjectMember?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid memberId)
    {
        return await context.ProjectMembers.FirstOrDefaultAsync(
            m => m.Id == memberId && m.ProjectId == projectId);
    }

    public async Task<ProjectMember?> GetByProjectAndUserAsync(
        Guid projectId,
        Guid userId)
    {
        return await context.ProjectMembers.FirstOrDefaultAsync(
            m => m.ProjectId == projectId && m.UserId == userId);
    }

    public Task RemoveAsync(ProjectMember member)
    {
        context.ProjectMembers.Remove(member);
        return Task.CompletedTask;
    }
}
