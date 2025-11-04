using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Examination.Infrastructure.Persistence
{
    public class ExaminationDbContextFactory : IDesignTimeDbContextFactory<ExaminationDbContext>
    {
        public ExaminationDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<ExaminationDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new ExaminationDbContext(optionsBuilder.Options);
        }
    }
}
