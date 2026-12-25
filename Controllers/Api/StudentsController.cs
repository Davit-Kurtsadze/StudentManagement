using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Controllers.Api;

/// <summary>Web API: /api/students</summary>
[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _students;

    public StudentsController(IStudentRepository students) => _students = students;

    /// <summary>
    /// GET /api/students?filter=sam&amp;orderBy=birthDate&amp;direction=desc&amp;pageNumber=1&amp;pageSize=6
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<StudentDto>>> GetAll(
        [FromQuery] StudentQueryParameters parameters, CancellationToken ct)
    {
        var result = await _students.GetPagedAsync(parameters, ct);
        return Ok(result.Map(StudentDto.FromEntity));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentDto>> GetById(int id, CancellationToken ct)
    {
        var student = await _students.GetByIdAsync(id, ct);
        return student is null ? NotFound() : Ok(StudentDto.FromEntity(student));
    }

    [HttpPost]
    public async Task<ActionResult<StudentDto>> Create(StudentRequest request, CancellationToken ct)
    {
        var student = new Student();
        request.ApplyTo(student);
        await _students.AddAsync(student, ct);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, StudentDto.FromEntity(student));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentRequest request, CancellationToken ct)
    {
        var student = await _students.GetByIdAsync(id, ct);
        if (student is null) return NotFound();

        request.ApplyTo(student);
        await _students.UpdateAsync(student, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await _students.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
