namespace FoodRescue.API.DTOs
{
    public class RequestDonationResponseDto
    {
        public int RequestId { get; set; }

        public int DonationId { get; set; }

        public int QuantityAllocated { get; set; }

        public string? RequestStatus { get; set; }

        public string? FoodType { get; set; }

        public string? DonationStatus { get; set; }

        public int? BeneficiaryId { get; set; }

        public string? BeneficiaryName { get; set; }

        public string? DonorName { get; set; }
    }
}
