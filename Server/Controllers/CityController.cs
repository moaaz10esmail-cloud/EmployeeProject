using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// City management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CityController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<City> _repository;
        private readonly EmployeeDbContext _context;

        public CityController(IGenericRepositoryInterface<City> repository, EmployeeDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        /// <summary>
        /// Get all cities
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var cities = await _repository.GetAll();
            return Ok(cities);
        }

        /// <summary>
        /// Get city by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var city = await _repository.GetById(id);
            if (city == null) return NotFound($"City with ID {id} not found");
            return Ok(city);
        }

        /// <summary>
        /// Get cities by country
        /// </summary>
        [HttpGet("by-country/{countryId}")]
        public async Task<IActionResult> GetByCountry(int countryId)
        {
            var cities = await _context.Cities
                .Where(c => c.CountryId == countryId)
                .ToListAsync();
            return Ok(cities);
        }

        /// <summary>
        /// Create new city
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] City city)
        {
            if (city == null) return BadRequest("City data is required");
            if (string.IsNullOrWhiteSpace(city.Name)) return BadRequest("City name is required");
            
            var result = await _repository.Insert(city);
            return Ok(result);
        }

        /// <summary>
        /// Update city
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] City city)
        {
            if (city == null) return BadRequest("City data is required");
            if (city.Id <= 0) return BadRequest("Invalid city ID");
            
            var result = await _repository.Update(city);
            return Ok(result);
        }

        /// <summary>
        /// Delete city
        /// </summary>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var result = await _repository.DeleteById(id);
            return Ok(result);
        }
    }
}
