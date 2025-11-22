using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Vacation management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VacationController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<Vacation> _repository;
        private readonly EmployeeDbContext _context;

        public VacationController(IGenericRepositoryInterface<Vacation> repository, EmployeeDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        /// <summary>
        /// Get all vacations
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var vacations = await _repository.GetAll();
            return Ok(vacations);
        }

        /// <summary>
        /// Get vacation by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var vacation = await _repository.GetById(id);
            if (vacation == null) return NotFound($"Vacation with ID {id} not found");
            return Ok(vacation);
        }

        /// <summary>
        /// Get vacations by employee
        /// </summary>
        [HttpGet("by-employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            var vacations = await _context.Vacations
                .Include(v => v.VacationType)
                .Include(v => v.Employee)
                .Where(v => v.EmployeeId == employeeId)
                .OrderByDescending(v => v.StartDate)
                .ToListAsync();
            return Ok(vacations);
        }

        /// <summary>
        /// Get vacations by date range
        /// </summary>
        [HttpGet("by-date-range")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var vacations = await _context.Vacations
                .Include(v => v.VacationType)
                .Include(v => v.Employee)
                .Where(v => v.StartDate >= startDate && v.StartDate <= endDate)
                .OrderBy(v => v.StartDate)
                .ToListAsync();
            return Ok(vacations);
        }

        /// <summary>
        /// Create new vacation request
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] Vacation vacation)
        {
            if (vacation == null) return BadRequest("Vacation data is required");
            if (vacation.NumberOfDays <= 0) return BadRequest("Number of days must be greater than 0");
            
            var result = await _repository.Insert(vacation);
            return Ok(result);
        }

        /// <summary>
        /// Update vacation
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] Vacation vacation)
        {
            if (vacation == null) return BadRequest("Vacation data is required");
            if (vacation.Id <= 0) return BadRequest("Invalid vacation ID");
            
            var result = await _repository.Update(vacation);
            return Ok(result);
        }

        /// <summary>
        /// Delete vacation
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