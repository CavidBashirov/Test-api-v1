using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    // In-memory storage (no database). Data resets when the app restarts.
    private static readonly List<Student> Students =
    [
        new Student { Id = 1, FirstName = "Ali", LastName = "Aliyev", Email = "ali@example.com", Age = 20 },
        new Student { Id = 2, FirstName = "Leyla", LastName = "Mammadova", Email = "leyla@example.com", Age = 22 }
    ];

    private static int _nextId = 3;

    // GET: api/students
    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll()
    {
        return Ok(Students);
    }

    // GET: api/students/1
    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById(int id)
    {
        var student = Students.FirstOrDefault(s => s.Id == id);
        return student is null ? NotFound() : Ok(student);
    }

    // GET: api/students/search?name=ali&minAge=18&maxAge=25
    // All parameters are optional and combined with AND.
    // "name" matches first name, last name or email (case-insensitive, partial match).
    [HttpGet("search")]
    public ActionResult<IEnumerable<Student>> Search(
        [FromQuery] string? name,
        [FromQuery] int? minAge,
        [FromQuery] int? maxAge)
    {
        IEnumerable<Student> result = Students;

        if (!string.IsNullOrWhiteSpace(name))
        {
            var term = name.Trim();
            result = result.Where(s =>
                s.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.LastName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.Email.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (minAge.HasValue)
            result = result.Where(s => s.Age >= minAge.Value);

        if (maxAge.HasValue)
            result = result.Where(s => s.Age <= maxAge.Value);

        return Ok(result.ToList());
    }

    // POST: api/students
    [HttpPost]
    public ActionResult<Student> Create(Student student)
    {
        student.Id = _nextId++;
        Students.Add(student);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    // PUT: api/students/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Student updated)
    {
        var student = Students.FirstOrDefault(s => s.Id == id);
        if (student is null) return NotFound();

        student.FirstName = updated.FirstName;
        student.LastName = updated.LastName;
        student.Email = updated.Email;
        student.Age = updated.Age;

        return NoContent();
    }

    // DELETE: api/students/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var student = Students.FirstOrDefault(s => s.Id == id);
        if (student is null) return NotFound();

        Students.Remove(student);
        return NoContent();
    }
}
