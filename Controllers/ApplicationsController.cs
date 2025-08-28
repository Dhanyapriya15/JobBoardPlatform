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
    public class ApplicationsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;
        public ApplicationsController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        [HttpPost("apply/{jobId}")]
        [Authorize]
        public async Task<IActionResult> Apply(int jobId, [FromForm] ApplyDto dto)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "JobSeeker")
                return Forbid();
            var seekerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(seekerIdStr))
                return Unauthorized("User ID not found in claims");
            var seekerId = int.Parse(seekerIdStr);
            var job = await _db.Jobs.FindAsync(jobId);
            if (job == null || !job.IsApproved)
                return BadRequest("Job not available");
            string? resumePath = null;
            if (dto.Resume != null && dto.Resume.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(dto.Resume.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await dto.Resume.CopyToAsync(stream);
                resumePath = $"/uploads/{fileName}";
            }
            var application = new Application
            {
                JobId = jobId,
                JobSeekerId = seekerId,
                ResumePath = resumePath,
                Message = dto.Message
            };
            _db.Applications.Add(application);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Applied" });
        }
        [HttpGet("job/{jobId}/applicants")]
        [Authorize]
        public async Task<IActionResult> GetApplicants(int jobId)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Employer")
                return Forbid();
            var employerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(employerIdStr))
                return Unauthorized("User ID not found in claims");
            var employerId = int.Parse(employerIdStr);
            var job = await _db.Jobs.FindAsync(jobId);
            if (job == null || job.EmployerId != employerId)
                return Forbid();

            var apps = await _db.Applications
                .Include(a => a.JobSeeker)
                .Where(a => a.JobId == jobId)
                .ToListAsync();

            return Ok(apps);
        }
        public class ApplyDto
        {
            public IFormFile? Resume { get; set; }
            public string? Message { get; set; }
        }
    }
}
