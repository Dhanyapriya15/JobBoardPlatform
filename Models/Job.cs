namespace SimpleJobPortal.Models
{
    public enum JobType { FullTime = 0, PartTime = 1, Contract = 2, Internship = 3, Remote = 4 }
    public class Job
    {
        public int Id { get; set; }
        public int EmployerId { get; set; }      
        public User? Employer { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int? SalaryMin { get; set; }
        public int? SalaryMax { get; set; }
        public string? Location { get; set; }
        public JobType JobType { get; set; } = JobType.FullTime;
        public string? Category { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public bool IsApproved { get; set; } = false; 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
