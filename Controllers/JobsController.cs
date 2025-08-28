using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleJobPortal.Data;
using SimpleJobPortal.Models;
using System.Security.Claims;

namespace SimpleJobPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public JobsController(ApplicationDbContext db) => _db = db;
        private int? GetEmployerId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out var employerId))
                return employerId;
            return null;
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateJob([FromBody] JobCreateDto dto)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Employer") return Forbid();
            var employerId = GetEmployerId();
            if (employerId == null) return Unauthorized("Invalid user ID");
            var emp = await _db.Users.FindAsync(employerId.Value);
            if (emp == null || emp.Role != "Employer") return Forbid();
            var job = new Job
            {
                EmployerId = employerId.Value,
                Title = dto.Title,
                Description = dto.Description,
                SalaryMin = dto.SalaryMin,
                SalaryMax = dto.SalaryMax,
                Location = dto.Location,
                JobType = dto.JobType,
                Category = dto.Category,
                ExpirationDate = dto.ExpirationDate,
                IsApproved = false
            };
            _db.Jobs.Add(job);
            await _db.SaveChangesAsync();
            return Ok(job);
        }
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateJob(int id, [FromBody] JobCreateDto dto)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Employer") return Forbid();
            var employerId = GetEmployerId();
            if (employerId == null) return Unauthorized("Invalid user ID");
            var job = await _db.Jobs.FindAsync(id);
            if (job == null) return NotFound();
            if (job.EmployerId != employerId.Value) return Forbid();
            job.Title = dto.Title;
            job.Description = dto.Description;
            job.SalaryMin = dto.SalaryMin;
            job.SalaryMax = dto.SalaryMax;
            job.Location = dto.Location;
            job.JobType = dto.JobType;
            job.Category = dto.Category;
            job.ExpirationDate = dto.ExpirationDate;
            await _db.SaveChangesAsync();
            return Ok(job);
        }
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Employer") return Forbid();
            var employerId = GetEmployerId();
            if (employerId == null) return Unauthorized("Invalid user ID");
            var job = await _db.Jobs.FindAsync(id);
            if (job == null) return NotFound();
            if (job.EmployerId != employerId.Value) return Forbid();
            _db.Jobs.Remove(job);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Deleted" });
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? title, [FromQuery] string? location,
                                                [FromQuery] string? category, [FromQuery] JobType? jobType,
                                                [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
                                                [FromQuery] string sort = "newest",
                                                [FromQuery] int? minSalary = null, [FromQuery] int? maxSalary = null)
        {
            var q = _db.Jobs.Include(j => j.Employer).Where(j => j.IsApproved);
            if (!string.IsNullOrEmpty(title)) q = q.Where(j => j.Title.Contains(title));
            if (!string.IsNullOrEmpty(location)) q = q.Where(j => j.Location!.Contains(location));
            if (!string.IsNullOrEmpty(category)) q = q.Where(j => j.Category!.Contains(category));
            if (jobType.HasValue) q = q.Where(j => j.JobType == jobType.Value);
            if (minSalary.HasValue) q = q.Where(j => (j.SalaryMin ?? 0) >= minSalary.Value);
            if (maxSalary.HasValue) q = q.Where(j => (j.SalaryMax ?? 0) <= maxSalary.Value);
            q = sort == "newest" ? q.OrderByDescending(j => j.CreatedAt) : q.OrderBy(j => j.CreatedAt);
            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(new { total, page, pageSize, items });
        }
        [HttpGet("my")]
        [Authorize]
        public async Task<IActionResult> MyJobs()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Employer") return Forbid();
            var employerId = GetEmployerId();
            if (employerId == null) return Unauthorized("Invalid user ID");
            var items = await _db.Jobs.Where(j => j.EmployerId == employerId.Value).ToListAsync();
            return Ok(items);
        }
        public class JobCreateDto
        {
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public int? SalaryMin { get; set; }
            public int? SalaryMax { get; set; }
            public string? Location { get; set; }
            public JobType JobType { get; set; } = JobType.FullTime;
            public string? Category { get; set; }
            public DateTime? ExpirationDate { get; set; }
        }
    }
}
