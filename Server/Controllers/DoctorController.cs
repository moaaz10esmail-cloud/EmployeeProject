using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Doctor/Medical appointments endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DoctorController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<Doctor> _repository;
        private readonly EmployeeDbContext _context;

        public DoctorController(IGenericRepositoryInterface<Doctor> repository, EmployeeDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        /// <summary>
        /// Get all doctor appointments
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _repository.GetAll();
            return Ok(appointments);
        }

        /// <summary>
        /// Get doctor appointment by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var appointment = await _repository.GetById(id);
            if (appointment == null) return NotFound($"Appointment with ID {id} not found");
            return Ok(appointment);
        }

        /// <summary>
        /// Get appointments by employee
        /// </summary>
        [HttpGet("by-employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            var appointments = await _context.Doctors
                .Where(d => d.EmployeeId == employeeId)
                .OrderByDescending(d => d.Date)
                .ToListAsync();
            return Ok(appointments);
        }

        /// <summary>
        /// Get upcoming appointments
        /// </summary>
        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcoming()
        {
            var today = DateTime.Today;
            var appointments = await _context.Doctors
                .Where(d => d.Date >= today)
                .OrderBy(d => d.Date)
                .ToListAsync();
            return Ok(appointments);
        }

        /// <summary>
        /// Get appointments by date range
        /// </summary>
        [HttpGet("by-date-range")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var appointments = await _context.Doctors
                .Where(d => d.Date >= startDate && d.Date <= endDate)
                .OrderBy(d => d.Date)
                .ToListAsync();
            return Ok(appointments);
        }

        /// <summary>
        /// Create new doctor appointment
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] Doctor appointment)
        {
            if (appointment == null) return BadRequest("Appointment data is required");
            if (string.IsNullOrWhiteSpace(appointment.MedicalDiagnoe)) return BadRequest("Medical diagnosis is required");
            
            var result = await _repository.Insert(appointment);
            return Ok(result);
        }

        /// <summary>
        /// Update doctor appointment
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] Doctor appointment)
        {
            if (appointment == null) return BadRequest("Appointment data is required");
            if (appointment.Id <= 0) return BadRequest("Invalid appointment ID");
            
            var result = await _repository.Update(appointment);
            return Ok(result);
        }

        /// <summary>
        /// Delete doctor appointment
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
