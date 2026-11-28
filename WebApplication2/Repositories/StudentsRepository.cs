using IE3_P1.Data;
using IE3_P1.DTO.Students;
using Microsoft.EntityFrameworkCore;

namespace IE3_P1.Repositories;

public class StudentsRepository : IStudentsRepository
{
    private readonly SqliteDbContext _context;

    public StudentsRepository(SqliteDbContext context) => _context = context;

    public async Task<IEnumerable<StudentResponse>> GetAllAsync() =>
        await _context.Students
            .Select(x => new StudentResponse { Id = x.Id, Name = x.Name, Email = x.Email, Gender = x.Gender, CourseId = x.CourseId })
            .ToListAsync();

    public async Task<StudentResponse?> GetByIdAsync(int id)
    {
        var entity = await _context.Students.FindAsync(id);
        return entity == null ? null : new StudentResponse { Id = entity.Id, Name = entity.Name, Email = entity.Email, Gender = entity.Gender, CourseId = entity.CourseId };
    }

    public async Task UpdateAsync(int id, UpdateStudentRequest dto)
    {
        var entity = await _context.Students.FindAsync(id)
            ?? throw new KeyNotFoundException($"Student with Id {id} not found.");

        if (dto.Name != null) entity.Name = dto.Name;
        if (dto.Email != null) entity.Email = dto.Email;
        if (dto.Gender.HasValue) entity.Gender = dto.Gender.Value;
        // The page sends 0 when the Course ID box is empty; keep the current course then.
        if (dto.CourseId is > 0)
        {
            if (!await _context.Courses.AnyAsync(c => c.Id == dto.CourseId))
                throw new ArgumentException($"Course with Id {dto.CourseId} not found.");
            entity.CourseId = dto.CourseId.Value;
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Students.FindAsync(id)
            ?? throw new KeyNotFoundException($"Student with Id {id} not found.");

        _context.Students.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
