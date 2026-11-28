using IE3_P1.Data;
using IE3_P1.DTO.Enrolments;
using Microsoft.EntityFrameworkCore;

namespace IE3_P1.Repositories;

public class EnrollmentsRepository : IEnrollmentsRepository
{
    private readonly SqliteDbContext _context;

    public EnrollmentsRepository(SqliteDbContext context) => _context = context;

    public async Task<IEnumerable<GetEnrollmentDetailDTO>> GetAllAsync() =>
        await _context.Enrollments
            .Select(e => new GetEnrollmentDetailDTO { Id = e.Id, StudentId = e.StudentId, CourseId = e.CourseId, EnrollDate = e.EnrollDate })
            .ToListAsync();

    public async Task<GetEnrollmentDetailDTO?> GetByIdAsync(int id)
    {
        var e = await _context.Enrollments.FindAsync(id);
        return e == null ? null : new GetEnrollmentDetailDTO { Id = e.Id, StudentId = e.StudentId, CourseId = e.CourseId, EnrollDate = e.EnrollDate };
    }

    // The only place a Student is ever created.
    public async Task<CreateEnrollmentResponse> CreateAsync(CreateEnrollmentRequest dto)
    {
        var course = await _context.Courses.FindAsync(dto.CourseId)
            ?? throw new ArgumentException($"Course with Id {dto.CourseId} not found.");

        var student = new Student { Name = dto.Name, Email = dto.Email, Gender = dto.Gender, CourseId = course.Id };

        var subjectIds = dto.SubjectIds ?? new List<int>();
        var enrollment = new Enrollment
        {
            Student = student,
            CourseId = course.Id,
            EnrollDate = dto.EnrollDate,
            Subjects = await _context.Subjects.Where(s => subjectIds.Contains(s.Id)).ToListAsync()
        };

        // One SaveChanges call is one transaction: student and enrolment are saved together or not at all.
        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();

        return new CreateEnrollmentResponse
        {
            Id = enrollment.Id,
            StudentId = student.Id,
            CourseId = course.Id,
            EnrollDate = enrollment.EnrollDate,
            Subjects = enrollment.Subjects.Select(s => new CreateEnrollmentResponse.SubjectSummary { Id = s.Id, Name = s.Name }).ToList(),
            Student = new CreateEnrollmentResponse.StudentDetails { Id = student.Id, Name = student.Name, Email = student.Email, Gender = student.Gender, CourseId = student.CourseId },
            Course = new CreateEnrollmentResponse.CourseSummary { Id = course.Id, Name = course.Title }
        };
    }

    public async Task UpdateAsync(int id, UpdateEnrollmentRequest dto)
    {
        var enrollment = await _context.Enrollments.FindAsync(id)
            ?? throw new KeyNotFoundException($"Enrollment with Id {id} not found.");

        if (dto.StudentId.HasValue)
        {
            if (!await _context.Students.AnyAsync(s => s.Id == dto.StudentId))
                throw new ArgumentException($"Student with Id {dto.StudentId} not found.");
            enrollment.StudentId = dto.StudentId.Value;
        }
        if (dto.CourseId.HasValue)
        {
            if (!await _context.Courses.AnyAsync(c => c.Id == dto.CourseId))
                throw new ArgumentException($"Course with Id {dto.CourseId} not found.");
            enrollment.CourseId = dto.CourseId.Value;
        }
        if (dto.EnrollDate.HasValue) enrollment.EnrollDate = dto.EnrollDate.Value;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id)
            ?? throw new KeyNotFoundException($"Enrollment with Id {id} not found.");

        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();
    }
}
