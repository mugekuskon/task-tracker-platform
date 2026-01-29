namespace TodoApi.Services;

public class InMemoryTaskService : ITaskService
{
    private readonly List<TodoTask> _tasks = new();
    private int _nextId = 1;

    public IReadOnlyList<TaskResponse> GetAllTasks()
    {
        return _tasks.Select(TaskMapping.ToResponse).ToList();
    }

    public TaskResponse? GetTaskById(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        return task is null ? null : TaskMapping.ToResponse(task);
    }

    public TaskResponse Create(CreateTaskRequest newTask)
    {
        var task = new TodoTask
        {
            Id = _nextId++,
            Title = newTask.Title.Trim(),
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            DueDate = newTask.DueDate,
            Priority = newTask.Priority
        };
        _tasks.Add(task);
        return TaskMapping.ToResponse(task);
    }
    public bool Update(int id, UpdateTaskRequest updatedTask)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return false;

        task.Title = updatedTask.Title.Trim();
        task.DueDate = updatedTask.DueDate;
        task.Priority = updatedTask.Priority;
        return true;
    }

    public bool Delete(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return false;

        _tasks.Remove(task);
        return true;
    }

    public bool MarkTaskAsCompleted(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return false;

        task.IsCompleted = true;
        return true;
    }
}