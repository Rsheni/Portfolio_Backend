using Application.DTOs;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IExperienceRepository
    {
        // READ
        Task<IEnumerable<ExperienceDto>> GetAllExperiencesAsync();

        // CREATE
        Task<ExperienceDto> CreateExperienceAsync(Experience newExperience);

        // UPDATE (EDIT)
        Task<ExperienceDto?> UpdateExperienceAsync(int id, Experience updatedExperience);

        // DELETE
        Task<bool> DeleteExperienceAsync(int id);
    }
}