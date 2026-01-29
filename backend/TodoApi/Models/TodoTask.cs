namespace TodoApi.Models;

//Create a enum for Priority levels
public enum Priority
{    
    Low, 
    Medium, 
    High
}       

// Define a class to represent a Todo task
public class TodoTask
{
    // Unique identifier for the task
    public int Id { get; set; }
    public required string Title { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }
    public Priority Priority { get; set; }
}
