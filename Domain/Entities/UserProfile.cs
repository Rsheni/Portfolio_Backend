namespace Domain.Entities
{
    public class UserProfile
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string AboutMe { get; set; } = string.Empty; // For the main paragraph
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string LinkedInUrl { get; set; } = string.Empty;
        public string GithubUrl { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string? CvUrl { get; set; }
    }
}