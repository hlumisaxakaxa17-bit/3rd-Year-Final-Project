namespace FoodRescue.API.DTOs
{
    public class CreateDonationDto
    {
        public int UserId { get; set; }

        public string FoodType { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string Unit { get; set; } = string.Empty;

        public DateOnly ExpiryDate { get; set; }

        public string PickupAddress { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
