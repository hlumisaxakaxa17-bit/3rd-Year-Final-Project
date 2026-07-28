namespace FoodRescue.API.DTOs
{
    public class FoodMatchResultDto
    {
        public int RequestId { get; set; }

        public int DonationId { get; set; }

        public int QuantityAllocated { get; set; }

        public int RemainingDonationQuantity { get; set; }

        public string RequestStatus { get; set; } = string.Empty;

        public string DonationStatus { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}
