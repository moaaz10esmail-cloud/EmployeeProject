using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Town management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TownController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<Town> _repository;
        private readonly EmployeeDbContext _context;

        public TownController(IGenericRepositoryInterface<Town> repository, EmployeeDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        /// <summary>
        /// Get all towns
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var towns = await _repository.GetAll();
            return Ok(towns);
        }

        /// <summary>
        /// Get town by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var town = await _repository.GetById(id);
            if (town == null) return NotFound($"Town with ID {id} not found");
            return Ok(town);
        }

        /// <summary>
        /// Get towns by city
        /// </summary>
        [HttpGet("by-city/{cityId}")]
        public async Task<IActionResult> GetByCity(int cityId)
        {
            var towns = await _context.Towns
                .Where(t => t.CityId == cityId)
                .ToListAsync();
            return Ok(towns);
        }

        /// <summary>
        /// Create new town
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] Town town)
        {
            if (town == null) return BadRequest("Town data is required");
            if (string.IsNullOrWhiteSpace(town.Name)) return BadRequest("Town name is required");
            
            var result = await _repository.Insert(town);
            return Ok(result);
        }

        /// <summary>
        /// Update town
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] Town town)
        {
            if (town == null) return BadRequest("Town data is required");
            if (town.Id <= 0) return BadRequest("Invalid town ID");
            
            var result = await _repository.Update(town);
            return Ok(result);
        }

        /// <summary>
        /// Delete town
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
