using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserProfileRepository : IUserProfileRepository
    {
        private readonly ApplicationDbContext _context;
        public UserProfileRepository(ApplicationDbContext context) { _context = context; }

        public async Task<UserProfile?> GetProfileAsync()
        {
            // This is the only method this repository needs now.
            return await _context.UserProfiles.FirstOrDefaultAsync();
        }
    }
}