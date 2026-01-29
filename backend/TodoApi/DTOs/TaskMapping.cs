
using TodoApi.Models;

namespace TodoApi.DTOs;

public static class TaskMapping
{
    public static TaskResponse ToResponse(this TodoTask task) => new TaskResponse
    {
        Id = task.Id,
        Title = task.Title,
        IsCompleted = task.IsCompleted,
        CreatedAt = task.CreatedAt,
        DueDate = task.DueDate,
        Priority = task.Priority
    };
}