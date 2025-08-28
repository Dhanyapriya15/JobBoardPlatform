using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleJobPortal.Data;
using SimpleJobPortal.Models;

namespace SimpleJobPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) => _db = db;

        [HttpGet("jobs/pending")]
        public async Task<IActionResult> PendingJobs() =>
            Ok(await _db.Jobs.Where(j => !j.IsApproved).ToListAsync());
        [HttpPost("jobs/{id}/approve")]
        public async Task<IActionResult> ApproveJob(int id, [FromQuery] bool approve = true)
        {
            var job = await _db.Jobs.FindAsync(id);
            if (job == null) return NotFound();
            job.IsApproved = approve;
            await _db.SaveChangesAsync();
            return Ok(job);
        }
        [HttpGet("users")]
        public async Task<IActionResult> Users() => Ok(await _db.Users.ToListAsync());
    }
}
