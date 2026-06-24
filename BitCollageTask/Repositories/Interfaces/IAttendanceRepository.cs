using BitCollageTask.Model;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BitCollageTask.Repositories.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<Attendance?> GetByEmployeeAndDateAsync(int employeeId, DateTime date);
        Task AddAsync(Attendance attendance);
        IQueryable<Attendance> GetAttendanceQuery();
        Task SaveChangesAsync();
    }
}
