using Microsoft.AspNetCore.Http;
using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BeneficiaryController : ControllerBase
    {
        private readonly IBeneficiaryService _beneficiaryService;

        public BeneficiaryController(
            IBeneficiaryService beneficiaryService)
        {
            _beneficiaryService = beneficiaryService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBeneficiary(
            CreateBeneficiaryDto dto)
        {
            try
            {
                var beneficiary =
                    await _beneficiaryService
                        .CreateBeneficiary(dto);

                return CreatedAtAction(
                    nameof(GetBeneficiaryById),
                    new { id = beneficiary.BeneficiaryId },
                    beneficiary);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBeneficiaries()
        {
            var beneficiaries =
                await _beneficiaryService
                    .GetAllBeneficiaries();

            return Ok(beneficiaries);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBeneficiaryById(int id)
        {
            var beneficiary =
                await _beneficiaryService
                    .GetBeneficiaryById(id);

            if (beneficiary == null)
            {
                return NotFound(new
                {
                    message = "Beneficiary not found."
                });
            }

            return Ok(beneficiary);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetBeneficiaryByUserId(
            int userId)
        {
            var beneficiary =
                await _beneficiaryService
                    .GetBeneficiaryByUserId(userId);

            if (beneficiary == null)
            {
                return NotFound(new
                {
                    message = "Beneficiary not found."
                });
            }

            return Ok(beneficiary);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBeneficiary(
            int id,
            UpdateBeneficiaryDto dto)
        {
            var beneficiary =
                await _beneficiaryService
                    .UpdateBeneficiary(id, dto);

            if (beneficiary == null)
            {
                return NotFound(new
                {
                    message = "Beneficiary not found."
                });
            }

            return Ok(beneficiary);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBeneficiary(int id)
        {
            try
            {
                var deleted =
                    await _beneficiaryService
                        .DeleteBeneficiary(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Beneficiary not found."
                    });
                }

                return Ok(new
                {
                    message = "Beneficiary deleted successfully."
                });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }
    }
}
