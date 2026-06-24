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
    [Route("api/attendance")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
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

        [HttpPost("checkin")]
        public async Task<IActionResult> CheckIn([FromBody] AttendanceCheckInDto? dto)
        {
            int employeeId = GetCurrentEmployeeId();
            
            // Allow Admin or HR to check in on behalf of another employee
            if (dto != null && dto.EmployeeId > 0 && dto.EmployeeId != employeeId)
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("HR"))
                {
                    return Forbid("Only Admin or HR can record check-in for other employees.");
                }
                employeeId = dto.EmployeeId;
            }

            var (success, message, attendanceId, status) = await _attendanceService.CheckInAsync(employeeId, dto);
            if (!success)
            {
                if (message.Contains("not found"))
                {
                    return NotFound(message);
                }
                return BadRequest(message);
            }

            return Ok(new { message, attendanceId, status });
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> CheckOut([FromBody] AttendanceCheckInDto? dto)
        {
            int employeeId = GetCurrentEmployeeId();
            
            // Allow Admin or HR to check out on behalf of another employee
            if (dto != null && dto.EmployeeId > 0 && dto.EmployeeId != employeeId)
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("HR"))
                {
                    return Forbid("Only Admin or HR can record check-out for other employees.");
                }
                employeeId = dto.EmployeeId;
            }

            var (success, message, attendanceId, duration, status) = await _attendanceService.CheckOutAsync(employeeId, dto);
            if (!success)
            {
                return BadRequest(message);
            }

            return Ok(new { message, attendanceId, duration, status });
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory(
            [FromQuery] int? employeeId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            int currentEmpId = GetCurrentEmployeeId();
            
            // Employees can only view their own history unless they are Admin, HR, or Manager
            if (employeeId.HasValue && employeeId.Value != currentEmpId)
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("HR") && !User.IsInRole("Manager"))
                {
                    return Forbid("You can only view your own attendance history.");
                }
            }
            else if (!employeeId.HasValue)
            {
                // If not specified, default to self for regular employees
                if (!User.IsInRole("Admin") && !User.IsInRole("HR") && !User.IsInRole("Manager"))
                {
                    employeeId = currentEmpId;
                }
            }

            var response = await _attendanceService.GetHistoryAsync(employeeId, startDate, endDate, pageNumber, pageSize);
            return Ok(response);
        }
    }
}
