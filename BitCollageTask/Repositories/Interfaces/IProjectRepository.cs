using BitCollageTask.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BitCollageTask.Repositories.Interfaces
{
    public interface IProjectRepository
    {
        Task<List<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id);
        Task AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(Project project);
        Task<EmployeeProject?> GetAssignmentAsync(int projectId, int employeeId);
        Task AddAssignmentAsync(EmployeeProject assignment);
        IQueryable<EmployeeProject> GetAssignmentsQuery();
        Task SaveChangesAsync();
    }
}
