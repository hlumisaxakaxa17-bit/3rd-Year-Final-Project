using Microsoft.AspNetCore.Http;
using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriverController : ControllerBase
    {
        private readonly IDriverService _driverService;

        public DriverController(IDriverService driverService)
        {
            _driverService = driverService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDriver(
            CreateDriverDto dto)
        {
            try
            {
                var driver =
                    await _driverService.CreateDriver(dto);

                return CreatedAtAction(
                    nameof(GetDriverById),
                    new { id = driver.DriverId },
                    driver);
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
        public async Task<IActionResult> GetAllDrivers()
        {
            var drivers =
                await _driverService.GetAllDrivers();

            return Ok(drivers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDriverById(int id)
        {
            var driver =
                await _driverService.GetDriverById(id);

            if (driver == null)
            {
                return NotFound(new
                {
                    message = "Driver not found."
                });
            }

            return Ok(driver);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetDriverByUserId(
            int userId)
        {
            var driver =
                await _driverService
                    .GetDriverByUserId(userId);

            if (driver == null)
            {
                return NotFound(new
                {
                    message = "Driver not found."
                });
            }

            return Ok(driver);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDriver(
            int id,
            UpdateDriverDto dto)
        {
            try
            {
                var driver =
                    await _driverService
                        .UpdateDriver(id, dto);

                if (driver == null)
                {
                    return NotFound(new
                    {
                        message = "Driver not found."
                    });
                }

                return Ok(driver);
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
        public async Task<IActionResult> DeleteDriver(int id)
        {
            try
            {
                var deleted =
                    await _driverService.DeleteDriver(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Driver not found."
                    });
                }

                return Ok(new
                {
                    message = "Driver deleted successfully."
                });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }
    }
}    

