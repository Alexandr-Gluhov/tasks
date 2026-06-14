using System.ComponentModel.DataAnnotations;
namespace Tasks.Api.Models;

public class Priority
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
}