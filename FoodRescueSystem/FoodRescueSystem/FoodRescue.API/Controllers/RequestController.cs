using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequestController : ControllerBase
    {
        private readonly IRequestService _requestService;

        public RequestController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRequest(
            CreateRequestDto dto)
        {
            var request =
                await _requestService.CreateRequest(dto);

            return CreatedAtAction(
                nameof(GetRequestById),
                new { id = request.RequestId },
                request);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRequests()
        {
            var requests =
                await _requestService.GetAllRequests();

            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRequestById(int id)
        {
            var request =
                await _requestService.GetRequestById(id);

            if (request == null)
            {
                return NotFound();
            }

            return Ok(request);
        }

        [HttpGet("beneficiary/{beneficiaryId}")]
        public async Task<IActionResult> GetRequestsByBeneficiary(
            int beneficiaryId)
        {
            var requests =
                await _requestService
                    .GetRequestsByBeneficiary(beneficiaryId);

            return Ok(requests);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRequest(
            int id,
            UpdateRequestDto dto)
        {
            var request =
                await _requestService.UpdateRequest(id, dto);

            if (request == null)
            {
                return NotFound();
            }

            return Ok(request);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var deleted =
                await _requestService.DeleteRequest(id);

            if (!deleted)
            {
                return NotFound();
            }

            return Ok(new
            {
                message = "Request deleted successfully."
            });
        }
    }
}