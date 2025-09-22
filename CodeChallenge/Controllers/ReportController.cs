using CodeChallenge.Data;
using CodeChallenge.Data.Entities;
using CodeChallenge.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeChallenge.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly ILogger<ReportController> _logger;
        private readonly ReportContext _context;

        public ReportController(ILogger<ReportController> logger, ReportContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet()]
        public async Task<IEnumerable<ReportEntity>> Get([FromQuery] string? status)
        {
            if (string.IsNullOrEmpty(status))
            {
                return await _context.Reports.ToListAsync();
            }
            return await _context.Reports.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToListAsync();
        }

        [HttpPost()]
        public async Task<ReportEntity> Post([FromBody] NewReportDto report)
        {
            ReportEntity newReport = new()
            {
                Id = _context.Reports.Count() + 1,
                Title = report.Title,
                Content = report.Content,
                Status = report.Status,
                CreatedDate = DateTime.Now
            };

            _context.Add(newReport);
            await _context.SaveChangesAsync();
            return newReport;
        }
    }
}
