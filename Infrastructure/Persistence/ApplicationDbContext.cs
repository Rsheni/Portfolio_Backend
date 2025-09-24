using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Technology> Technologies { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Seed Technologies ---
            modelBuilder.Entity<Technology>().HasData(
                new { Id = 1, Name = "React" },
                new { Id = 2, Name = "TypeScript" },
                new { Id = 3, Name = "Node.js" },
                new { Id = 4, Name = "PostgreSQL" },
                new { Id = 5, Name = "Python" },
                new { Id = 6, Name = "D3.js" },
                new { Id = 7, Name = "TensorFlow" },
                new { Id = 8, Name = "React Native" },
                new { Id = 9, Name = "Firebase" },
                new { Id = 10, Name = "Redux" },
                new { Id = 11, Name = ".NET" }
            );

            // --- Seed Projects ---
            modelBuilder.Entity<Project>().HasData(
                new { Id = 1, Title = "E-Commerce Platform", Description = "A full-stack e-commerce solution with modern UI/UX...", Image = "/placeholder.svg", GithubUrl = "https://github.com/...", LiveUrl = "https://your-ecommerce.com", Featured = true },
                new { Id = 2, Title = "AI-Powered Analytics", Description = "Data visualization platform with machine learning insights...", Image = "/placeholder.svg", GithubUrl = "https://github.com/...", LiveUrl = "https://your-analytics.com", Featured = true },
                new { Id = 3, Title = "Mobile Fitness App", Description = "Cross-platform fitness tracking app with social features...", Image = "/placeholder.svg", GithubUrl = "https://github.com/...", LiveUrl = "https://your-fitness-app.com", Featured = false },
                new { Id = 4, Title = "My Portfolio Website", Description = "The very website you are looking at now!...", Image = "/placeholder.svg", GithubUrl = "https://github.com/...", LiveUrl = "#", Featured = true }
            );

            // --- Seed ProjectTechnology (Many-to-Many Relationship) ---
            modelBuilder.Entity("ProjectTechnology").HasData(
                new { ProjectsId = 1, TechnologiesId = 1 }, new { ProjectsId = 1, TechnologiesId = 2 }, new { ProjectsId = 1, TechnologiesId = 3 }, new { ProjectsId = 1, TechnologiesId = 4 },
                new { ProjectsId = 2, TechnologiesId = 5 }, new { ProjectsId = 2, TechnologiesId = 1 }, new { ProjectsId = 2, TechnologiesId = 6 }, new { ProjectsId = 2, TechnologiesId = 7 },
                new { ProjectsId = 3, TechnologiesId = 8 }, new { ProjectsId = 3, TechnologiesId = 9 }, new { ProjectsId = 3, TechnologiesId = 10 }, new { ProjectsId = 3, TechnologiesId = 3 },
                new { ProjectsId = 4, TechnologiesId = 1 }, new { ProjectsId = 4, TechnologiesId = 2 }, new { ProjectsId = 4, TechnologiesId = 11 }
            );

            // --- Seed Skills ---
            modelBuilder.Entity<Skill>().HasData(
                new { Id = 1, Name = "React", Level = 95, Category = "Frontend" },
                new { Id = 2, Name = "TypeScript", Level = 90, Category = "Language" },
                new { Id = 3, Name = "Next.js", Level = 88, Category = "Framework" },
                new { Id = 4, Name = "UI/UX Design", Level = 85, Category = "Design" },
                new { Id = 5, Name = "Mobile Dev", Level = 80, Category = "Mobile" },
                new { Id = 6, Name = "Node.js", Level = 82, Category = "Backend" }
            );

            // --- Seed Experiences ---
            modelBuilder.Entity<Experience>().HasData(
                new { Id = 1, Title = "Senior Frontend Developer", Company = "Tech Innovations Inc.", Period = "2022 - Present", Description = "Leading frontend development..." },
                new { Id = 2, Title = "Full Stack Developer", Company = "Digital Solutions Co.", Period = "2020 - 2022", Description = "Developed and maintained web applications..." },
                new { Id = 3, Title = "UI/UX Designer", Company = "Creative Studio", Period = "2019 - 2020", Description = "Designed user interfaces..." }
            );

            // --- Seed User Profile (Using a URL for the CV) ---
            modelBuilder.Entity<UserProfile>().HasData(
                new
                {
                    Id = 1,
                    Name = "Sehani Dilmika",
                    JobTitle = "Creative Full Stack Developer",
                    AboutMe = "I'm a passionate full-stack developer...",
                    Email = "sehani@example.com",
                    PhoneNumber = "+1 (555) 123-4567",
                    LinkedInUrl = "https://linkedin.com/in/yourusername",
                    GithubUrl = "https://github.com/yourusername",
                    ImageUrl = "/profile.jpg",
                    CvUrl = "https://drive.google.com/file/d/1RBdzjpiSo1Ezl1QXrqdR_M1wBKnjotrH/view?usp=sharing" // <-- REPLACE THIS URL
                }
            );
        }
    }
}