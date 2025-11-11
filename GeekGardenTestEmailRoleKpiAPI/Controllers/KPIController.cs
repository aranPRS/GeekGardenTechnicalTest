using GeekGardenTestEmailRoleKpiAPI.Data;
using GeekGardenTestEmailRoleKpiAPI.Model;
using GeekGardenTestEmailRoleKpiAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeekGardenTestEmailRoleKpiAPI.Controllers
{
    [ApiController]
    [Route("api/kpi-summary")]
    public class KPIController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KPIController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetKpiSummary()
        {
            var summary = await _context.Companies
                .Include(c => c.Kpis)
                .Select(c => new
                {
                    Company = c.Name,
                    AverageKpi = c.Kpis.Any() ? Math.Floor(c.Kpis.Average(k => k.Score)) : 0
                })
                .ToListAsync();

            return Ok(summary);
        }
    }
}
