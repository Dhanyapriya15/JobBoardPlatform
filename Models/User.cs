namespace SimpleJobPortal.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "JobSeeker"; 
        public string? ResumePath { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyLogoPath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
