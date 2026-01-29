using TodoApi.Models;

//Namespace for Data Transfer Objects in the TodoApi project
namespace TodoApi.DTOs;

// DTO class for creating a new Todo task which include title, due date, and priority level.
public class CreateTaskRequest
{
    public required string Title { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public Priority Priority { get; set; } = Priority.Low;
}