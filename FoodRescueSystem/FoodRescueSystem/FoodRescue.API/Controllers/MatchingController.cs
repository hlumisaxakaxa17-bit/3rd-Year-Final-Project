using Microsoft.AspNetCore.Http;
using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchingController : ControllerBase
    {
        private readonly IMatchingService _matchingService;

        public MatchingController(
            IMatchingService matchingService)
        {
            _matchingService = matchingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPossibleMatches()
        {
            var matches =
                await _matchingService.GetPossibleMatches();

            return Ok(matches);
        }

        [HttpGet("request/{requestId}")]
        public async Task<IActionResult> GetMatchesForRequest(
            int requestId)
        {
            try
            {
                var matches =
                    await _matchingService
                        .GetMatchesForRequest(requestId);

                return Ok(matches);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(new
                {
                    message = exception.Message
                });
            }
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignMatch(
            AssignFoodMatchDto dto)
        {
            try
            {
                var result =
                    await _matchingService.AssignMatch(dto);

                return Ok(result);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(new
                {
                    message = exception.Message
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
        [HttpGet("saved")]
        public async Task<IActionResult> GetSavedMatches()
        {
            var matches =
                await _matchingService.GetSavedMatches();

            return Ok(matches);
        }
    }
}
