namespace FoodRescue.API.DTOs
{
    public class UpdateDeliveryStatusDto
    {
        public string DeliveryStatus { get; set; } = string.Empty;

        public DateTime? PickupTime { get; set; }

        public DateTime? DeliveryTime { get; set; }
    }
}