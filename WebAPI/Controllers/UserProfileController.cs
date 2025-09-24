using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // URL: /api/userprofile
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileRepository _userProfileRepository;
        public UserProfileController(IUserProfileRepository userProfileRepository)
        {
            _userProfileRepository = userProfileRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var profile = await _userProfileRepository.GetProfileAsync();
            if (profile == null) return NotFound();
            return Ok(profile);
        }

        [HttpGet("cv/download")]
        public async Task<IActionResult> DownloadCv()
        {
            var profile = await _userProfileRepository.GetProfileAsync();
            if (profile == null || string.IsNullOrEmpty(profile.CvUrl))
            {
                return NotFound("CV not found.");
            }
            // Redirect the user's browser to the public URL
            return Redirect(profile.CvUrl);
        }
    }
}