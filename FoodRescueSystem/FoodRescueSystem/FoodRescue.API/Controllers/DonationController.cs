using Microsoft.AspNetCore.Http;
using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonationController : ControllerBase
    {
        private readonly IDonationService _donationService;

        public DonationController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        // POST: api/Donation
        [HttpPost]
        public async Task<IActionResult> CreateDonation(CreateDonationDto dto)
        {
            var donation = await _donationService.CreateDonation(dto);
            return CreatedAtAction(nameof(GetAllDonations), new { id = donation.DonationId }, donation);
        }

        // GET: api/Donation
        [HttpGet]
        public async Task<IActionResult> GetAllDonations()
        {
            var donations = await _donationService.GetAllDonations();
            return Ok(donations);
        }
        // GET: api/Donation/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDonation(int id)
        {
            var donation = await _donationService.GetDonationById(id);

            if (donation == null)
                return NotFound();

            return Ok(donation);
        }

        // GET: api/Donation/user/1
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserDonations(int userId)
        {
            var donations = await _donationService.GetDonationsByUser(userId);
            return Ok(donations);
        }
        // PUT: api/Donation/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDonation(int id, UpdateDonationDto dto)
        {
            var donation = await _donationService.UpdateDonation(id, dto);

            if (donation == null)
                return NotFound();

            return Ok(donation);
        }

        // DELETE: api/Donation/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDonation(int id)
        {
            var deleted = await _donationService.DeleteDonation(id);

            if (!deleted)
                return NotFound();

            return Ok("Donation deleted successfully.");
        }
    }
}
