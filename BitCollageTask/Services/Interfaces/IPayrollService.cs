using BitCollageTask.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Interfaces
{
    public interface IPayrollService
    {
        Task<(bool Success, string Message, List<PayrollDto> Records)> GeneratePayrollAsync(PayrollGenerateDto dto);
        Task<PagedResponse<PayrollDto>> GetByEmployeeAsync(int employeeId, int pageNumber, int pageSize);
        Task<(bool Success, string Message, int PayrollId, decimal NetSalary)> UpdatePayrollAsync(int id, PayrollUpdateDto dto);
    }
}
