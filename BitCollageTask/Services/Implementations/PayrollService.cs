using BitCollageTask.DTOs;
using BitCollageTask.Model;
using BitCollageTask.Repositories.Interfaces;
using BitCollageTask.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Implementations
{
    public class PayrollService : IPayrollService
    {
        private readonly IPayrollRepository _payrollRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public PayrollService(
            IPayrollRepository payrollRepository,
            IEmployeeRepository employeeRepository)
        {
            _payrollRepository = payrollRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<(bool Success, string Message, List<PayrollDto> Records)> GeneratePayrollAsync(PayrollGenerateDto dto)
        {
            var targetEmployees = new List<Employee>();

            if (dto.EmployeeId.HasValue)
            {
                var emp = await _employeeRepository.GetByIdAsync(dto.EmployeeId.Value);
                if (emp == null) return (false, $"Employee with ID {dto.EmployeeId.Value} not found.", new List<PayrollDto>());
                if (emp.IsDeleted) return (false, "Cannot generate payroll for a deleted employee.", new List<PayrollDto>());
                targetEmployees.Add(emp);
            }
            else
            {
                // Generate for all active employees
                targetEmployees = await _employeeRepository.GetEmployeesQuery().Where(e => !e.IsDeleted).ToListAsync();
            }

            var generated = new List<PayrollDto>();

            foreach (var emp in targetEmployees)
            {
                // Check if payroll already exists for this employee, month, and year
                var existing = await _payrollRepository.GetByEmployeeAndPeriodAsync(emp.EmployeeId, dto.Month, dto.Year);
                if (existing != null)
                {
                    if (dto.EmployeeId.HasValue)
                    {
                        return (false, $"Payroll already generated for Employee {emp.EmployeeId} for {dto.Month}/{dto.Year}.", new List<PayrollDto>());
                    }
                    continue; // Skip batch generation for already existing
                }

                var basic = emp.Salary;
                var net = basic + dto.Bonus - dto.Deduction;

                var payroll = new Payroll
                {
                    EmployeeId = emp.EmployeeId,
                    Month = dto.Month,
                    Year = dto.Year,
                    BasicSalary = basic,
                    Bonus = dto.Bonus,
                    Deduction = dto.Deduction,
                    NetSalary = net < 0 ? 0 : net
                };

                await _payrollRepository.AddAsync(payroll);
                await _payrollRepository.SaveChangesAsync();

                generated.Add(new PayrollDto
                {
                    PayrollId = payroll.PayrollId,
                    EmployeeId = payroll.EmployeeId,
                    EmployeeName = $"{emp.FirstName} {emp.LastName}",
                    Month = payroll.Month,
                    Year = payroll.Year,
                    BasicSalary = payroll.BasicSalary,
                    Bonus = payroll.Bonus,
                    Deduction = payroll.Deduction,
                    NetSalary = payroll.NetSalary
                });
            }

            return (true, $"Generated {generated.Count} payroll record(s).", generated);
        }

        public async Task<PagedResponse<PayrollDto>> GetByEmployeeAsync(int employeeId, int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _payrollRepository.GetPayrollsQuery()
                .Where(p => p.EmployeeId == employeeId);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(p => p.Year)
                .ThenByDescending(p => p.Month)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PayrollDto
                {
                    PayrollId = p.PayrollId,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = $"{p.Employee.FirstName} {p.Employee.LastName}",
                    Month = p.Month,
                    Year = p.Year,
                    BasicSalary = p.BasicSalary,
                    Bonus = p.Bonus,
                    Deduction = p.Deduction,
                    NetSalary = p.NetSalary
                })
                .ToListAsync();

            return new PagedResponse<PayrollDto>(items, totalCount, pageNumber, pageSize);
        }

        public async Task<(bool Success, string Message, int PayrollId, decimal NetSalary)> UpdatePayrollAsync(int id, PayrollUpdateDto dto)
        {
            var payroll = await _payrollRepository.GetByIdAsync(id);
            if (payroll == null)
            {
                return (false, $"Payroll record with ID {id} not found.", 0, 0);
            }

            payroll.Bonus = dto.Bonus;
            payroll.Deduction = dto.Deduction;
            
            var net = payroll.BasicSalary + payroll.Bonus - payroll.Deduction;
            payroll.NetSalary = net < 0 ? 0 : net;

            await _payrollRepository.SaveChangesAsync();

            return (true, "Payroll updated successfully", payroll.PayrollId, payroll.NetSalary);
        }
    }
}
