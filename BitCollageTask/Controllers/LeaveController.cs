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
    [Route("api/leave")]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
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

        [HttpPost("request")]
        public async Task<IActionResult> RequestLeave([FromBody] LeaveCreateDto dto)
        {
            int currentEmpId = GetCurrentEmployeeId();

            // Employee can only request for themselves unless they are Admin or HR
            if (dto.EmployeeId != currentEmpId)
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("HR"))
                {
                    return Forbid("You can only submit leave requests for yourself.");
                }
            }

            var (success, message, leaveId, daysRequested) = await _leaveService.RequestLeaveAsync(dto);
            if (!success)
            {
                if (message.Contains("not found"))
                {
                    return NotFound(message);
                }
                return BadRequest(message);
            }

            return Ok(new { message, leaveId, daysRequested });
        }

        [Authorize(Roles = "Admin,HR,Manager")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] LeaveStatusUpdateDto dto)
        {
            var (success, message, leaveId) = await _leaveService.UpdateStatusAsync(id, dto.Status);
            if (!success)
            {
                if (message.Contains("not found"))
                {
                    return NotFound(message);
                }
                return BadRequest(message);
            }

            return Ok(new { message, leaveId });
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory(
            [FromQuery] int? employeeId,
            [FromQuery] string? status,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            int currentEmpId = GetCurrentEmployeeId();

            // Non-admin/HR/Manager can only view their own leave history
            if (employeeId.HasValue && employeeId.Value != currentEmpId)
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("HR") && !User.IsInRole("Manager"))
                {
                    return Forbid("You can only view your own leave history.");
                }
            }
            else if (!employeeId.HasValue)
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("HR") && !User.IsInRole("Manager"))
                {
                    employeeId = currentEmpId;
                }
            }

            var response = await _leaveService.GetHistoryAsync(employeeId, status, pageNumber, pageSize);
            return Ok(response);
        }
    }
}
