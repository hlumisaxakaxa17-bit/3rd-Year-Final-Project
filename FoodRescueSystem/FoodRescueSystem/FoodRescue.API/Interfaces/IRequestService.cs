using FoodRescue.API.DTOs;
using FoodRescue.API.Models;

namespace FoodRescue.API.Interfaces
{
    public interface IRequestService
    {
        Task<Request> CreateRequest(CreateRequestDto dto);

        Task<List<Request>> GetAllRequests();

        Task<Request?> GetRequestById(int id);

        Task<List<Request>> GetRequestsByBeneficiary(int beneficiaryId);

        Task<Request?> UpdateRequest(int id, UpdateRequestDto dto);

        Task<bool> DeleteRequest(int id);
    }
}
