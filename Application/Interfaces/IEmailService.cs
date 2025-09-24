using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IEmailService
    {
        Task SendContactEmailAsync(ContactMessage message);
    }
}