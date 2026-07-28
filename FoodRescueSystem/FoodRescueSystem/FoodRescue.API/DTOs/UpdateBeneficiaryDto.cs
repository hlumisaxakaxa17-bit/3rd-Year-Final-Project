using System.ComponentModel.DataAnnotations;

namespace FoodRescue.API.DTOs
{
    public class UpdateBeneficiaryDto
    {
        [Required]
        [StringLength(50)]
        public string IncomeLevel { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;
    }
}
