using BitCollageTask.DTOs;
using BitCollageTask.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BitCollageTask.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/employees")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? name,
            [FromQuery] int? departmentId,
            [FromQuery] int? designationId,
            [FromQuery] string? email,
            [FromQuery] string? status,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var response = await _employeeService.GetAllEmployeesAsync(
                name, departmentId, designationId, email, status, pageNumber, pageSize);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _employeeService.GetEmployeeByIdAsync(id);
            if (dto == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok(dto);
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeCreateDto dto)
        {
            var (success, message, employeeId) = await _employeeService.CreateEmployeeAsync(dto);
            if (!success)
            {
                return BadRequest(message);
            }

            return CreatedAtAction(nameof(GetById), new { id = employeeId }, new { message, employeeId });
        }

        [Authorize(Roles = "Admin,HR,Manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeUpdateDto dto)
        {
            var (success, message) = await _employeeService.UpdateEmployeeAsync(id, dto);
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
            var (success, message) = await _employeeService.DeleteEmployeeAsync(id);
            if (!success)
            {
                if (message.Contains("not found"))
                {
                    return NotFound(message);
                }
                return BadRequest(message);
            }

            return Ok(new { message = "Employee soft-deleted successfully" });
        }
    }
}
