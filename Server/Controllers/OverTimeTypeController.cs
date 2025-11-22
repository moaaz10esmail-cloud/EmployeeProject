using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Overtime Type lookup endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OverTimeTypeController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<OverTimeType> _repository;

        public OverTimeTypeController(IGenericRepositoryInterface<OverTimeType> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Get all overtime types
        /// </summary>
        [HttpGet("all")]
        [ResponseCache(Duration = 600)] // Cache for 10 minutes
        public async Task<IActionResult> GetAll()
        {
            var types = await _repository.GetAll();
            return Ok(types);
        }

        /// <summary>
        /// Get overtime type by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var type = await _repository.GetById(id);
            if (type == null) return NotFound($"Overtime type with ID {id} not found");
            return Ok(type);
        }

        /// <summary>
        /// Create new overtime type
        /// </summary>
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add([FromBody] OverTimeType overtimeType)
        {
            if (overtimeType == null) return BadRequest("Overtime type data is required");
            if (string.IsNullOrWhiteSpace(overtimeType.Name)) return BadRequest("Overtime type name is required");
            
            var result = await _repository.Insert(overtimeType);
            return Ok(result);
        }

        /// <summary>
        /// Update overtime type
        /// </summary>
        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] OverTimeType overtimeType)
        {
            if (overtimeType == null) return BadRequest("Overtime type data is required");
            if (overtimeType.Id <= 0) return BadRequest("Invalid overtime type ID");
            
            var result = await _repository.Update(overtimeType);
            return Ok(result);
        }

        /// <summary>
        /// Delete overtime type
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
