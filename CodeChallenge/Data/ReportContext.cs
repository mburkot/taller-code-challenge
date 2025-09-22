using CodeChallenge.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeChallenge.Data
{
    public class ReportContext : DbContext
    {
        public ReportContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<ReportEntity> Reports { get; set; }
    }
}
