using demoDotNet.Models;
using demoDotNet.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace demoDotNet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly StudentService _service;

    public StudentsController(StudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Student>>> GetAll()
    {
        var students = await _service.GetAllAsync();
        return Ok(students);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetById(string id)
    {
        var student = await _service.GetByIdAsync(id);
        return student is null ? NotFound($"Student with id {id} not found.") : Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> Create([FromBody] Student student)
    {
        var createdId = await _service.CreateAsync(student);
        return CreatedAtAction(nameof(GetById), new { id = createdId }, student);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Student student)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null)
        {
            return NotFound($"Student with id {id} not found.");
        }

        student.Id = id;
        await _service.UpdateAsync(id, student);
        return Ok(student);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null)
        {
            return NotFound($"Student with id {id} not found.");
        }

        await _service.DeleteAsync(id);
        return NoContent();
    }
}

