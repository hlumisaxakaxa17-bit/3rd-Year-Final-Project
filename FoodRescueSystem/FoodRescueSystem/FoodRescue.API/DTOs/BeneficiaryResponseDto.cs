namespace FoodRescue.API.DTOs
{
    public class BeneficiaryResponseDto
    {
        public int BeneficiaryId { get; set; }

        public int? UserId { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public string? IncomeLevel { get; set; }

        public string? Location { get; set; }

        public string? VerificationStatus { get; set; }
    }
}