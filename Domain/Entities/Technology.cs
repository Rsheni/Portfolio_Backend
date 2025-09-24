namespace Domain.Entities
{
    public class Technology
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // This defines the other side of the relationship
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}