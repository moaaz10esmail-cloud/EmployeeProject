using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Sanction Type lookup endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SanctionTypeController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<SanctionType> _repository;

        public SanctionTypeController(IGenericRepositoryInterface<SanctionType> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Get all sanction types
        /// </summary>
        [HttpGet("all")]
        [ResponseCache(Duration = 600)] // Cache for 10 minutes
        public async Task<IActionResult> GetAll()
        {
            var types = await _repository.GetAll();
            return Ok(types);
        }

        /// <summary>
        /// Get sanction type by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var type = await _repository.GetById(id);
            if (type == null) return NotFound($"Sanction type with ID {id} not found");
            return Ok(type);
        }

        /// <summary>
        /// Create new sanction type
        /// </summary>
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add([FromBody] SanctionType sanctionType)
        {
            if (sanctionType == null) return BadRequest("Sanction type data is required");
            if (string.IsNullOrWhiteSpace(sanctionType.Name)) return BadRequest("Sanction type name is required");
            
            var result = await _repository.Insert(sanctionType);
            return Ok(result);
        }

        /// <summary>
        /// Update sanction type
        /// </summary>
        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] SanctionType sanctionType)
        {
            if (sanctionType == null) return BadRequest("Sanction type data is required");
            if (sanctionType.Id <= 0) return BadRequest("Invalid sanction type ID");
            
            var result = await _repository.Update(sanctionType);
            return Ok(result);
        }

        /// <summary>
        /// Delete sanction type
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
