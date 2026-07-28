using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using FoodRescue.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Services
{
    public class MatchingService : IMatchingService
    {
        private readonly FoodRescueContext _context;

        public MatchingService(FoodRescueContext context)
        {
            _context = context;
        }

        public async Task<List<FoodMatchDto>> GetPossibleMatches()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var requests = await _context.Requests
                .AsNoTracking()
                .Where(request =>
                    request.RequestStatus == "Pending"
                    && request.Quantity != null
                    && request.Quantity > 0)
                .Select(request => new
                {
                    request.RequestId,
                    request.BeneficiaryId,
                    request.Quantity,
                    request.RequestStatus,

                    BeneficiaryFirstName =
                        request.Beneficiary != null
                        && request.Beneficiary.User != null
                            ? request.Beneficiary.User.FirstName
                            : null,

                    BeneficiaryLastName =
                        request.Beneficiary != null
                        && request.Beneficiary.User != null
                            ? request.Beneficiary.User.LastName
                            : null
                })
                .ToListAsync();

            var donations = await _context.Donations
                .AsNoTracking()
                .Where(donation =>
                    donation.DonationStatus == "Approved"
                    && donation.Quantity != null
                    && donation.Quantity > 0
                    && (donation.ExpiryDate == null
                        || donation.ExpiryDate >= today))
                .Select(donation => new
                {
                    donation.DonationId,
                    donation.FoodType,
                    donation.Quantity,
                    donation.Unit,
                    donation.ExpiryDate,
                    donation.PickupAddress,
                    donation.UserId,
                    donation.DonationStatus,

                    DonorFirstName =
                        donation.User != null
                            ? donation.User.FirstName
                            : null,

                    DonorLastName =
                        donation.User != null
                            ? donation.User.LastName
                            : null
                })
                .ToListAsync();

            var matches = new List<FoodMatchDto>();

            foreach (var request in requests)
            {
                foreach (var donation in donations)
                {
                    var quantityRequested =
                        request.Quantity ?? 0;

                    var quantityAvailable =
                        donation.Quantity ?? 0;

                    if (quantityAvailable < quantityRequested)
                    {
                        continue;
                    }

                    matches.Add(new FoodMatchDto
                    {
                        RequestId = request.RequestId,
                        BeneficiaryId = request.BeneficiaryId,
                        BeneficiaryName = BuildFullName(
                            request.BeneficiaryFirstName,
                            request.BeneficiaryLastName),

                        QuantityRequested = quantityRequested,
                        RequestStatus = request.RequestStatus,

                        DonationId = donation.DonationId,
                        FoodType = donation.FoodType,
                        QuantityAvailable = quantityAvailable,
                        Unit = donation.Unit,
                        ExpiryDate = donation.ExpiryDate,
                        PickupAddress = donation.PickupAddress,

                        DonorUserId = donation.UserId,
                        DonorName = BuildFullName(
                            donation.DonorFirstName,
                            donation.DonorLastName),

                        DonationStatus = donation.DonationStatus,
                        CanFulfilRequest = true
                    });
                }
            }

            return matches
                .OrderBy(match => match.ExpiryDate)
                .ThenBy(match =>
                    match.QuantityAvailable -
                    match.QuantityRequested)
                .ToList();
        }

        public async Task<List<FoodMatchDto>> GetMatchesForRequest(
            int requestId)
        {
            var requestExists = await _context.Requests
                .AnyAsync(request =>
                    request.RequestId == requestId);

            if (!requestExists)
            {
                throw new KeyNotFoundException(
                    "Request not found.");
            }

            var matches = await GetPossibleMatches();

            return matches
                .Where(match =>
                    match.RequestId == requestId)
                .ToList();
        }

        public async Task<FoodMatchResultDto> AssignMatch(
         AssignFoodMatchDto dto)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var request = await _context.Requests
                    .FirstOrDefaultAsync(request =>
                        request.RequestId == dto.RequestId);

                if (request == null)
                {
                    throw new KeyNotFoundException(
                        "Request not found.");
                }

                if (!string.Equals(
                        request.RequestStatus,
                        "Pending",
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Only pending requests can be matched.");
                }

                if (request.Quantity == null ||
                    request.Quantity <= 0)
                {
                    throw new InvalidOperationException(
                        "The request has an invalid quantity.");
                }

                var donation = await _context.Donations
                    .FirstOrDefaultAsync(donation =>
                        donation.DonationId == dto.DonationId);

                if (donation == null)
                {
                    throw new KeyNotFoundException(
                        "Donation not found.");
                }

                if (!string.Equals(
                        donation.DonationStatus,
                        "Approved",
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Only approved donations can be matched.");
                }

                if (donation.ExpiryDate != null &&
                    donation.ExpiryDate <
                    DateOnly.FromDateTime(DateTime.Today))
                {
                    throw new InvalidOperationException(
                        "The selected donation has expired.");
                }

                if (donation.Quantity == null ||
                    donation.Quantity < request.Quantity)
                {
                    throw new InvalidOperationException(
                        "The donation quantity is not enough to fulfil this request.");
                }

                var existingMatch =
                    await _context.RequestDonations
                        .AnyAsync(match =>
                            match.RequestId == dto.RequestId &&
                            match.DonationId == dto.DonationId);

                if (existingMatch)
                {
                    throw new InvalidOperationException(
                        "This request and donation are already matched.");
                }

                var requestAlreadyMatched =
                    await _context.RequestDonations
                        .AnyAsync(match =>
                            match.RequestId == dto.RequestId);

                if (requestAlreadyMatched)
                {
                    throw new InvalidOperationException(
                        "This request is already linked to another donation.");
                }

                var allocatedQuantity =
                    request.Quantity.Value;

                var requestDonation =
                    new RequestDonation
                    {
                        RequestId = request.RequestId,
                        DonationId = donation.DonationId,
                        QuantityAllocated = allocatedQuantity
                    };

                _context.RequestDonations.Add(
                    requestDonation);

                donation.Quantity -= allocatedQuantity;
                request.RequestStatus = "Matched";

                donation.DonationStatus =
                    donation.Quantity == 0
                        ? "Allocated"
                        : "Partially Allocated";

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new FoodMatchResultDto
                {
                    RequestId = request.RequestId,
                    DonationId = donation.DonationId,
                    QuantityAllocated = allocatedQuantity,
                    RemainingDonationQuantity =
                        donation.Quantity ?? 0,
                    RequestStatus =
                        request.RequestStatus ?? "Matched",
                    DonationStatus =
                        donation.DonationStatus ??
                        "Allocated",
                    Message =
                        "The request and donation were matched successfully."
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private static string BuildFullName(
            string? firstName,
            string? lastName)
        {
            var fullName =
                $"{firstName} {lastName}".Trim();

            return string.IsNullOrWhiteSpace(fullName)
                ? "Unknown"
                : fullName;
        }
        public async Task<List<RequestDonationResponseDto>>
    GetSavedMatches()
        {
            return await _context.RequestDonations
                .AsNoTracking()
                .Select(match =>
                    new RequestDonationResponseDto
                    {
                        RequestId = match.RequestId,
                        DonationId = match.DonationId,
                        QuantityAllocated =
                            match.QuantityAllocated ?? 0,

                        RequestStatus =
                            match.Request.RequestStatus,

                        FoodType =
                            match.Donation.FoodType,

                        DonationStatus =
                            match.Donation.DonationStatus,

                        BeneficiaryId =
                            match.Request.BeneficiaryId,

                        BeneficiaryName =
                            match.Request.Beneficiary != null &&
                            match.Request.Beneficiary.User != null
                                ? (
                                    (match.Request.Beneficiary.User
                                        .FirstName ?? "")
                                    + " "
                                    + (match.Request.Beneficiary.User
                                        .LastName ?? "")
                                  ).Trim()
                                : null,

                        DonorName =
                            match.Donation.User != null
                                ? (
                                    (match.Donation.User
                                        .FirstName ?? "")
                                    + " "
                                    + (match.Donation.User
                                        .LastName ?? "")
                                  ).Trim()
                                : null
                    })
                .ToListAsync();
        }
    }
}