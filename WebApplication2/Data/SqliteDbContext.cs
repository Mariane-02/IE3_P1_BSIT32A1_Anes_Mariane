using Microsoft.EntityFrameworkCore;

namespace IE3_P1.Data;

public class SqliteDbContext : DbContext
{
    public SqliteDbContext(DbContextOptions<SqliteDbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // A subject can belong to many enrolments, so this is many-to-many.
        modelBuilder.Entity<Enrollment>().HasMany(e => e.Subjects).WithMany();
    }
}
