namespace Lis.Application.DTOs;

public record TestDefinitionDto(
    int Id,
    string Code,
    string Name,
    string SampleType,
    string? Unit,
    decimal? ReferenceLow,
    decimal? ReferenceHigh);