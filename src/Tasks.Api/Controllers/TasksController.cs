using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tasks.Api.Data;
using Tasks.Api.DTOs;
using Tasks.API.DTOs;
using Tasks.Api.Models;

namespace Tasks.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTasks()
    {
        var tasks = await context.Tasks
            .Include((t) => t.Status)
            .Include((t) => t.Priority)
            .Select((task) => new DisplayTaskDto(
                    task.Id,
                    task.Name,
                    task.Description,
                    task.Status.Name,
                    task.Priority.Name,
                    task.Priority.SortOrder,
                    task.Deadline,
                    task.CreatedAt,
                    task.UpdatedAt
                )
            )
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTask(int id)
    {
        var task = await context.Tasks
            .Include((t) => t.Status)
            .Include((t) => t.Priority)
            .SingleOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            return NotFound("Task not found");
        }

        var taskDto = new DisplayTaskDto(
            task.Id,
            task.Name,
            task.Description,
            task.Status.Name,
            task.Priority.Name,
            task.Priority.SortOrder,
            task.Deadline,
            task.CreatedAt,
            task.UpdatedAt
        );

        return Ok(taskDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask(CreateTaskDto dto)
    {
        var priority = await context.Priorities.FindAsync(dto.PriorityId);
        if (priority == null)
        {
            return UnprocessableEntity("Invalid priority id");
        }

        var status = await context.Statuses.FindAsync(dto.StatusId);
        if (status == null)
        {
            return UnprocessableEntity("Invalid status id");
        }

        var task = new TaskItem
        {
            Name = dto.Name,
            Description = dto.Description,
            StatusId = dto.StatusId,
            PriorityId = dto.PriorityId,
            Deadline = dto.Deadline,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        context.Tasks.Add(task);

        await context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetTask),
            new { id = task.Id },
            new DisplayTaskDto(
                task.Id,
                task.Name,
                task.Description,
                task.Status.Name,
                task.Priority.Name,
                task.Priority.SortOrder,
                task.Deadline,
                task.CreatedAt,
                task.UpdatedAt
            )
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto dto)
    {
        var task = await context.Tasks.FindAsync(id);

        if (task == null)
        {
            return NotFound("Task not found");
        }

        var status = await context.Statuses.FindAsync(dto.StatusId);
        if (status == null)
        {
            return UnprocessableEntity("Invalid status id");
        }

        var priority = await context.Priorities.FindAsync(dto.PriorityId);
        if (priority == null)
        {
            return UnprocessableEntity("Invalid priority id");
        }

        task.Name = dto.Name;
        task.Description = dto.Description;
        task.StatusId = dto.StatusId;
        task.PriorityId = dto.PriorityId;
        task.Deadline = dto.Deadline;
        task.UpdatedAt = DateTimeOffset.UtcNow;

        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchTask(int id, JsonObject patch)
    {
        var task = await context.Tasks.FindAsync(id);

        if (task == null)
        {
            return NotFound("Task not found");
        }

        if (patch.ContainsKey("name"))
        {
            if (patch["name"] != null)
            {
                if (patch["name"] is JsonValue jv && jv.TryGetValue<string>(out var name))
                {
                    task.Name = name;
                }
                else
                {
                    return BadRequest("Name must be string value");
                }
            }
            else
            {
                return BadRequest("Name is required");
            }
        }

        if (patch.ContainsKey("description"))
        {
            if (patch["description"] != null)
            {
                if (patch["description"] is JsonValue jv && jv.TryGetValue<string>(out var description))
                {
                    task.Description = description;
                }
                else
                {
                    return BadRequest("Description must be string value");
                }
            }
            else
            {
                task.Description = null;
            }
        }

        if (patch.ContainsKey("statusId"))
        {
            if (patch["statusId"] is JsonValue jv && jv.TryGetValue<int>(out var statusId))
            {
                var status = await context.Statuses.FindAsync(statusId);
                if (status == null)
                {
                    return UnprocessableEntity("Invalid status id");
                }

                task.StatusId = status.Id;
            }
            else
            {
                return BadRequest("StatusId must be int value");
            }
        }

        if (patch.ContainsKey("priorityId"))
        {
            if (patch["priorityId"] is JsonValue jv && jv.TryGetValue<int>(out var priorityId))
            {
                var priority = await context.Priorities.FindAsync(priorityId);
                if (priority == null)
                {
                    return UnprocessableEntity("Invalid priority id");
                }

                task.PriorityId = priority.Id;
            }
            else
            {
                return BadRequest("PriorityId must be int value");
            }
        }

        if (patch.ContainsKey("deadline"))
        {
            if (patch["deadline"] is JsonValue jv && jv.TryGetValue<DateOnly>(out var deadline))
            {
                task.Deadline = deadline;
            }
            else if (patch["deadline"] is null)
            {
                task.Deadline = null;
            }
            else
            {
                return BadRequest("Deadline must be DateOnly");
            }
        }

        var isModified = context.Entry(task)
            .Properties
            .Any(p => p.IsModified);

        if (isModified)
        {
            task.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var deletedCount = await context.Tasks.Where(t => t.Id == id).ExecuteDeleteAsync();

        if (deletedCount == 0)
        {
            return NotFound();
        }
        
        return NoContent();
    }
}