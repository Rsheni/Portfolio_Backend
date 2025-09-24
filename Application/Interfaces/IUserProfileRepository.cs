using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IUserProfileRepository
    {
        Task<UserProfile?> GetProfileAsync();
    }
}