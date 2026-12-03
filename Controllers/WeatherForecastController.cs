using ApiTrazabilidadEnvios.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiTrazabilidadEnvios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        private static readonly object ForecastsLock = new();
        private static readonly List<WeatherForecast> _listWeatherForecast =
            Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToList();

        private readonly ILoggingService _loggingService;

        public WeatherForecastController(ILoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        /// <summary>
        /// Return all weather forecast
        /// </summary>
        /// <returns>All weather forecasts</returns>
        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            _loggingService.LogInformation("Get all weather forecast");
            lock (ForecastsLock)
            {
                return _listWeatherForecast.ToArray();
            }
        }

        /// <summary>
        /// Return the weather by position
        /// </summary>
        /// <param name="id">Position</param>
        /// <returns>The element by position</returns>
        [HttpGet("{id}")]
        public ActionResult<WeatherForecast> GetByPosition(int id)
        {
            WeatherForecast? forecast;
            lock (ForecastsLock)
            {
                forecast = id >= 0 && id < _listWeatherForecast.Count
                    ? _listWeatherForecast[id]
                    : null;
            }

            if (forecast is null)
            {
                _loggingService.LogWarning("Weather forecast not found at position {Id}", id);
                return BadRequest();
            }

            _loggingService.LogInformation("Get weather by position {Id}", id);
            return Ok(forecast);
        }

        /// <summary>
        /// Add a weather forecast
        /// </summary>
        /// <param name="forecast">Weather forecast to add</param>
        /// <returns>The created weather forecast</returns>
        [HttpPost]
        public ActionResult<WeatherForecast> Post(WeatherForecast forecast)
        {
            int id;
            lock (ForecastsLock)
            {
                _listWeatherForecast.Add(forecast);
                id = _listWeatherForecast.Count - 1;
            }

            _loggingService.LogInformation("Created weather forecast at position {Id}", id);
            return CreatedAtAction(nameof(GetByPosition), new { id }, forecast);
        }

        /// <summary>
        /// Update a weather forecast by position
        /// </summary>
        /// <param name="id">Position</param>
        /// <param name="forecast">Updated weather forecast</param>
        /// <returns>No content when updated</returns>
        [HttpPut("{id}")]
        public IActionResult Put(int id, WeatherForecast forecast)
        {
            bool updated;
            lock (ForecastsLock)
            {
                updated = id >= 0 && id < _listWeatherForecast.Count;
                if (updated)
                {
                    _listWeatherForecast[id] = forecast;
                }
            }

            if (!updated)
            {
                _loggingService.LogWarning("Cannot update missing weather forecast at position {Id}", id);
                return NotFound();
            }

            _loggingService.LogInformation("Updated weather forecast at position {Id}", id);
            return NoContent();
        }

        /// <summary>
        /// Delete a weather forecast by position
        /// </summary>
        /// <param name="id">Position</param>
        /// <returns>No content when deleted</returns>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted;
            lock (ForecastsLock)
            {
                deleted = id >= 0 && id < _listWeatherForecast.Count;
                if (deleted)
                {
                    _listWeatherForecast.RemoveAt(id);
                }
            }

            if (!deleted)
            {
                _loggingService.LogWarning("Cannot delete missing weather forecast at position {Id}", id);
                return NotFound();
            }

            _loggingService.LogInformation("Deleted weather forecast at position {Id}", id);
            return NoContent();
        }
    }
}
