using BitCollageTask.DTOs;
using BitCollageTask.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BitCollageTask.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/departments")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var depts = await _departmentService.GetAllDepartmentsAsync();
            return Ok(depts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _departmentService.GetDepartmentByIdAsync(id);
            if (dto == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            return Ok(dto);
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentDto dto)
        {
            var (success, message, departmentId) = await _departmentService.CreateDepartmentAsync(dto);
            if (!success)
            {
                return BadRequest(message);
            }

            return CreatedAtAction(nameof(GetById), new { id = departmentId }, new { message, departmentId });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DepartmentDto dto)
        {
            var (success, message) = await _departmentService.UpdateDepartmentAsync(id, dto);
            if (!success)
            {
                if (message.Contains("not found"))
                {
                    return NotFound(message);
                }
                return BadRequest(message);
            }

            return Ok(new { message });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await _departmentService.DeleteDepartmentAsync(id);
            if (!success)
            {
                if (message.Contains("not found"))
                {
                    return NotFound(message);
                }
                return BadRequest(message);
            }

            return Ok(new { message });
        }
    }
}
