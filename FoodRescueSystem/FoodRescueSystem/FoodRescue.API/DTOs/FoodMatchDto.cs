namespace FoodRescue.API.DTOs
{
    public class FoodMatchDto
    {
        public int RequestId { get; set; }

        public int? BeneficiaryId { get; set; }

        public string? BeneficiaryName { get; set; }

        public int QuantityRequested { get; set; }

        public string? RequestStatus { get; set; }

        public int DonationId { get; set; }

        public string? FoodType { get; set; }

        public int QuantityAvailable { get; set; }

        public string? Unit { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public string? PickupAddress { get; set; }

        public int? DonorUserId { get; set; }

        public string? DonorName { get; set; }

        public string? DonationStatus { get; set; }

        public bool CanFulfilRequest { get; set; }
    }
}  

