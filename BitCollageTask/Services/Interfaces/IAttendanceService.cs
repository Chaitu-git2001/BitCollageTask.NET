using BitCollageTask.DTOs;
using System;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<(bool Success, string Message, int AttendanceId, string Status)> CheckInAsync(int employeeId, AttendanceCheckInDto? dto);
        Task<(bool Success, string Message, int AttendanceId, string Duration, string Status)> CheckOutAsync(int employeeId, AttendanceCheckInDto? dto);
        Task<PagedResponse<AttendanceDto>> GetHistoryAsync(int? employeeId, DateTime? startDate, DateTime? endDate, int pageNumber, int pageSize);
    }
}
