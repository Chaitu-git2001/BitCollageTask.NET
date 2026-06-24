using BitCollageTask.DTOs;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Interfaces
{
    public interface ILeaveService
    {
        Task<(bool Success, string Message, int LeaveId, int DaysRequested)> RequestLeaveAsync(LeaveCreateDto dto);
        Task<(bool Success, string Message, int LeaveId)> UpdateStatusAsync(int id, string status);
        Task<PagedResponse<LeaveRequestDto>> GetHistoryAsync(int? employeeId, string? status, int pageNumber, int pageSize);
    }
}
