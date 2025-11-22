using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Department management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<Department> _repository;
        private readonly EmployeeDbContext _context;

        public DepartmentController(IGenericRepositoryInterface<Department> repository, EmployeeDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        /// <summary>
        /// Get all departments
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _repository.GetAll();
            return Ok(departments);
        }

        /// <summary>
        /// Get department by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var department = await _repository.GetById(id);
            if (department == null) return NotFound($"Department with ID {id} not found");
            return Ok(department);
        }

        /// <summary>
        /// Get departments by general department
        /// </summary>
        [HttpGet("by-general/{generalDepartmentId}")]
        public async Task<IActionResult> GetByGeneralDepartment(int generalDepartmentId)
        {
            var departments = await _context.Departments
                .Where(d => d.GeneralDepartmentId == generalDepartmentId)
                .ToListAsync();
            return Ok(departments);
        }

        /// <summary>
        /// Create new department
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] Department department)
        {
            if (department == null) return BadRequest("Department data is required");
            if (string.IsNullOrWhiteSpace(department.Name)) return BadRequest("Department name is required");
            
            var result = await _repository.Insert(department);
            return Ok(result);
        }

        /// <summary>
        /// Update department
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] Department department)
        {
            if (department == null) return BadRequest("Department data is required");
            if (department.Id <= 0) return BadRequest("Invalid department ID");
            
            var result = await _repository.Update(department);
            return Ok(result);
        }

        /// <summary>
        /// Delete department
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
