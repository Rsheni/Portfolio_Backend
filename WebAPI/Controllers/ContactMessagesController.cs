// --- THIS IS THE FIX: Added the missing using statement ---
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactMessagesController : ControllerBase
    {
        private readonly IContactMessageRepository _contactMessageRepository;
        private readonly IEmailService _emailService;

        public ContactMessagesController(
            IContactMessageRepository contactMessageRepository,
            IEmailService emailService)
        {
            _contactMessageRepository = contactMessageRepository;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage([FromBody] ContactMessage message)
        {
            if (message == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdMessage = await _contactMessageRepository.CreateMessageAsync(message);

            try
            {
                await _emailService.SendContactEmailAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }

            return CreatedAtAction(nameof(CreateMessage), new { id = createdMessage.Id }, createdMessage);
        }
    }
}