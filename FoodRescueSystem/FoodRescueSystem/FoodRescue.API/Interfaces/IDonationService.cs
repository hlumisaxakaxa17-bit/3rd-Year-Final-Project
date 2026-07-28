using FoodRescue.API.DTOs;
using FoodRescue.API.Models;

namespace FoodRescue.API.Interfaces
{
    public interface IDonationService
    {
        Task<Donation> CreateDonation(CreateDonationDto dto);

        Task<List<Donation>> GetAllDonations();

        Task<Donation?> GetDonationById(int id);

        Task<List<Donation>> GetDonationsByUser(int userId);

        Task<Donation?> UpdateDonation(int id, UpdateDonationDto dto);

        Task<bool> DeleteDonation(int id);
    }
}
