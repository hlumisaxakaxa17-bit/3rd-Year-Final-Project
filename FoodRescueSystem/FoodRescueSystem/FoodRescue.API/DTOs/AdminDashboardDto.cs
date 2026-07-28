namespace FoodRescue.API.DTOs
{
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }

        public int TotalDonors { get; set; }

        public int TotalBeneficiaries { get; set; }

        public int VerifiedBeneficiaries { get; set; }

        public int PendingBeneficiaries { get; set; }

        public int TotalDrivers { get; set; }

        public int AvailableDrivers { get; set; }

        public int TotalDonations { get; set; }

        public int PendingDonations { get; set; }

        public int ApprovedDonations { get; set; }

        public int RejectedDonations { get; set; }

        public int TotalRequests { get; set; }

        public int PendingRequests { get; set; }

        public int TotalDeliveries { get; set; }

        public int AssignedDeliveries { get; set; }

        public int CompletedDeliveries { get; set; }
    }
}
