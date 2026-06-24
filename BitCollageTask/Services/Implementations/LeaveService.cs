using BitCollageTask.DTOs;
using BitCollageTask.Model;
using BitCollageTask.Repositories.Interfaces;
using BitCollageTask.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Implementations
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public LeaveService(
            ILeaveRequestRepository leaveRequestRepository,
            IEmployeeRepository employeeRepository)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<(bool Success, string Message, int LeaveId, int DaysRequested)> RequestLeaveAsync(LeaveCreateDto dto)
        {
            var employee = await _employeeRepository.GetByIdAsync(dto.EmployeeId);
            if (employee == null) return (false, "Employee not found.", 0, 0);

            var leaveType = await _leaveRequestRepository.GetLeaveTypeByIdAsync(dto.LeaveTypeId);
            if (leaveType == null) return (false, "Invalid Leave Type ID.", 0, 0);

            if (dto.StartDate.Date < DateTime.UtcNow.Date)
            {
                return (false, "Start date cannot be in the past.", 0, 0);
            }

            if (dto.EndDate.Date < dto.StartDate.Date)
            {
                return (false, "End date must be after or equal to Start date.", 0, 0);
            }

            // Calculate duration
            int daysRequested = (dto.EndDate.Date - dto.StartDate.Date).Days + 1;

            // Check if days requested exceed allowed days
            if (daysRequested > leaveType.DaysAllowed)
            {
                return (false, $"Requested days ({daysRequested}) exceed allowed days ({leaveType.DaysAllowed}) for {leaveType.LeaveTypeName}.", 0, 0);
            }

            var request = new LeaveRequest
            {
                EmployeeId = dto.EmployeeId,
                LeaveTypeId = dto.LeaveTypeId,
                StartDate = dto.StartDate.Date,
                EndDate = dto.EndDate.Date,
                Reason = dto.Reason,
                Status = "Pending"
            };

            await _leaveRequestRepository.AddAsync(request);
            await _leaveRequestRepository.SaveChangesAsync();

            return (true, "Leave request submitted successfully", request.LeaveId, daysRequested);
        }

        public async Task<(bool Success, string Message, int LeaveId)> UpdateStatusAsync(int id, string status)
        {
            var request = await _leaveRequestRepository.GetByIdAsync(id);
            if (request == null)
            {
                return (false, $"Leave request with ID {id} not found.", 0);
            }

            if (request.Status != "Pending")
            {
                return (false, $"Leave request has already been processed and is '{request.Status}'.", 0);
            }

            request.Status = status;
            await _leaveRequestRepository.SaveChangesAsync();

            return (true, $"Leave request has been {status.ToLower()}.", request.LeaveId);
        }

        public async Task<PagedResponse<LeaveRequestDto>> GetHistoryAsync(int? employeeId, string? status, int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _leaveRequestRepository.GetLeaveRequestsQuery();

            if (employeeId.HasValue)
            {
                query = query.Where(r => r.EmployeeId == employeeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.Status.ToLower() == status.ToLower());
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(r => r.StartDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new LeaveRequestDto
                {
                    LeaveId = r.LeaveId,
                    EmployeeId = r.EmployeeId,
                    EmployeeName = $"{r.Employee.FirstName} {r.Employee.LastName}",
                    LeaveTypeId = r.LeaveTypeId,
                    LeaveTypeName = r.LeaveType.LeaveTypeName,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Reason = r.Reason,
                    Status = r.Status
                })
                .ToListAsync();

            return new PagedResponse<LeaveRequestDto>(items, totalCount, pageNumber, pageSize);
        }
    }
}
