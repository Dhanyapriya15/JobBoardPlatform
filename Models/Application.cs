namespace SimpleJobPortal.Models
{
    public enum ApplicationStatus { Applied = 0, Shortlisted = 1, Rejected = 2, Hired = 3 }
    public class Application
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public Job? Job { get; set; }
        public int JobSeekerId { get; set; }   
        public User? JobSeeker { get; set; }
        public string? ResumePath { get; set; }
        public string? Message { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    }
}
