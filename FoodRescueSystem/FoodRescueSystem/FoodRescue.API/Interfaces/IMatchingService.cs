using FoodRescue.API.DTOs;

namespace FoodRescue.API.Interfaces
{
    public interface IMatchingService
    {
        Task<List<FoodMatchDto>> GetPossibleMatches();

        Task<List<FoodMatchDto>> GetMatchesForRequest(
            int requestId);

        Task<FoodMatchResultDto> AssignMatch(
            AssignFoodMatchDto dto);

        Task<List<RequestDonationResponseDto>> GetSavedMatches();
    }
}