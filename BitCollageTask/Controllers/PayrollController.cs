using BitCollageTask.DTOs;
using BitCollageTask.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BitCollageTask.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/payroll")]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _payrollService;

        public PayrollController(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        private int GetCurrentEmployeeId()
        {
            var claim = User.FindFirst("EmployeeId")?.Value;
            if (int.TryParse(claim, out int employeeId))
            {
                return employeeId;
            }
            throw new UnauthorizedAccessException("EmployeeId claim not found in token.");
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPost("generate")]
        public async Task<IActionResult> GeneratePayroll([FromBody] PayrollGenerateDto dto)
        {
            var (success, message, records) = await _payrollService.GeneratePayrollAsync(dto);
            if (!success)
            {
                if (message.Contains("not found"))
                {
                    return NotFound(message);
                }
                return BadRequest(message);
            }

            return Ok(new { message, records });
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(
            int employeeId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            int currentEmpId = GetCurrentEmployeeId();

            // Check authorization
            if (employeeId != currentEmpId)
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("HR") && !User.IsInRole("Manager"))
                {
                    return Forbid("You can only view your own payroll history.");
                }
            }

            var response = await _payrollService.GetByEmployeeAsync(employeeId, pageNumber, pageSize);
            return Ok(response);
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePayroll(int id, [FromBody] PayrollUpdateDto dto)
        {
            var (success, message, payrollId, netSalary) = await _payrollService.UpdatePayrollAsync(id, dto);
            if (!success)
            {
                if (message.Contains("not found"))
                {
                    return NotFound(message);
                }
                return BadRequest(message);
            }

            return Ok(new { message, payrollId, netSalary });
        }
    }
}
