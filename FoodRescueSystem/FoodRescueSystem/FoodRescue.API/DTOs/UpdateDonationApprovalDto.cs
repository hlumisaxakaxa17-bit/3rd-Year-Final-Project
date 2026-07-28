using System.ComponentModel.DataAnnotations;

namespace FoodRescue.API.DTOs
{
    public class UpdateDonationApprovalDto
    {
        [Required]
        public string DonationStatus { get; set; } = string.Empty;
    }
}
