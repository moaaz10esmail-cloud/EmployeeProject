using BaseLibrary.DTOs;
using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;
using ServerLibrary.Services.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Employee management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<Employee> _repository;
        private readonly IEmployeeService _employeeService;
        private readonly EmployeeDbContext _context;

        public EmployeeController(
            IGenericRepositoryInterface<Employee> repository,
            IEmployeeService employeeService,
            EmployeeDbContext context)
        {
            _repository = repository;
            _employeeService = employeeService;
            _context = context;
        }

        /// <summary>
        /// Get all employees with pagination and search
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            var result = await _employeeService.GetAllAsync(pageNumber, pageSize, search);
            return Ok(result);
        }

        /// <summary>
        /// Get employee by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null) return NotFound($"Employee with ID {id} not found");
            return Ok(employee);
        }

        /// <summary>
        /// Get employees by branch
        /// </summary>
        [HttpGet("by-branch/{branchId}")]
        public async Task<IActionResult> GetByBranch(int branchId)
        {
            var employees = await _employeeService.GetByBranchAsync(branchId);
            return Ok(employees);
        }

        /// <summary>
        /// Get employee count
        /// </summary>
        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            var count = await _context.Employees.CountAsync();
            return Ok(new { count });
        }

        /// <summary>
        /// Create new employee
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] EmployeeDto employeeDto)
        {
            if (employeeDto == null) return BadRequest("Employee data is required");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var result = await _employeeService.CreateAsync(employeeDto);
            return Ok(result);
        }

        /// <summary>
        /// Update employee
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] EmployeeDto employeeDto)
        {
            if (employeeDto == null) return BadRequest("Employee data is required");
            if (employeeDto.Id <= 0) return BadRequest("Invalid employee ID");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            try
            {
                var result = await _employeeService.UpdateAsync(employeeDto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Delete employee
        /// </summary>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var result = await _employeeService.DeleteAsync(id);
            if (!result) return NotFound($"Employee with ID {id} not found");
            return Ok(new { success = true, message = "Employee deleted successfully" });
        }
    }
}
