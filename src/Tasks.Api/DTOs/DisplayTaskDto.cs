namespace Tasks.Api.DTOs;

public record DisplayTaskDto(
    int Id,
    string Name,
    string? Description,
    string Staus,
    string Priority,
    int PrioritySortOrder,
    DateOnly? Deadline,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);