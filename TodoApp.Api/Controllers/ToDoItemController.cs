using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.ToDoItems.Contracts;
using TodoApp.Application.ToDoItems.Dtos;

namespace TodoApp.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ToDoItemController : ControllerBase
    {
        private readonly IToDoItemAppService _service;
        private readonly ILogger<ToDoItemController> _logger;

        public ToDoItemController(ILogger<ToDoItemController> logger, IToDoItemAppService service)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Get()
        {
            try
            {
                var items = await _service.GetAllAsync();
                return Ok(items);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting ToDo items.");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var item = await _service.GetByIdAsync(id);
                if (item == null)
                {
                    return NotFound();
                }
                return Ok(item);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting the ToDo item with id {Id}.", id);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateUpdateToDoItemDto request)
        {
            try
            {
                var item = await _service.CreateAsync(request);
                return Ok(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a ToDo item.");
                return StatusCode(500, "An error occurred while processing your request.");
            }

        }

        [HttpPut("{id}")]
        [Authorize]
        public  async Task<IActionResult> Put(Guid id, [FromBody] CreateUpdateToDoItemDto request)
        {
            try
            {
                var item = await _service.UpdateAsync(request, id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the ToDo item with id {Id}.", id);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok(new { message = "Item deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the ToDo item with id {Id}.", id);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
