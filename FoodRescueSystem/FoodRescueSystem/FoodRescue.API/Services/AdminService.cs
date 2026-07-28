using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using FoodRescue.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Services
{
    public class AdminService : IAdminService
    {
        private readonly FoodRescueContext _context;

        public AdminService(FoodRescueContext context)
        {
            _context = context;
        }

        public async Task<List<Beneficiary>> GetAllBeneficiaries()
        {
            return await _context.Beneficiaries
                .Include(beneficiary => beneficiary.User)
                .ToListAsync();
        }

        public async Task<Beneficiary?> GetBeneficiaryById(int id)
        {
            return await _context.Beneficiaries
                .Include(beneficiary => beneficiary.User)
                .FirstOrDefaultAsync(
                    beneficiary =>
                        beneficiary.BeneficiaryId == id);
        }

        public async Task<Beneficiary?> UpdateBeneficiaryVerification(
            int id,
            UpdateBeneficiaryVerificationDto dto)
        {
            var beneficiary = await _context.Beneficiaries
                .FindAsync(id);

            if (beneficiary == null)
            {
                return null;
            }

            string[] allowedStatuses =
            {
                "Pending",
                "Verified",
                "Rejected"
            };

            var matchedStatus = allowedStatuses
                .FirstOrDefault(status =>
                    status.Equals(
                        dto.VerificationStatus,
                        StringComparison.OrdinalIgnoreCase));

            if (matchedStatus == null)
            {
                throw new ArgumentException(
                    "Invalid verification status. Use Pending, Verified, or Rejected.");
            }

            beneficiary.VerificationStatus = matchedStatus;

            await _context.SaveChangesAsync();

            return beneficiary;
        }

        public async Task<List<Donation>> GetAllDonations()
        {
            return await _context.Donations
                .Include(donation => donation.User)
                .OrderByDescending(donation => donation.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Donation>> GetPendingDonations()
        {
            return await _context.Donations
                .Include(donation => donation.User)
                .Where(donation =>
                    donation.DonationStatus == "Pending")
                .OrderByDescending(donation => donation.CreatedAt)
                .ToListAsync();
        }

        public async Task<Donation?> GetDonationById(int id)
        {
            return await _context.Donations
                .Include(donation => donation.User)
                .FirstOrDefaultAsync(
                    donation => donation.DonationId == id);
        }

        public async Task<Donation?> UpdateDonationStatus(
            int id,
            UpdateDonationApprovalDto dto)
        {
            var donation = await _context.Donations
                .FindAsync(id);

            if (donation == null)
            {
                return null;
            }

            string[] allowedStatuses =
            {
                "Pending",
                "Approved",
                "Rejected"
            };

            var matchedStatus = allowedStatuses
                .FirstOrDefault(status =>
                    status.Equals(
                        dto.DonationStatus,
                        StringComparison.OrdinalIgnoreCase));

            if (matchedStatus == null)
            {
                throw new ArgumentException(
                    "Invalid donation status. Use Pending, Approved, or Rejected.");
            }

            donation.DonationStatus = matchedStatus;

            await _context.SaveChangesAsync();

            return donation;
        }
        public async Task<AdminDashboardDto> GetDashboardSummary()
        {
            var dashboard = new AdminDashboardDto
            {
                TotalUsers = await _context.Users.CountAsync(),

                TotalDonors = await _context.Users.CountAsync(
                    user => user.Role == "Donor"),

                TotalBeneficiaries =
                    await _context.Beneficiaries.CountAsync(),

                VerifiedBeneficiaries =
                    await _context.Beneficiaries.CountAsync(
                        beneficiary =>
                            beneficiary.VerificationStatus == "Verified"),

                PendingBeneficiaries =
                    await _context.Beneficiaries.CountAsync(
                        beneficiary =>
                            beneficiary.VerificationStatus == "Pending"),

                TotalDrivers = await _context.Drivers.CountAsync(),

                AvailableDrivers =
                    await _context.Drivers.CountAsync(
                        driver =>
                            driver.Availability == "Available"),

                TotalDonations =
                    await _context.Donations.CountAsync(),

                PendingDonations =
                    await _context.Donations.CountAsync(
                        donation =>
                            donation.DonationStatus == "Pending"),

                ApprovedDonations =
                    await _context.Donations.CountAsync(
                        donation =>
                            donation.DonationStatus == "Approved"),

                RejectedDonations =
                    await _context.Donations.CountAsync(
                        donation =>
                            donation.DonationStatus == "Rejected"),

                TotalRequests =
                    await _context.Requests.CountAsync(),

                PendingRequests =
                    await _context.Requests.CountAsync(
                        request =>
                            request.RequestStatus == "Pending"),

                TotalDeliveries =
                    await _context.Deliveries.CountAsync(),

                AssignedDeliveries =
                    await _context.Deliveries.CountAsync(
                        delivery =>
                            delivery.DeliveryStatus == "Assigned"),

                CompletedDeliveries =
                    await _context.Deliveries.CountAsync(
                        delivery =>
                            delivery.DeliveryStatus == "Delivered")
            };

            return dashboard;
        }
    }
}
