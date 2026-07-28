using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using FoodRescue.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Services
{
    public class DriverService : IDriverService
    {
        private readonly FoodRescueContext _context;

        public DriverService(FoodRescueContext context)
        {
            _context = context;
        }

        public async Task<Driver> CreateDriver(CreateDriverDto dto)
        {
            var userExists = await _context.Users
                .AnyAsync(user => user.UserId == dto.UserId);

            if (!userExists)
            {
                throw new ArgumentException(
                    "The selected user does not exist.");
            }

            var existingDriver = await _context.Drivers
                .FirstOrDefaultAsync(
                    driver => driver.UserId == dto.UserId);

            if (existingDriver != null)
            {
                throw new ArgumentException(
                    "This user is already registered as a driver.");
            }

            var licenceExists = await _context.Drivers
                .AnyAsync(driver =>
                    driver.LicenceNumber == dto.LicenceNumber);

            if (licenceExists)
            {
                throw new ArgumentException(
                    "A driver with this licence number already exists.");
            }

            var driver = new Driver
            {
                UserId = dto.UserId,
                VehicleType = dto.VehicleType,
                LicenceNumber = dto.LicenceNumber,
                Availability = dto.Availability
            };

            _context.Drivers.Add(driver);
            await _context.SaveChangesAsync();

            return driver;
        }

        public async Task<List<Driver>> GetAllDrivers()
        {
            return await _context.Drivers
                .Include(driver => driver.User)
                .ToListAsync();
        }

        public async Task<Driver?> GetDriverById(int id)
        {
            return await _context.Drivers
                .Include(driver => driver.User)
                .FirstOrDefaultAsync(
                    driver => driver.DriverId == id);
        }

        public async Task<Driver?> GetDriverByUserId(int userId)
        {
            return await _context.Drivers
                .Include(driver => driver.User)
                .FirstOrDefaultAsync(
                    driver => driver.UserId == userId);
        }

        public async Task<Driver?> UpdateDriver(
            int id,
            UpdateDriverDto dto)
        {
            var driver = await _context.Drivers
                .FindAsync(id);

            if (driver == null)
            {
                return null;
            }

            var licenceExists = await _context.Drivers
                .AnyAsync(existingDriver =>
                    existingDriver.LicenceNumber ==
                    dto.LicenceNumber
                    && existingDriver.DriverId != id);

            if (licenceExists)
            {
                throw new ArgumentException(
                    "A driver with this licence number already exists.");
            }

            driver.VehicleType = dto.VehicleType;
            driver.LicenceNumber = dto.LicenceNumber;
            driver.Availability = dto.Availability;

            await _context.SaveChangesAsync();

            return driver;
        }

        public async Task<bool> DeleteDriver(int id)
        {
            var driver = await _context.Drivers
                .Include(currentDriver =>
                    currentDriver.Deliveries)
                .FirstOrDefaultAsync(
                    currentDriver =>
                        currentDriver.DriverId == id);

            if (driver == null)
            {
                return false;
            }

            if (driver.Deliveries.Any())
            {
                throw new InvalidOperationException(
                    "This driver cannot be deleted because deliveries are assigned to them.");
            }

            _context.Drivers.Remove(driver);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
