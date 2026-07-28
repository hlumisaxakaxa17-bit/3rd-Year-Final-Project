using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using FoodRescue.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Services
{
    public class DonationService : IDonationService
    {
        private readonly FoodRescueContext _context;

        public DonationService(FoodRescueContext context)
        {
            _context = context;
        }

        public async Task<Donation> CreateDonation(CreateDonationDto dto)
        {
            var donation = new Donation
            {
                UserId = dto.UserId,
                FoodType = dto.FoodType,
                Quantity = dto.Quantity,
                Unit = dto.Unit,
                ExpiryDate = dto.ExpiryDate,
                PickupAddress = dto.PickupAddress,
                Description = dto.Description,

                // Default values
                DonationStatus = "Pending",
                CreatedAt = DateTime.Now
            };

            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            return donation;
        }

        public async Task<List<Donation>> GetAllDonations()
        {
            return await _context.Donations
                .Include(d => d.User)
                .ToListAsync();
        }
        public async Task<Donation?> GetDonationById(int id)
        {
            return await _context.Donations
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.DonationId == id);
        }

        public async Task<List<Donation>> GetDonationsByUser(int userId)
        {
            return await _context.Donations
                .Where(d => d.UserId == userId)
                .ToListAsync();
        }

        public async Task<bool> DeleteDonation(int id)
        {
            var donation = await _context.Donations.FindAsync(id);

            if (donation == null)
                return false;

            _context.Donations.Remove(donation);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<Donation?> UpdateDonation(int id, UpdateDonationDto dto)
        {
            var donation = await _context.Donations.FindAsync(id);

            if (donation == null)
                return null;

            donation.FoodType = dto.FoodType;
            donation.Quantity = dto.Quantity;
            donation.Unit = dto.Unit;
            donation.ExpiryDate = dto.ExpiryDate;
            donation.PickupAddress = dto.PickupAddress;
            donation.Description = dto.Description;

            await _context.SaveChangesAsync();

            return donation;
        }
    }
}
