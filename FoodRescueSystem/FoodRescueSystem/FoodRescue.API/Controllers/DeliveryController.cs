using Microsoft.AspNetCore.Http;
using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeliveryController : ControllerBase
    {
        private readonly IDeliveryService _deliveryService;

        public DeliveryController(
            IDeliveryService deliveryService)
        {
            _deliveryService = deliveryService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDelivery(
            CreateDeliveryDto dto)
        {
            try
            {
                var delivery =
                    await _deliveryService.CreateDelivery(dto);

                return CreatedAtAction(
                    nameof(GetDeliveryById),
                    new { id = delivery.DeliveryId },
                    delivery);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDeliveries()
        {
            var deliveries =
                await _deliveryService.GetAllDeliveries();

            return Ok(deliveries);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDeliveryById(int id)
        {
            var delivery =
                await _deliveryService.GetDeliveryById(id);

            if (delivery == null)
            {
                return NotFound(new
                {
                    message = "Delivery not found."
                });
            }

            return Ok(delivery);
        }

        [HttpGet("driver/{driverId}")]
        public async Task<IActionResult> GetDeliveriesByDriver(
            int driverId)
        {
            var deliveries =
                await _deliveryService
                    .GetDeliveriesByDriver(driverId);

            return Ok(deliveries);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetDeliveriesByUser(
            int userId)
        {
            var deliveries =
                await _deliveryService
                    .GetDeliveriesByUser(userId);

            return Ok(deliveries);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateDeliveryStatus(
            int id,
            UpdateDeliveryStatusDto dto)
        {
            try
            {
                var delivery =
                    await _deliveryService
                        .UpdateDeliveryStatus(id, dto);

                if (delivery == null)
                {
                    return NotFound(new
                    {
                        message = "Delivery not found."
                    });
                }

                return Ok(delivery);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDelivery(int id)
        {
            var deleted =
                await _deliveryService.DeleteDelivery(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Delivery not found."
                });
            }

            return Ok(new
            {
                message = "Delivery deleted successfully."
            });
        }
    }
}
