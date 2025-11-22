using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerLibrary.Repositories.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Generic base controller providing CRUD operations for entity types
    /// </summary>
    /// <typeparam name="T">The entity type</typeparam>
    [Route("api/[controller]")]
    [ApiController]
    public class GenericController<T>(IGenericRepositoryInterface<T> genericRepositoryInterface) : ControllerBase where T : class
    {
        /// <summary>
        /// Retrieves all entities
        /// </summary>
        /// <returns>List of all entities</returns>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll() => Ok(await genericRepositoryInterface.GetAll());

        /// <summary>
        /// Deletes an entity by ID
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>Result of the delete operation</returns>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("Invalid request sent");
            return Ok(await genericRepositoryInterface.DeleteById(id));
        }

        /// <summary>
        /// Retrieves a single entity by ID
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>The requested entity</returns>
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid request sent");
            return Ok(await genericRepositoryInterface.GetById(id));
        }

        /// <summary>
        /// Creates a new entity
        /// </summary>
        /// <param name="model">The entity to create</param>
        /// <returns>Result of the create operation</returns>
        [HttpPost("add")]
        public async Task<IActionResult> Add(T model)
        {
            if (model is null) return BadRequest("Bad Request made");
            return Ok(await genericRepositoryInterface.Insert(model));
        }

        /// <summary>
        /// Updates an existing entity
        /// </summary>
        /// <param name="model">The entity to update</param>
        /// <returns>Result of the update operation</returns>
        [HttpPut("update")]
        public async Task<IActionResult> Update(T model)
        {
            if (model is null) return BadRequest("Bad Request Made");
            return Ok(await genericRepositoryInterface.Update(model));
        }

    }
}
