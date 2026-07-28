using System.ComponentModel.DataAnnotations;

namespace FoodRescue.API.DTOs
{
    public class AssignFoodMatchDto
    {
        [Required]
        public int RequestId { get; set; }

        [Required]
        public int DonationId { get; set; }
    }
}
