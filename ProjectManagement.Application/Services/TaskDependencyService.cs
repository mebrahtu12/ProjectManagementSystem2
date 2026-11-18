
using ProjectManagement.Application.DTOs.TaskDependencies;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TaskDependencyService(
    ITaskDependencyRepository dependencyRepository,
    ITaskRepository taskRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ITaskDependencyService
{
    private static readonly HashSet<string> AllowedTypes =
    [
        "FinishToStart",
        "StartToStart",
        "FinishToFinish",
        "StartToFinish"
    ];

    public async Task<TaskDependencyResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateTaskDependencyDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        await ValidateTasksAsync(
            projectId,
            dto.PredecessorTaskId,
            dto.SuccessorTaskId);

        ValidateType(dto.Type);

        if (await dependencyRepository.ExistsAsync(
            dto.PredecessorTaskId,
            dto.SuccessorTaskId))
        {
            throw new InvalidOperationException(
                "This task dependency already exists.");
        }

        var existingDependencies =
            await dependencyRepository.GetByProjectIdAsync(projectId);

        if (CreatesCycle(
            existingDependencies,
            dto.PredecessorTaskId,
            dto.SuccessorTaskId))
        {
            throw new InvalidOperationException(
                "This dependency would create a circular task dependency.");
        }

        var dependency = new TaskDependency
        {
            Id = Guid.NewGuid(),
            PredecessorTaskId = dto.PredecessorTaskId,
            SuccessorTaskId = dto.SuccessorTaskId,
            Type = dto.Type,
            LagMinutes = dto.LagMinutes
        };

        await dependencyRepository.AddAsync(dependency);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(dependency);
    }

    public async Task<IReadOnlyList<TaskDependencyResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var dependencies =
            await dependencyRepository.GetByProjectIdAsync(projectId);

        return dependencies.Select(MapToResponse).ToList();
    }

    public async Task<TaskDependencyResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid dependencyId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var dependency =
            await dependencyRepository.GetByIdAndProjectAsync(
                projectId,
                dependencyId);

        if (dependency is null)
        {
            throw new KeyNotFoundException(
                "Task dependency was not found.");
        }

        return MapToResponse(dependency);
    }

    public async Task<TaskDependencyResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid dependencyId,
        UpdateTaskDependencyDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var dependency =
            await dependencyRepository.GetByIdAndProjectAsync(
                projectId,
                dependencyId);

        if (dependency is null)
        {
            throw new KeyNotFoundException(
                "Task dependency was not found.");
        }

        ValidateType(dto.Type);

        dependency.Type = dto.Type;
        dependency.LagMinutes = dto.LagMinutes;

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(dependency);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid dependencyId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var dependency =
            await dependencyRepository.GetByIdAndProjectAsync(
                projectId,
                dependencyId);

        if (dependency is null)
        {
            throw new KeyNotFoundException(
                "Task dependency was not found.");
        }

        await dependencyRepository.RemoveAsync(dependency);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId,
                projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project was not found.");
        }
    }

    private async Task ValidateTasksAsync(
        Guid projectId,
        Guid predecessorTaskId,
        Guid successorTaskId)
    {
        if (predecessorTaskId == successorTaskId)
        {
            throw new InvalidOperationException(
                "A task cannot depend on itself.");
        }

        var predecessor =
            await taskRepository.GetByIdAndProjectAsync(
                projectId,
                predecessorTaskId);

        if (predecessor is null)
        {
            throw new KeyNotFoundException(
                "Predecessor task was not found in this project.");
        }

        var successor =
            await taskRepository.GetByIdAndProjectAsync(
                projectId,
                successorTaskId);

        if (successor is null)
        {
            throw new KeyNotFoundException(
                "Successor task was not found in this project.");
        }
    }

    private static void ValidateType(string type)
    {
        if (!AllowedTypes.Contains(type))
        {
            throw new InvalidOperationException(
                "Invalid dependency type.");
        }
    }

    private static bool CreatesCycle(
        IReadOnlyList<TaskDependency> dependencies,
        Guid predecessorTaskId,
        Guid successorTaskId)
    {
        // Adding A -> B is invalid if B already leads to A.
        var graph = dependencies
            .GroupBy(d => d.PredecessorTaskId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(d => d.SuccessorTaskId).ToList());

        var visited = new HashSet<Guid>();
        var stack = new Stack<Guid>();

        stack.Push(successorTaskId);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (current == predecessorTaskId)
            {
                return true;
            }

            if (!visited.Add(current))
            {
                continue;
            }

            if (graph.TryGetValue(current, out var successors))
            {
                foreach (var successor in successors)
                {
                    stack.Push(successor);
                }
            }
        }

        return false;
    }

    private static TaskDependencyResponseDto MapToResponse(
        TaskDependency dependency)
    {
        return new TaskDependencyResponseDto
        {
            Id = dependency.Id,
            PredecessorTaskId = dependency.PredecessorTaskId,
            SuccessorTaskId = dependency.SuccessorTaskId,
            Type = dependency.Type,
            LagMinutes = dependency.LagMinutes
        };
    }
}

