using BaseLibrary.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Branch management endpoints
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BranchController : ControllerBase
    {
        private readonly IGenericRepositoryInterface<Branch> _repository;
        private readonly EmployeeDbContext _context;

        public BranchController(IGenericRepositoryInterface<Branch> repository, EmployeeDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        /// <summary>
        /// Get all branches
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var branches = await _repository.GetAll();
            return Ok(branches);
        }

        /// <summary>
        /// Get branch by ID
        /// </summary>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var branch = await _repository.GetById(id);
            if (branch == null) return NotFound($"Branch with ID {id} not found");
            return Ok(branch);
        }

        /// <summary>
        /// Get branches by department
        /// </summary>
        [HttpGet("by-department/{departmentId}")]
        public async Task<IActionResult> GetByDepartment(int departmentId)
        {
            var branches = await _context.Branches
                .Where(b => b.DepatrmenId == departmentId)
                .ToListAsync();
            return Ok(branches);
        }

        /// <summary>
        /// Create new branch
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] Branch branch)
        {
            if (branch == null) return BadRequest("Branch data is required");
            if (string.IsNullOrWhiteSpace(branch.Name)) return BadRequest("Branch name is required");
            
            var result = await _repository.Insert(branch);
            return Ok(result);
        }

        /// <summary>
        /// Update branch
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] Branch branch)
        {
            if (branch == null) return BadRequest("Branch data is required");
            if (branch.Id <= 0) return BadRequest("Invalid branch ID");
            
            var result = await _repository.Update(branch);
            return Ok(result);
        }

        /// <summary>
        /// Delete branch
        /// </summary>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID");
            var result = await _repository.DeleteById(id);
            return Ok(result);
        }

        /// <summary>
        /// Get branch count
        /// </summary>
        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            var count = (await _repository.GetAll()).Count;
            return Ok(new { count });
        }
    }
}
