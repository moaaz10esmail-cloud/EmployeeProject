using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// General Department management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GeneralDepartmentController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<GeneralDepartment> _repository;

        public GeneralDepartmentController(IGenericRepositoryInterface<GeneralDepartment> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Get all general departments
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _repository.GetAll();
            return Ok(departments);
        }

        /// <summary>
        /// Get general department by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var department = await _repository.GetById(id);
            if (department == null) return NotFound($"General Department with ID {id} not found");
            return Ok(department);
        }

        /// <summary>
        /// Create new general department
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] GeneralDepartment department)
        {
            if (department == null) return BadRequest("Department data is required");
            if (string.IsNullOrWhiteSpace(department.Name)) return BadRequest("Department name is required");
            
            var result = await _repository.Insert(department);
            return Ok(result);
        }

        /// <summary>
        /// Update general department
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] GeneralDepartment department)
        {
            if (department == null) return BadRequest("Department data is required");
            if (department.Id <= 0) return BadRequest("Invalid department ID");
            
            var result = await _repository.Update(department);
            return Ok(result);
        }

        /// <summary>
        /// Delete general department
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
