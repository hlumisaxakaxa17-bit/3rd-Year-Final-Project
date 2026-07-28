using System.ComponentModel.DataAnnotations;

namespace FoodRescue.API.DTOs
{
    public class CreateBeneficiaryDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string IncomeLevel { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;
    }
}
