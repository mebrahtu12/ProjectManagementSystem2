using System.Globalization;
using System.Text.Json;
using ProjectManagement.Application.DTOs.CustomFieldValues;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class CustomFieldValueService(
    ICustomFieldValueRepository valueRepository,
    ICustomFieldDefinitionRepository definitionRepository,
    ITaskRepository taskRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ICustomFieldValueService
{
    public async Task<CustomFieldValueResponseDto> SetAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        SetCustomFieldValueDto dto)
    {
        await EnsureProjectCanBeModifiedAsync(organizationId, projectId);

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId, taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        var definition = await definitionRepository.GetByIdAndProjectAsync(
            projectId, dto.FieldDefinitionId)
            ?? throw new KeyNotFoundException(
                "Custom field definition not found in this project.");

        ValidateValue(definition, dto.Value);

        var existing = await valueRepository.GetByTaskAndDefinitionAsync(
            task.Id, definition.Id);

        if (existing is not null)
        {
            existing.Value = dto.Value;

            await unitOfWork.SaveChangesAsync();

            return Map(existing);
        }

        var value = new CustomFieldValue
        {
            Id = Guid.NewGuid(),
            TaskId = task.Id,
            FieldDefinitionId = definition.Id,
            Value = dto.Value
        };

        await valueRepository.AddAsync(value);
        await unitOfWork.SaveChangesAsync();

        return Map(value);
    }

    public async Task<IReadOnlyList<CustomFieldValueResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId)
    {
        await EnsureTaskExistsAsync(organizationId, projectId, taskId);

        var values = await valueRepository.GetByTaskIdAsync(taskId);

        return values.Select(Map).ToList();
    }
    public async Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid definitionId)
    {
        await EnsureProjectCanBeModifiedAsync(organizationId, projectId);

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId,
            taskId);

        if (task is null)
        {
            throw new KeyNotFoundException("Task not found.");
        }

        var value = await valueRepository.GetByTaskAndDefinitionAsync(
            taskId,
            definitionId);

        if (value is null)
        {
            throw new KeyNotFoundException(
                "Custom field value not found.");
        }

        await valueRepository.RemoveAsync(value);

        await unitOfWork.SaveChangesAsync();
    }
    private async Task EnsureProjectCanBeModifiedAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId, projectId)
            ?? throw new KeyNotFoundException("Project not found.");

        if (project.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals("Archived", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Custom field values cannot be modified in a completed or archived project.");
        }
    }

    private async Task EnsureTaskExistsAsync(
    Guid organizationId,
    Guid projectId,
    Guid taskId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId,
            projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId,
            taskId);

        if (task is null)
        {
            throw new KeyNotFoundException("Task not found.");
        }
    }
    private static void ValidateValue(
        CustomFieldDefinition definition,
        string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (definition.IsRequired)
            {
                throw new ArgumentException(
                    "This custom field requires a value.");
            }

            throw new ArgumentException(
                "Provide a valid JSON value. To clear an optional field, remove its saved value.");
        }

        try
        {
            using var document = JsonDocument.Parse(value);
            var root = document.RootElement;

            switch (definition.FieldType.ToLowerInvariant())
            {
                case "text":
                    if (root.ValueKind != JsonValueKind.String)
                    {
                        throw new ArgumentException(
                            "Text fields require a JSON string.");
                    }

                    if (string.IsNullOrWhiteSpace(root.GetString()) &&
                        definition.IsRequired)
                    {
                        throw new ArgumentException(
                            "This custom field requires a non-empty value.");
                    }

                    break;

                case "number":
                    if (root.ValueKind != JsonValueKind.Number ||
                        !root.TryGetDecimal(out _))
                    {
                        throw new ArgumentException(
                            "Number fields require a valid JSON number.");
                    }

                    break;

                case "boolean":
                    if (root.ValueKind != JsonValueKind.True &&
                        root.ValueKind != JsonValueKind.False)
                    {
                        throw new ArgumentException(
                            "Boolean fields require true or false.");
                    }

                    break;

                case "date":
                    if (root.ValueKind != JsonValueKind.String ||
                        !DateOnly.TryParse(
                            root.GetString(),
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out _))
                    {
                        throw new ArgumentException(
                            "Date fields require a valid date in YYYY-MM-DD format.");
                    }

                    break;

                case "dropdown":
                    if (root.ValueKind != JsonValueKind.String)
                    {
                        throw new ArgumentException(
                            "Dropdown fields require a JSON string.");
                    }

                    ValidateDropdownOption(definition, root.GetString());

                    break;

                default:
                    throw new InvalidOperationException(
                        "Unsupported custom field type.");
            }
        }
        catch (JsonException)
        {
            throw new ArgumentException(
                "The field value must be valid JSON.");
        }
    }

    private static void ValidateDropdownOption(
        CustomFieldDefinition definition,
        string? selectedValue)
    {
        if (string.IsNullOrWhiteSpace(selectedValue))
        {
            throw new ArgumentException(
                "Select a valid dropdown option.");
        }

        using var options = JsonDocument.Parse(definition.Options);

        var exists = options.RootElement
            .EnumerateArray()
            .Any(option =>
                string.Equals(
                    option.GetString(),
                    selectedValue,
                    StringComparison.OrdinalIgnoreCase));

        if (!exists)
        {
            throw new ArgumentException(
                "The selected value is not one of the available dropdown options.");
        }
    }

    private static CustomFieldValueResponseDto Map(
        CustomFieldValue value)
    {
        return new CustomFieldValueResponseDto
        {
            Id = value.Id,
            TaskId = value.TaskId,
            FieldDefinitionId = value.FieldDefinitionId,
            Value = value.Value
        };
    }
}
