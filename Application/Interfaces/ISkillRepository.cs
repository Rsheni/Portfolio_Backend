using Application.DTOs;

namespace Application.Interfaces
{
    public interface ISkillRepository
    {
        Task<IEnumerable<SkillDto>> GetAllSkillsAsync();
    }
}