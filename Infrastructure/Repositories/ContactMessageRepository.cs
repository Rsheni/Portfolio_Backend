using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ContactMessageRepository : IContactMessageRepository
    {
        private readonly ApplicationDbContext _context;

        public ContactMessageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ContactMessageDto> CreateMessageAsync(ContactMessage newMessage)
        {
            // The database will set the Id and the DateSent is already set in the entity
            _context.ContactMessages.Add(newMessage);
            await _context.SaveChangesAsync();

            // Map the created entity to a DTO to return to the controller
            return new ContactMessageDto
            {
                Id = newMessage.Id,
                FirstName = newMessage.FirstName,
                LastName = newMessage.LastName,
                Email = newMessage.Email,
                Subject = newMessage.Subject,
                Message = newMessage.Message,
                DateSent = newMessage.DateSent
            };
        }
    }
}