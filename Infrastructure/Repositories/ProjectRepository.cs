using Application.DTOs;
using Application.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
        {
            return await _context.Projects
                // Include the related Technology data in the query
                .Include(p => p.Technologies)
                // Project the data into our DTO shape
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Image = p.Image,
                    GithubUrl = p.GithubUrl,
                    LiveUrl = p.LiveUrl,
                    Featured = p.Featured,
                    Technologies = p.Technologies.Select(t => t.Name).ToList()
                })
                .ToListAsync();
        }
    }
}