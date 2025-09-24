using Application.DTOs;

namespace Application.Interfaces
{
    public interface IProjectRepository
    {
        Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();
    }
}