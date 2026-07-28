using System.ComponentModel.DataAnnotations;

namespace FoodRescue.API.DTOs
{
    public class UpdateBeneficiaryVerificationDto
    {
        [Required]
        public string VerificationStatus { get; set; } = string.Empty;
    }
}
