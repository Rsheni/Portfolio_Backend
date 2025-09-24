namespace Domain.Entities
{
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public string Category { get; set; } = string.Empty;
        // Note: The 'icon' is a frontend concern. The frontend will map the 'Name' to a Lucide icon component.
    }
}