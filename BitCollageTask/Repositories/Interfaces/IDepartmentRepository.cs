using BitCollageTask.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BitCollageTask.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetAllAsync();
        Task<Department?> GetByIdAsync(int id);
        Task AddAsync(Department department);
        Task UpdateAsync(Department department);
        Task DeleteAsync(Department department);
        Task<bool> HasEmployeesAsync(int departmentId);
        Task SaveChangesAsync();
    }
}
