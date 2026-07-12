namespace Tasks.API.DTOs;

public record CreateTaskDto(
    string Name,
    string? Description,
    int StatusId,
    int PriorityId,
    DateOnly? Deadline
);