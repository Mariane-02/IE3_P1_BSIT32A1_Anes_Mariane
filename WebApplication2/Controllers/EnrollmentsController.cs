using IE3_P1.DTO.Enrolments;
using IE3_P1.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace IE3_P1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentsRepository _repository;

    public EnrollmentsController(IEnrollmentsRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetEnrollmentDetailDTO>>> GetEnrollments() => Ok(await _repository.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<GetEnrollmentDetailDTO>> GetEnrollmentById(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CreateEnrollmentResponse>> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
    {
        try
        {
            var created = await _repository.CreateAsync(request);
            return CreatedAtAction(nameof(GetEnrollmentById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEnrollment(int id, [FromBody] UpdateEnrollmentRequest request)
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
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEnrollment(int id)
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
