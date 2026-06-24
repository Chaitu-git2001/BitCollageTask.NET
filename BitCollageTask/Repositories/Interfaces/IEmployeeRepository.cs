using BitCollageTask.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BitCollageTask.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        IQueryable<Employee> GetEmployeesQuery();
        Task<Employee?> GetByIdAsync(int id);
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(Employee employee);
        Task SaveChangesAsync();
    }
}
