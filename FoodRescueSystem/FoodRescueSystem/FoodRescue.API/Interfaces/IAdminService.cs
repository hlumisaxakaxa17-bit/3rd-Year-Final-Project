using FoodRescue.API.DTOs;
using FoodRescue.API.Models;

namespace FoodRescue.API.Interfaces
{
    public interface IAdminService
    {
        Task<List<Beneficiary>> GetAllBeneficiaries();

        Task<Beneficiary?> GetBeneficiaryById(int id);

        Task<Beneficiary?> UpdateBeneficiaryVerification(
            int id,
            UpdateBeneficiaryVerificationDto dto);

        Task<List<Donation>> GetAllDonations();

        Task<List<Donation>> GetPendingDonations();

        Task<Donation?> GetDonationById(int id);

        Task<Donation?> UpdateDonationStatus(
            int id,
            UpdateDonationApprovalDto dto);

        Task<AdminDashboardDto> GetDashboardSummary();
    }
}
