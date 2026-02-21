using AI_API.Interfaces;
using AI_API.Models.DTOs;
using AI_API.Services;

using Microsoft.AspNetCore.Mvc;

namespace AI_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StationsController : ControllerBase
    {
        private readonly WaqiService _waqiService;
        private readonly ICityCoordinatesService _cityService;
        private readonly AiGroqService _AiGroqService;

        public StationsController(
            WaqiService waqiService,
            ICityCoordinatesService cityService,
            AiGroqService aiGroqService)
        {
            _waqiService = waqiService;
            _cityService = cityService;
            _AiGroqService = aiGroqService;
        }

        [HttpGet("by-city/{city}")]
        public async Task<ActionResult<List<StationDto>>> GetStations(string city)
        {
            try
            {

                var stations = await _waqiService.GetStationsAsync(city);

                return Ok(stations);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("cities")]
        public ActionResult<IEnumerable<string>> GetCities()
        {
            return Ok(_cityService.GetAvailableCities());
        }

        [HttpGet("ai/{city}")]
        public async Task<IActionResult> GetStationsWithAi(string city)
        {
            var stations = await _waqiService.GetStationsAsync(city);

            var description = await _AiGroqService.GenerateStationsDescriptionAsync(stations, city);

            return Ok(new
            {
                AiDescription = description
            });
        }

    }
}
