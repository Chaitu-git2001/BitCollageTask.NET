using BitCollageTask.Model;
using System.Linq;
using System.Threading.Tasks;

namespace BitCollageTask.Repositories.Interfaces
{
    public interface ILeaveRequestRepository
    {
        Task<LeaveRequest?> GetByIdAsync(int id);
        Task AddAsync(LeaveRequest request);
        Task<LeaveType?> GetLeaveTypeByIdAsync(int id);
        IQueryable<LeaveRequest> GetLeaveRequestsQuery();
        Task SaveChangesAsync();
    }
}
