using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Country management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CountryController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<Country> _repository;

        public CountryController(IGenericRepositoryInterface<Country> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Get all countries
        /// </summary>
        [HttpGet("all")]
        [ResponseCache(Duration = 300)] // Cache for 5 minutes
        public async Task<IActionResult> GetAll()
        {
            var countries = await _repository.GetAll();
            return Ok(countries);
        }

        /// <summary>
        /// Get country by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var country = await _repository.GetById(id);
            if (country == null) return NotFound($"Country with ID {id} not found");
            return Ok(country);
        }

        /// <summary>
        /// Create new country
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] Country country)
        {
            if (country == null) return BadRequest("Country data is required");
            if (string.IsNullOrWhiteSpace(country.Name)) return BadRequest("Country name is required");
            
            var result = await _repository.Insert(country);
            return Ok(result);
        }

        /// <summary>
        /// Update country
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] Country country)
        {
            if (country == null) return BadRequest("Country data is required");
            if (country.Id <= 0) return BadRequest("Invalid country ID");
            
            var result = await _repository.Update(country);
            return Ok(result);
        }

        /// <summary>
        /// Delete country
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
