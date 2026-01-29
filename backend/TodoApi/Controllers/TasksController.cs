using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;

    public TasksController(ITaskService service) => _service = service;
   

    //GET: api/tasks
    [HttpGet]
    public IActionResult GetAllTasks()
    {
        var tasks = _service.GetAllTasks();
        return Ok(tasks);
    }

    //GET: api/tasks/{id}
    [HttpGet("{id}")]
    public IActionResult GetTaskById(int id)
    {
        var task = _service.GetTaskById(id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    //POST: api/tasks
    [HttpPost]
    public IActionResult CreateTask([FromBody] CreateTaskRequest newTask)
    {
        var createdTask = _service.Create(newTask);
        return CreatedAtAction(nameof(GetTaskById), new { id = createdTask.Id }, createdTask);
    }   

    //PUT: api/tasks/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateTask(int id, [FromBody] UpdateTaskRequest updatedTask)
    {
        var result = _service.Update(id, updatedTask);
        if (!result) return NotFound();
        return NoContent();
    }

    //DELETE: api/tasks/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteTask(int id)
    {
        var result = _service.Delete(id);
        if (!result) return NotFound();
        return NoContent();
    }       

    //PATCH: api/tasks/{id}/complete
    [HttpPatch("{id}/complete")]
    public IActionResult MarkTaskAsCompleted(int id)
    {
        var result = _service.MarkTaskAsCompleted(id);
        if (!result) return NotFound();
        return NoContent();
    }
}