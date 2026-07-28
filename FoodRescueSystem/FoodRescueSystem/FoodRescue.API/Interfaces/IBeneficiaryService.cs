using FoodRescue.API.DTOs;

namespace FoodRescue.API.Interfaces
{
    public interface IBeneficiaryService
    {
        Task<BeneficiaryResponseDto> CreateBeneficiary(
            CreateBeneficiaryDto dto);

        Task<List<BeneficiaryResponseDto>> GetAllBeneficiaries();

        Task<BeneficiaryResponseDto?> GetBeneficiaryById(int id);

        Task<BeneficiaryResponseDto?> GetBeneficiaryByUserId(
            int userId);

        Task<BeneficiaryResponseDto?> UpdateBeneficiary(
            int id,
            UpdateBeneficiaryDto dto);

        Task<bool> DeleteBeneficiary(int id);
    }
}
