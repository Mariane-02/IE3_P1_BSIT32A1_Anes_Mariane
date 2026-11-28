using IE3_P1.DTO.Subjects;
using IE3_P1.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace IE3_P1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubjectsController : ControllerBase
{
    private readonly ISubjectsRepository _repository;

    public SubjectsController(ISubjectsRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SubjectResponse>>> GetSubjects() => Ok(await _repository.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<SubjectResponse>> GetSubjectById(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CreateSubjectResponse>> CreateSubject([FromBody] CreateSubjectRequest request)
    {
        var created = await _repository.CreateAsync(request);
        return CreatedAtAction(nameof(GetSubjectById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSubject(int id, [FromBody] UpdateSubjectRequest request)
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
    public async Task<IActionResult> DeleteSubject(int id)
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
