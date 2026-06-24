using BitCollageTask.DTOs;
using BitCollageTask.Model;
using BitCollageTask.Repositories.Interfaces;
using BitCollageTask.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Implementations
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
        {
            var depts = await _departmentRepository.GetAllAsync();
            return depts.Select(d => new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName
            }).ToList();
        }

        public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
        {
            var d = await _departmentRepository.GetByIdAsync(id);
            if (d == null) return null;

            return new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName
            };
        }

        public async Task<(bool Success, string Message, int DepartmentId)> CreateDepartmentAsync(DepartmentDto dto)
        {
            var d = new Department
            {
                DepartmentName = dto.DepartmentName
            };

            await _departmentRepository.AddAsync(d);
            await _departmentRepository.SaveChangesAsync();

            return (true, "Department created successfully", d.DepartmentId);
        }

        public async Task<(bool Success, string Message)> UpdateDepartmentAsync(int id, DepartmentDto dto)
        {
            var d = await _departmentRepository.GetByIdAsync(id);
            if (d == null) return (false, $"Department with ID {id} not found.");

            d.DepartmentName = dto.DepartmentName;
            await _departmentRepository.UpdateAsync(d);
            await _departmentRepository.SaveChangesAsync();

            return (true, "Department updated successfully");
        }

        public async Task<(bool Success, string Message)> DeleteDepartmentAsync(int id)
        {
            var d = await _departmentRepository.GetByIdAsync(id);
            if (d == null) return (false, $"Department with ID {id} not found.");

            var hasEmployees = await _departmentRepository.HasEmployeesAsync(id);
            if (hasEmployees)
            {
                return (false, "Cannot delete department because it contains active employees.");
            }

            await _departmentRepository.DeleteAsync(d);
            await _departmentRepository.SaveChangesAsync();

            return (true, "Department deleted successfully");
        }
    }
}
