using FoodRescue.API.DTOs;
using FoodRescue.API.Models;

namespace FoodRescue.API.Interfaces
{
    public interface IDriverService
    {
        Task<Driver> CreateDriver(CreateDriverDto dto);

        Task<List<Driver>> GetAllDrivers();

        Task<Driver?> GetDriverById(int id);

        Task<Driver?> GetDriverByUserId(int userId);

        Task<Driver?> UpdateDriver(int id, UpdateDriverDto dto);

        Task<bool> DeleteDriver(int id);
    }
}
