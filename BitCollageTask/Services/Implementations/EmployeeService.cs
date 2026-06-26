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
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly ApplicationDbContext _context;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            IDepartmentRepository departmentRepository,
            ApplicationDbContext context)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
            _context = context;
        }

        public async Task<PagedResponse<EmployeeDto>> GetAllEmployeesAsync(
            string? name,
            int? departmentId,
            int? designationId,
            string? email,
            string? status,
            int pageNumber,
            int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _employeeRepository.GetEmployeesQuery();

            if (!string.IsNullOrWhiteSpace(name))
            {
                var lowerName = name.ToLower();
                query = query.Where(e => e.FirstName.ToLower().Contains(lowerName) || e.LastName.ToLower().Contains(lowerName));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }

            if (designationId.HasValue)
            {
                query = query.Where(e => e.DesignationId == designationId.Value);
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                query = query.Where(e => e.Email.ToLower().Contains(email.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(e => e.Status.ToLower() == status.ToLower());
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(e => e.EmployeeId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    Address = e.Address,
                    Salary = e.Salary,
                    JoiningDate = e.JoiningDate,
                    Status = e.Status,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.DepartmentName,
                    DesignationId = e.DesignationId,
                    DesignationName = e.Designation.DesignationName,
                    EmployeeType = e.EmployeeType,
                    IsDeleted = e.IsDeleted
                })
                .ToListAsync();

            return new PagedResponse<EmployeeDto>(items, totalCount, pageNumber, pageSize);
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var e = await _employeeRepository.GetByIdAsync(id);
            if (e == null) return null;

            return new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                Address = e.Address,
                Salary = e.Salary,
                JoiningDate = e.JoiningDate,
                Status = e.Status,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.DepartmentName,
                DesignationId = e.DesignationId,
                DesignationName = e.Designation.DesignationName,
                EmployeeType = e.EmployeeType,
                IsDeleted = e.IsDeleted
            };
        }

        public async Task<(bool Success, string Message, int EmployeeId)> CreateEmployeeAsync(EmployeeCreateDto dto)
        {
            var dept = await _departmentRepository.GetByIdAsync(dto.DepartmentId);
            if (dept == null) return (false, "Invalid Department ID.", 0);

            var desig = await _context.Designations.FindAsync(dto.DesignationId);
            if (desig == null) return (false, "Invalid Designation ID.", 0);

            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Salary = dto.Salary,
                JoiningDate = dto.JoiningDate,
                Status = dto.Status,
                EmployeeType = dto.EmployeeType,
                DepartmentId = dto.DepartmentId,
                DesignationId = dto.DesignationId
            };

            await _employeeRepository.AddAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            return (true, "Employee created successfully", employee.EmployeeId);
        }

        public async Task<(bool Success, string Message)> UpdateEmployeeAsync(int id, EmployeeUpdateDto dto)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null) return (false, $"Employee with ID {id} not found.");

            var dept = await _departmentRepository.GetByIdAsync(dto.DepartmentId);
            if (dept == null) return (false, "Invalid Department ID.");

            var desig = await _context.Designations.FindAsync(dto.DesignationId);
            if (desig == null) return (false, "Invalid Designation ID.");

            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.Email = dto.Email;
            employee.Phone = dto.Phone;
            employee.Address = dto.Address;
            employee.Salary = dto.Salary;
            employee.JoiningDate = dto.JoiningDate;
            employee.Status = dto.Status;
            employee.EmployeeType = dto.EmployeeType;
            employee.DepartmentId = dto.DepartmentId;
            employee.DesignationId = dto.DesignationId;

            await _employeeRepository.UpdateAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            return (true, "Employee updated successfully");
        }

        public async Task<(bool Success, string Message)> DeleteEmployeeAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null) return (false, $"Employee with ID {id} not found.");

            await _employeeRepository.DeleteAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            return (true, "Employee soft-deleted successfully");
        }
    }
}
