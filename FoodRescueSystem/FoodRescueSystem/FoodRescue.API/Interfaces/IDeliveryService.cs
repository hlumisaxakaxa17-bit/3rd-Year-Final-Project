using FoodRescue.API.DTOs;
using FoodRescue.API.Models;

namespace FoodRescue.API.Interfaces
{
    public interface IDeliveryService
    {
        Task<Delivery> CreateDelivery(CreateDeliveryDto dto);

        Task<List<Delivery>> GetAllDeliveries();

        Task<Delivery?> GetDeliveryById(int id);

        Task<List<Delivery>> GetDeliveriesByDriver(int driverId);

        Task<List<Delivery>> GetDeliveriesByUser(int userId);

        Task<Delivery?> UpdateDeliveryStatus(
            int id,
            UpdateDeliveryStatusDto dto);

        Task<bool> DeleteDelivery(int id);
    }
}
