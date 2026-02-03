using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var todos = _todoService.GetAll();
        return Ok(todos);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var todo = _todoService.GetById(id);
        if (todo == null)
            return NotFound();

        return Ok(todo);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("Title is required");

        var todo = _todoService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] UpdateTodoRequest request)
    {
        var todo = _todoService.Update(id, request);
        if (todo == null)
            return NotFound();

        return Ok(todo);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _todoService.Delete(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id}/complete")]
    public IActionResult MarkComplete(int id)
    {
        var todo = _todoService.MarkComplete(id);
        if (todo == null)
            return NotFound();

        return Ok(todo);
    }

    [HttpPatch("{id}/incomplete")]
    public IActionResult MarkIncomplete(int id)
    {
        var todo = _todoService.MarkIncomplete(id);
        if (todo == null)
            return NotFound();

        return Ok(todo);
    }
}
