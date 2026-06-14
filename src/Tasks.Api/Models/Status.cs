using System.ComponentModel.DataAnnotations;
namespace Tasks.Api.Models;

public class Status
{
    public int Id { get; set; }
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
}