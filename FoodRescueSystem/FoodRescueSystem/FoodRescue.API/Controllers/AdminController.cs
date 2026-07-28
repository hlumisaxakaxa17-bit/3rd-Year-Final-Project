using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // =========================
        // BENEFICIARY ENDPOINTS
        // =========================

        [HttpGet("beneficiaries")]
        public async Task<IActionResult> GetAllBeneficiaries()
        {
            var beneficiaries =
                await _adminService.GetAllBeneficiaries();

            return Ok(beneficiaries);
        }

        [HttpGet("beneficiaries/{id}")]
        public async Task<IActionResult> GetBeneficiaryById(int id)
        {
            var beneficiary =
                await _adminService.GetBeneficiaryById(id);

            if (beneficiary == null)
            {
                return NotFound(new
                {
                    message = "Beneficiary not found."
                });
            }

            return Ok(beneficiary);
        }

        [HttpPut("beneficiaries/{id}/verification")]
        public async Task<IActionResult> UpdateBeneficiaryVerification(
            int id,
            UpdateBeneficiaryVerificationDto dto)
        {
            try
            {
                var beneficiary =
                    await _adminService
                        .UpdateBeneficiaryVerification(id, dto);

                if (beneficiary == null)
                {
                    return NotFound(new
                    {
                        message = "Beneficiary not found."
                    });
                }

                return Ok(beneficiary);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        // =========================
        // DONATION ENDPOINTS
        // =========================

        [HttpGet("donations")]
        public async Task<IActionResult> GetAllDonations()
        {
            var donations =
                await _adminService.GetAllDonations();

            return Ok(donations);
        }

        [HttpGet("donations/pending")]
        public async Task<IActionResult> GetPendingDonations()
        {
            var donations =
                await _adminService.GetPendingDonations();

            return Ok(donations);
        }

        [HttpGet("donations/{id}")]
        public async Task<IActionResult> GetDonationById(int id)
        {
            var donation =
                await _adminService.GetDonationById(id);

            if (donation == null)
            {
                return NotFound(new
                {
                    message = "Donation not found."
                });
            }

            return Ok(donation);
        }

        [HttpPut("donations/{id}/status")]
        public async Task<IActionResult> UpdateDonationStatus(
            int id,
            UpdateDonationApprovalDto dto)
        {
            try
            {
                var donation =
                    await _adminService
                        .UpdateDonationStatus(id, dto);

                if (donation == null)
                {
                    return NotFound(new
                    {
                        message = "Donation not found."
                    });
                }

                return Ok(donation);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var dashboard =
                await _adminService.GetDashboardSummary();

            return Ok(dashboard);
        }
    }
}