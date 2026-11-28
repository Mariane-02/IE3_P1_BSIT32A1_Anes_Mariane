using IE3_P1.DTO.Courses;
using IE3_P1.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace IE3_P1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICoursesRepository _repository;

    public CoursesController(ICoursesRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseResponse>>> GetCourses() => Ok(await _repository.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseResponse>> GetCourseById(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CreateCourseResponse>> CreateCourse([FromBody] CreateCourseRequest request)
    {
        var created = await _repository.CreateAsync(request);
        return CreatedAtAction(nameof(GetCourseById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseRequest request)
    {
        try
        {
            await _repository.UpdateAsync(id, request);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
