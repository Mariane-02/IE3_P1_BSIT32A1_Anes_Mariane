using IE3_P1.Data;
using IE3_P1.DTO.Courses;
using Microsoft.EntityFrameworkCore;

namespace IE3_P1.Repositories;

public class CoursesRepository : ICoursesRepository
{
    private readonly SqliteDbContext _context;

    public CoursesRepository(SqliteDbContext context) => _context = context;

    public async Task<IEnumerable<CourseResponse>> GetAllAsync() =>
        await _context.Courses
            .Select(x => new CourseResponse { Id = x.Id, Code = x.Code, Title = x.Title, Subject = x.Subject, Credits = x.Credits })
            .ToListAsync();

    public async Task<CourseResponse?> GetByIdAsync(int id)
    {
        var entity = await _context.Courses.FindAsync(id);
        return entity == null ? null : new CourseResponse { Id = entity.Id, Code = entity.Code, Title = entity.Title, Subject = entity.Subject, Credits = entity.Credits };
    }

    public async Task<CreateCourseResponse> CreateAsync(CreateCourseRequest dto)
    {
        var entity = new Course { Code = dto.Code, Title = dto.Title, Subject = dto.Subject, Credits = dto.Credits };
        _context.Courses.Add(entity);
        await _context.SaveChangesAsync();
        return new CreateCourseResponse { Id = entity.Id, Code = entity.Code, Title = entity.Title, Subject = entity.Subject, Credits = entity.Credits };
    }

    public async Task UpdateAsync(int id, UpdateCourseRequest dto)
    {
        var entity = await _context.Courses.FindAsync(id)
            ?? throw new KeyNotFoundException($"Course with Id {id} not found.");

        if (dto.Code != null) entity.Code = dto.Code;
        if (dto.Title != null) entity.Title = dto.Title;
        if (dto.Subject != null) entity.Subject = dto.Subject;
        if (dto.Credits.HasValue) entity.Credits = dto.Credits.Value;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Courses.FindAsync(id)
            ?? throw new KeyNotFoundException($"Course with Id {id} not found.");

        _context.Courses.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
