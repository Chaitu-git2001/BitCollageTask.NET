using BitCollageTask.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<DepartmentDto>> GetAllDepartmentsAsync();
        Task<DepartmentDto?> GetDepartmentByIdAsync(int id);
        Task<(bool Success, string Message, int DepartmentId)> CreateDepartmentAsync(DepartmentDto dto);
        Task<(bool Success, string Message)> UpdateDepartmentAsync(int id, DepartmentDto dto);
        Task<(bool Success, string Message)> DeleteDepartmentAsync(int id);
    }
}
