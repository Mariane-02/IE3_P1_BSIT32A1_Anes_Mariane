using IE3_P1.Data;
using IE3_P1.DTO.Subjects;
using Microsoft.EntityFrameworkCore;

namespace IE3_P1.Repositories;

public class SubjectsRepository : ISubjectsRepository
{
    private readonly SqliteDbContext _context;

    public SubjectsRepository(SqliteDbContext context) => _context = context;

    public async Task<IEnumerable<SubjectResponse>> GetAllAsync() =>
        await _context.Subjects
            .Select(x => new SubjectResponse { Id = x.Id, Code = x.Code, Name = x.Name, Description = x.Description })
            .ToListAsync();

    public async Task<SubjectResponse?> GetByIdAsync(int id)
    {
        var entity = await _context.Subjects.FindAsync(id);
        return entity == null ? null : new SubjectResponse { Id = entity.Id, Code = entity.Code, Name = entity.Name, Description = entity.Description };
    }

    public async Task<CreateSubjectResponse> CreateAsync(CreateSubjectRequest dto)
    {
        var entity = new Subject { Code = dto.Code, Name = dto.Name, Description = dto.Description };
        _context.Subjects.Add(entity);
        await _context.SaveChangesAsync();
        return new CreateSubjectResponse { Id = entity.Id, Code = entity.Code, Name = entity.Name, Description = entity.Description };
    }

    public async Task UpdateAsync(int id, UpdateSubjectRequest dto)
    {
        var entity = await _context.Subjects.FindAsync(id)
            ?? throw new KeyNotFoundException($"Subject with Id {id} not found.");

        if (dto.Code != null) entity.Code = dto.Code;
        if (dto.Name != null) entity.Name = dto.Name;
        if (dto.Description != null) entity.Description = dto.Description;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Subjects.FindAsync(id)
            ?? throw new KeyNotFoundException($"Subject with Id {id} not found.");

        _context.Subjects.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
