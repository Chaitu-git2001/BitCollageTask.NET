using BitCollageTask.DTOs;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<PagedResponse<EmployeeDto>> GetAllEmployeesAsync(
            string? name,
            int? departmentId,
            int? designationId,
            string? email,
            string? status,
            int pageNumber,
            int pageSize);

        Task<EmployeeDto?> GetEmployeeByIdAsync(int id);
        Task<(bool Success, string Message, int EmployeeId)> CreateEmployeeAsync(EmployeeCreateDto dto);
        Task<(bool Success, string Message)> UpdateEmployeeAsync(int id, EmployeeUpdateDto dto);
        Task<(bool Success, string Message)> DeleteEmployeeAsync(int id);
    }
}
