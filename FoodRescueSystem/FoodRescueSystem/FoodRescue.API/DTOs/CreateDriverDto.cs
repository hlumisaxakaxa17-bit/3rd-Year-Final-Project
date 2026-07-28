using System.ComponentModel.DataAnnotations;

namespace FoodRescue.API.DTOs
{
    public class CreateDriverDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string VehicleType { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LicenceNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Availability { get; set; } = string.Empty;
    }
}