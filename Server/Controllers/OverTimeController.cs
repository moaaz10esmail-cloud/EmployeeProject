using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Overtime management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OverTimeController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<OverTime> _repository;
        private readonly EmployeeDbContext _context;

        public OverTimeController(IGenericRepositoryInterface<OverTime> repository, EmployeeDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        /// <summary>
        /// Get all overtime records
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var overtimes = await _repository.GetAll();
            return Ok(overtimes);
        }

        /// <summary>
        /// Get overtime by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var overtime = await _repository.GetById(id);
            if (overtime == null) return NotFound($"Overtime record with ID {id} not found");
            return Ok(overtime);
        }

        /// <summary>
        /// Get overtime records by employee
        /// </summary>
        [HttpGet("by-employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            var overtimes = await _context.OverTimes
                .Include(o => o.OverTimeType)
                .Include(o => o.Employee)
                .Where(o => o.EmployeeId == employeeId)
                .OrderByDescending(o => o.StartDate)
                .ToListAsync();
            return Ok(overtimes);
        }

        /// <summary>
        /// Get overtime records by date range
        /// </summary>
        [HttpGet("by-date-range")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var overtimes = await _context.OverTimes
                .Include(o => o.OverTimeType)
                .Include(o => o.Employee)
                .Where(o => o.StartDate >= startDate && o.EndDate <= endDate)
                .OrderBy(o => o.StartDate)
                .ToListAsync();
            return Ok(overtimes);
        }

        /// <summary>
        /// Get total overtime days by employee
        /// </summary>
        [HttpGet("total-days/{employeeId}")]
        public async Task<IActionResult> GetTotalDays(int employeeId)
        {
            var totalDays = await _context.OverTimes
                .Where(o => o.EmployeeId == employeeId)
                .SumAsync(o => o.NumberOfDays);
            return Ok(new { employeeId, totalDays });
        }

        /// <summary>
        /// Create new overtime record
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] OverTime overtime)
        {
            if (overtime == null) return BadRequest("Overtime data is required");
            if (overtime.StartDate >= overtime.EndDate) return BadRequest("End date must be after start date");
            
            var result = await _repository.Insert(overtime);
            return Ok(result);
        }

        /// <summary>
        /// Update overtime record
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] OverTime overtime)
        {
            if (overtime == null) return BadRequest("Overtime data is required");
            if (overtime.Id <= 0) return BadRequest("Invalid overtime ID");
            
            var result = await _repository.Update(overtime);
            return Ok(result);
        }

        /// <summary>
        /// Delete overtime record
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
