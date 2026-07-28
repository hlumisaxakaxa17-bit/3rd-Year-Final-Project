using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using FoodRescue.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Services
{
    public class DeliveryService : IDeliveryService
    {
        private readonly FoodRescueContext _context;

        public DeliveryService(FoodRescueContext context)
        {
            _context = context;
        }

        public async Task<Delivery> CreateDelivery(
            CreateDeliveryDto dto)
        {
            var donationExists = await _context.Donations
                .AnyAsync(d => d.DonationId == dto.DonationId);

            if (!donationExists)
            {
                throw new ArgumentException(
                    "The selected donation does not exist.");
            }

            var userExists = await _context.Users
                .AnyAsync(u => u.UserId == dto.UserId);

            if (!userExists)
            {
                throw new ArgumentException(
                    "The selected user does not exist.");
            }

            var driverExists = await _context.Drivers
                .AnyAsync(d => d.DriverId == dto.DriverId);

            if (!driverExists)
            {
                throw new ArgumentException(
                    "The selected driver does not exist.");
            }

            var delivery = new Delivery
            {
                DonationId = dto.DonationId,
                UserId = dto.UserId,
                DriverId = dto.DriverId,
                PickupTime = dto.PickupTime,
                DeliveryTime = dto.DeliveryTime,
                DeliveryStatus = "Assigned"
            };

            _context.Deliveries.Add(delivery);
            await _context.SaveChangesAsync();

            return delivery;
        }

        public async Task<List<Delivery>> GetAllDeliveries()
        {
            return await _context.Deliveries
                .Include(d => d.Donation)
                .Include(d => d.Driver)
                .Include(d => d.User)
                .ToListAsync();
        }

        public async Task<Delivery?> GetDeliveryById(int id)
        {
            return await _context.Deliveries
                .Include(d => d.Donation)
                .Include(d => d.Driver)
                .Include(d => d.User)
                .FirstOrDefaultAsync(
                    d => d.DeliveryId == id);
        }

        public async Task<List<Delivery>> GetDeliveriesByDriver(
            int driverId)
        {
            return await _context.Deliveries
                .Where(d => d.DriverId == driverId)
                .Include(d => d.Donation)
                .Include(d => d.User)
                .ToListAsync();
        }

        public async Task<List<Delivery>> GetDeliveriesByUser(
            int userId)
        {
            return await _context.Deliveries
                .Where(d => d.UserId == userId)
                .Include(d => d.Donation)
                .Include(d => d.Driver)
                .ToListAsync();
        }

        public async Task<Delivery?> UpdateDeliveryStatus(
            int id,
            UpdateDeliveryStatusDto dto)
        {
            var delivery = await _context.Deliveries
                .FindAsync(id);

            if (delivery == null)
            {
                return null;
            }

            string[] allowedStatuses =
            {
                "Assigned",
                "Accepted",
                "Declined",
                "Picked Up",
                "In Transit",
                "Delivered",
                "Cancelled"
            };

            bool validStatus = allowedStatuses.Any(status =>
                status.Equals(
                    dto.DeliveryStatus,
                    StringComparison.OrdinalIgnoreCase));

            if (!validStatus)
            {
                throw new ArgumentException(
                    "Invalid delivery status.");
            }

            delivery.DeliveryStatus = dto.DeliveryStatus;
            delivery.PickupTime = dto.PickupTime;
            delivery.DeliveryTime = dto.DeliveryTime;

            if (dto.DeliveryStatus.Equals(
                    "Picked Up",
                    StringComparison.OrdinalIgnoreCase)
                && delivery.PickupTime == null)
            {
                delivery.PickupTime = DateTime.Now;
            }

            if (dto.DeliveryStatus.Equals(
                    "Delivered",
                    StringComparison.OrdinalIgnoreCase)
                && delivery.DeliveryTime == null)
            {
                delivery.DeliveryTime = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return delivery;
        }

        public async Task<bool> DeleteDelivery(int id)
        {
            var delivery = await _context.Deliveries
                .FindAsync(id);

            if (delivery == null)
            {
                return false;
            }

            _context.Deliveries.Remove(delivery);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
