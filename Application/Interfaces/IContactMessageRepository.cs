using Application.DTOs;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IContactMessageRepository
    {
        Task<ContactMessageDto> CreateMessageAsync(ContactMessage newMessage);
    }
}