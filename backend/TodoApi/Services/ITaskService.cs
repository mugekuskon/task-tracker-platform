using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITaskService
{
    IReadOnlyList<TaskResponse> GetAllTasks();
    TaskResponse? GetTaskById(int id);
    TaskResponse Create(CreateTaskRequest newTask);
    bool Update(int id, UpdateTaskRequest updatedTask);
    bool Delete(int id);   
    bool MarkTaskAsCompleted(int id);
}