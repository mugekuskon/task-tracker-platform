using TodoApi.Models;

namespace TodoApi.DTOs;

public class UpdateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public Priority Priority { get; set; } = Priority.Low;
}