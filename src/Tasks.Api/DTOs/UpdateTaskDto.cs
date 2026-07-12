namespace Tasks.API.DTOs;

public record UpdateTaskDto(
    string Name,
    string? Description,
    int StatusId,
    int PriorityId,
    DateOnly? Deadline
    );