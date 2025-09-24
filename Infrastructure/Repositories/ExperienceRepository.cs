using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ExperienceRepository : IExperienceRepository
    {
        private readonly ApplicationDbContext _context;

        public ExperienceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- READ ---
        public async Task<IEnumerable<ExperienceDto>> GetAllExperiencesAsync()
        {
            return await _context.Experiences
                .OrderByDescending(e => e.Id)
                .Select(e => new ExperienceDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Company = e.Company,
                    Period = e.Period,
                    Description = e.Description
                })
                .ToListAsync();
        }

        // --- CREATE ---
        public async Task<ExperienceDto> CreateExperienceAsync(Experience newExperience)
        {
            _context.Experiences.Add(newExperience);
            await _context.SaveChangesAsync();

            return new ExperienceDto
            {
                Id = newExperience.Id,
                Title = newExperience.Title,
                Company = newExperience.Company,
                Period = newExperience.Period,
                Description = newExperience.Description
            };
        }

        // --- UPDATE (EDIT) ---
        public async Task<ExperienceDto?> UpdateExperienceAsync(int id, Experience updatedExperience)
        {
            var existingExperience = await _context.Experiences.FindAsync(id);
            if (existingExperience == null)
            {
                return null; // Not found
            }

            existingExperience.Title = updatedExperience.Title;
            existingExperience.Company = updatedExperience.Company;
            existingExperience.Period = updatedExperience.Period;
            existingExperience.Description = updatedExperience.Description;

            await _context.SaveChangesAsync();

            return new ExperienceDto
            {
                Id = existingExperience.Id,
                Title = existingExperience.Title,
                Company = existingExperience.Company,
                Period = existingExperience.Period,
                Description = existingExperience.Description
            };
        }

        // --- DELETE ---
        public async Task<bool> DeleteExperienceAsync(int id)
        {
            var experienceToDelete = await _context.Experiences.FindAsync(id);
            if (experienceToDelete == null)
            {
                return false; // Not found
            }

            _context.Experiences.Remove(experienceToDelete);
            await _context.SaveChangesAsync();

            return true; // Success
        }
    }
}