namespace Domain.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty; // Will store the path/URL to the image
        public string GithubUrl { get; set; } = string.Empty;
        public string LiveUrl { get; set; } = string.Empty;
        public bool Featured { get; set; }

        // This creates the relationship: a Project can have many Technologies
        public ICollection<Technology> Technologies { get; set; } = new List<Technology>();
    }
}