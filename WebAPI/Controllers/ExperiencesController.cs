using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExperiencesController : ControllerBase
    {
        private readonly IExperienceRepository _experienceRepository;

        public ExperiencesController(IExperienceRepository experienceRepository)
        {
            _experienceRepository = experienceRepository;
        }

        // GET: /api/experiences
        [HttpGet]
        public async Task<IActionResult> GetExperiences()
        {
            var experiences = await _experienceRepository.GetAllExperiencesAsync();
            return Ok(experiences);
        }

        // POST: /api/experiences
        [HttpPost]
        public async Task<IActionResult> CreateExperience([FromBody] Experience newExperience)
        {
            if (newExperience == null) return BadRequest();
            var createdExperience = await _experienceRepository.CreateExperienceAsync(newExperience);
            return CreatedAtAction(nameof(GetExperiences), new { id = createdExperience.Id }, createdExperience);
        }

        // PUT: /api/experiences/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExperience(int id, [FromBody] Experience updatedExperience)
        {
            if (updatedExperience == null) return BadRequest();
            var result = await _experienceRepository.UpdateExperienceAsync(id, updatedExperience);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // DELETE: /api/experiences/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExperience(int id)
        {
            var success = await _experienceRepository.DeleteExperienceAsync(id);
            if (!success) return NotFound();
            return NoContent(); // Standard response for a successful delete
        }
    }
}