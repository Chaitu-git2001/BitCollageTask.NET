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
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public AttendanceService(
            IAttendanceRepository attendanceRepository,
            IEmployeeRepository employeeRepository)
        {
            _attendanceRepository = attendanceRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<(bool Success, string Message, int AttendanceId, string Status)> CheckInAsync(int employeeId, AttendanceCheckInDto? dto)
        {
            var date = dto?.AttendanceDate?.Date ?? DateTime.UtcNow.Date;
            var time = dto?.CheckInTime ?? DateTime.UtcNow.TimeOfDay;

            // Check if already checked in today
            var existing = await _attendanceRepository.GetByEmployeeAndDateAsync(employeeId, date);
            if (existing != null)
            {
                return (false, "Employee has already checked in for today.", 0, string.Empty);
            }

            var employee = await _employeeRepository.GetByIdAsync(employeeId);
            if (employee == null)
            {
                return (false, "Employee not found.", 0, string.Empty);
            }

            // Calculate check in status (standard check-in time is 09:00:00)
            var standardCheckIn = new TimeSpan(9, 0, 0);
            string status = time <= standardCheckIn ? "Present" : "Late";

            var attendance = new Attendance
            {
                EmployeeId = employeeId,
                AttendanceDate = date,
                CheckInTime = time,
                CheckOutTime = TimeSpan.Zero,
                Status = status
            };

            await _attendanceRepository.AddAsync(attendance);
            await _attendanceRepository.SaveChangesAsync();

            return (true, "Checked in successfully", attendance.AttendanceId, status);
        }

        public async Task<(bool Success, string Message, int AttendanceId, string Duration, string Status)> CheckOutAsync(int employeeId, AttendanceCheckInDto? dto)
        {
            var date = dto?.AttendanceDate?.Date ?? DateTime.UtcNow.Date;
            var time = dto?.CheckInTime ?? DateTime.UtcNow.TimeOfDay;

            // Check check-in record
            var attendance = await _attendanceRepository.GetByEmployeeAndDateAsync(employeeId, date);
            if (attendance == null)
            {
                return (false, "No check-in record found for today. Check-in first.", 0, string.Empty, string.Empty);
            }

            if (attendance.CheckOutTime != TimeSpan.Zero)
            {
                return (false, "Employee has already checked out for today.", 0, string.Empty, string.Empty);
            }

            attendance.CheckOutTime = time;

            // Update status based on hours worked
            var duration = time - attendance.CheckInTime;
            if (duration.TotalHours < 4)
            {
                attendance.Status = "Half-Day";
            }
            else if (attendance.Status != "Late")
            {
                attendance.Status = "Present";
            }

            await _attendanceRepository.SaveChangesAsync();

            return (true, "Checked out successfully", attendance.AttendanceId, duration.ToString(@"hh\:mm\:ss"), attendance.Status);
        }

        public async Task<PagedResponse<AttendanceDto>> GetHistoryAsync(int? employeeId, DateTime? startDate, DateTime? endDate, int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _attendanceRepository.GetAttendanceQuery();

            if (employeeId.HasValue)
            {
                query = query.Where(a => a.EmployeeId == employeeId.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(a => a.AttendanceDate >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(a => a.AttendanceDate <= endDate.Value.Date);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.AttendanceDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AttendanceDto
                {
                    AttendanceId = a.AttendanceId,
                    EmployeeId = a.EmployeeId,
                    EmployeeName = $"{a.Employee.FirstName} {a.Employee.LastName}",
                    AttendanceDate = a.AttendanceDate,
                    CheckInTime = a.CheckInTime,
                    CheckOutTime = a.CheckOutTime,
                    Status = a.Status
                })
                .ToListAsync();

            return new PagedResponse<AttendanceDto>(items, totalCount, pageNumber, pageSize);
        }
    }
}
