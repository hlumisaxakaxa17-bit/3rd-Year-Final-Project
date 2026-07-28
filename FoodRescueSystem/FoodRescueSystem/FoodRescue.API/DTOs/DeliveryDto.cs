namespace FoodRescue.API.DTOs
{
    public class CreateDeliveryDto
    {
        public int DonationId { get; set; }

        public int UserId { get; set; }

        public int DriverId { get; set; }

        public DateTime? PickupTime { get; set; }

        public DateTime? DeliveryTime { get; set; }
    }
}
