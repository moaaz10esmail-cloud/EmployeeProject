using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Vacation Type lookup endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VacationTypeController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<VacationType> _repository;

        public VacationTypeController(IGenericRepositoryInterface<VacationType> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Get all vacation types
        /// </summary>
        [HttpGet("all")]
        [ResponseCache(Duration = 600)] // Cache for 10 minutes
        public async Task<IActionResult> GetAll()
        {
            var types = await _repository.GetAll();
            return Ok(types);
        }

        /// <summary>
        /// Get vacation type by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var type = await _repository.GetById(id);
            if (type == null) return NotFound($"Vacation type with ID {id} not found");
            return Ok(type);
        }

        /// <summary>
        /// Create new vacation type
        /// </summary>
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add([FromBody] VacationType vacationType)
        {
            if (vacationType == null) return BadRequest("Vacation type data is required");
            if (string.IsNullOrWhiteSpace(vacationType.Name)) return BadRequest("Vacation type name is required");
            
            var result = await _repository.Insert(vacationType);
            return Ok(result);
        }

        /// <summary>
        /// Update vacation type
        /// </summary>
        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] VacationType vacationType)
        {
            if (vacationType == null) return BadRequest("Vacation type data is required");
            if (vacationType.Id <= 0) return BadRequest("Invalid vacation type ID");
            
            var result = await _repository.Update(vacationType);
            return Ok(result);
        }

        /// <summary>
        /// Delete vacation type
        /// </summary>
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var result = await _repository.DeleteById(id);
            return Ok(result);
        }
    }
}
