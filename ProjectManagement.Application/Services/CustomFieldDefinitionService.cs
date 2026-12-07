using System.Text.Json;
using ProjectManagement.Application.DTOs.CustomFieldDefinitions;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class CustomFieldDefinitionService(
    ICustomFieldDefinitionRepository definitionRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ICustomFieldDefinitionService
{
    private static readonly string[] AllowedTypes =
    [
        "Text",
        "Number",
        "Boolean",
        "Date",
        "Dropdown"
    ];

    public async Task<CustomFieldDefinitionResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateCustomFieldDefinitionDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var name = dto.Name.Trim();

        ValidateFieldConfiguration(dto.FieldType, dto.Options);

        if (await definitionRepository.ExistsByNameAsync(projectId, name))
        {
            throw new InvalidOperationException(
                "A custom field with this name already exists.");
        }

        var definition = new CustomFieldDefinition
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Name = name,
            FieldType = NormalizeType(dto.FieldType),
            Options = NormalizeOptions(dto.FieldType, dto.Options),
            IsRequired = dto.IsRequired
        };

        await definitionRepository.AddAsync(definition);
        await unitOfWork.SaveChangesAsync();

        return Map(definition);
    }

    public async Task<IReadOnlyList<CustomFieldDefinitionResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var definitions = await definitionRepository.GetByProjectIdAsync(projectId);

        return definitions.Select(Map).ToList();
    }

    public async Task<CustomFieldDefinitionResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid definitionId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var definition = await definitionRepository
            .GetByIdAndProjectAsync(projectId, definitionId)
            ?? throw new KeyNotFoundException(
                "Custom field definition not found.");

        return Map(definition);
    }

    public async Task<CustomFieldDefinitionResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid definitionId,
        UpdateCustomFieldDefinitionDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var definition = await definitionRepository
            .GetByIdAndProjectAsync(projectId, definitionId)
            ?? throw new KeyNotFoundException(
                "Custom field definition not found.");

        if (dto.Name is not null)
        {
            var name = dto.Name.Trim();

            if (name.Length < 2 || name.Length > 100)
            {
                throw new ArgumentException(
                    "Field name must contain between 2 and 100 characters.");
            }

            if (await definitionRepository.ExistsByNameAsync(
                projectId, name, definitionId))
            {
                throw new InvalidOperationException(
                    "A custom field with this name already exists.");
            }

            definition.Name = name;
        }

        var newType = dto.FieldType ?? definition.FieldType;
        var newOptions = dto.Options ?? definition.Options;

        ValidateFieldConfiguration(newType, newOptions);

        if (!string.Equals(
            NormalizeType(newType),
            definition.FieldType,
            StringComparison.OrdinalIgnoreCase))
        {
            if (await definitionRepository.HasValuesAsync(definitionId))
            {
                throw new InvalidOperationException(
                    "You cannot change the field type after values have been saved. " +
                    "Create a new field instead.");
            }
        }

        definition.FieldType = NormalizeType(newType);
        definition.Options = NormalizeOptions(newType, newOptions);

        if (dto.IsRequired.HasValue)
        {
            definition.IsRequired = dto.IsRequired.Value;
        }

        await unitOfWork.SaveChangesAsync();

        return Map(definition);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid definitionId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var definition = await definitionRepository
            .GetByIdAndProjectAsync(projectId, definitionId)
            ?? throw new KeyNotFoundException(
                "Custom field definition not found.");

        if (await definitionRepository.HasValuesAsync(definitionId))
        {
            throw new InvalidOperationException(
                "This custom field has saved values. Remove its task values before deleting it.");
        }

        await definitionRepository.RemoveAsync(definition);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository
            .GetByIdAndOrganizationAsync(organizationId, projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        if (project.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals("Archived", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Custom fields cannot be modified in a completed or archived project.");
        }
    }

    private static string NormalizeType(string type)
    {
        var normalized = AllowedTypes.FirstOrDefault(t =>
            t.Equals(type.Trim(), StringComparison.OrdinalIgnoreCase));

        return normalized
            ?? throw new ArgumentException("Unsupported custom field type.");
    }

    private static void ValidateFieldConfiguration(
        string fieldType,
        string? options)
    {
        var normalizedType = NormalizeType(fieldType);

        if (normalizedType != "Dropdown")
        {
            ValidateJson(options);
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(
                string.IsNullOrWhiteSpace(options) ? "[]" : options);

            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                throw new ArgumentException(
                    "Dropdown options must be a JSON array.");
            }

            var values = document.RootElement
                .EnumerateArray()
                .ToList();

            if (values.Count == 0 ||
                values.Any(v => v.ValueKind != JsonValueKind.String ||
                                string.IsNullOrWhiteSpace(v.GetString())))
            {
                throw new ArgumentException(
                    "Dropdown options must contain at least one non-empty string.");
            }

            var optionStrings = values
                .Select(v => v.GetString()!)
                .ToList();

            if (optionStrings.Distinct(StringComparer.OrdinalIgnoreCase).Count()
                != optionStrings.Count)
            {
                throw new ArgumentException(
                    "Dropdown options cannot contain duplicates.");
            }
        }
        catch (JsonException)
        {
            throw new ArgumentException(
                "Dropdown options must contain valid JSON.");
        }
    }

    private static void ValidateJson(string? json)
    {
        try
        {
            using var document = JsonDocument.Parse(
                string.IsNullOrWhiteSpace(json) ? "[]" : json);
        }
        catch (JsonException)
        {
            throw new ArgumentException(
                "Options must contain valid JSON.");
        }
    }

    private static string NormalizeOptions(string fieldType, string? options)
    {
        if (!NormalizeType(fieldType).Equals(
            "Dropdown", StringComparison.OrdinalIgnoreCase))
        {
            return "[]";
        }

        return string.IsNullOrWhiteSpace(options) ? "[]" : options;
    }

    private static CustomFieldDefinitionResponseDto Map(
        CustomFieldDefinition definition)
    {
        return new CustomFieldDefinitionResponseDto
        {
            Id = definition.Id,
            ProjectId = definition.ProjectId,
            Name = definition.Name,
            FieldType = definition.FieldType,
            Options = definition.Options,
            IsRequired = definition.IsRequired
        };
    }
}
