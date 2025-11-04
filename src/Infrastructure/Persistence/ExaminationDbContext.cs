using Microsoft.EntityFrameworkCore;
using Examination.Domain.Entities;
namespace Examination.Infrastructure.Persistence
{
    public class ExaminationDbContext : DbContext
    {
        public ExaminationDbContext(DbContextOptions<ExaminationDbContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Exam> Exams { get; set; }
    }
}
