using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Sanction management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SanctionController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<Sanction> _repository;
        private readonly EmployeeDbContext _context;

        public SanctionController(IGenericRepositoryInterface<Sanction> repository, EmployeeDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        /// <summary>
        /// Get all sanctions
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var sanctions = await _repository.GetAll();
            return Ok(sanctions);
        }

        /// <summary>
        /// Get sanction by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var sanction = await _repository.GetById(id);
            if (sanction == null) return NotFound($"Sanction with ID {id} not found");
            return Ok(sanction);
        }

        /// <summary>
        /// Get sanctions by employee
        /// </summary>
        [HttpGet("by-employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            var sanctions = await _context.Sanctions
                .Include(s => s.SanctionType)
                .Include(s => s.Employee)
                .Where(s => s.EmployeeId == employeeId)
                .OrderByDescending(s => s.Date)
                .ToListAsync();
            return Ok(sanctions);
        }

        /// <summary>
        /// Get sanctions by date range
        /// </summary>
        [HttpGet("by-date-range")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var sanctions = await _context.Sanctions
                .Include(s => s.SanctionType)
                .Include(s => s.Employee)
                .Where(s => s.Date >= startDate && s.Date <= endDate)
                .OrderBy(s => s.Date)
                .ToListAsync();
            return Ok(sanctions);
        }

        /// <summary>
        /// Get sanction count by employee
        /// </summary>
        [HttpGet("count/{employeeId}")]
        public async Task<IActionResult> GetCountByEmployee(int employeeId)
        {
            var count = await _context.Sanctions
                .Where(s => s.EmployeeId == employeeId)
                .CountAsync();
            return Ok(new { employeeId, count });
        }

        /// <summary>
        /// Create new sanction
        /// </summary>
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add([FromBody] Sanction sanction)
        {
            if (sanction == null) return BadRequest("Sanction data is required");
            if (string.IsNullOrWhiteSpace(sanction.Punishment)) return BadRequest("Punishment description is required");
            
            var result = await _repository.Insert(sanction);
            return Ok(result);
        }

        /// <summary>
        /// Update sanction
        /// </summary>
        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] Sanction sanction)
        {
            if (sanction == null) return BadRequest("Sanction data is required");
            if (sanction.Id <= 0) return BadRequest("Invalid sanction ID");
            
            var result = await _repository.Update(sanction);
            return Ok(result);
        }

        /// <summary>
        /// Delete sanction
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
