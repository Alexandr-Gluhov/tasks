using System.ComponentModel.DataAnnotations;
namespace Tasks.Api.Models;

public class TaskItem
{
    public int Id { get; set; }
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? Description { get; set; }
    public Status Status { get; set; } = null!;
    public  int StatusId { get; set; }
    public Priority Priority { get; set; } = null!;
    public int PriorityId { get; set; }
    public DateOnly Deadline { get; set; }
}