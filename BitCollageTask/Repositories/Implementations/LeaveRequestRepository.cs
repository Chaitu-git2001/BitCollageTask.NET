using BitCollageTask.Model;
using BitCollageTask.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace BitCollageTask.Repositories.Implementations
{
    public class LeaveRequestRepository : ILeaveRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public LeaveRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveRequest?> GetByIdAsync(int id)
        {
            return await _context.LeaveRequests
                .Include(r => r.LeaveType)
                .Include(r => r.Employee)
                .FirstOrDefaultAsync(r => r.LeaveId == id);
        }

        public async Task AddAsync(LeaveRequest request)
        {
            await _context.LeaveRequests.AddAsync(request);
        }

        public async Task<LeaveType?> GetLeaveTypeByIdAsync(int id)
        {
            return await _context.LeaveTypes.FindAsync(id);
        }

        public IQueryable<LeaveRequest> GetLeaveRequestsQuery()
        {
            return _context.LeaveRequests
                .Include(r => r.Employee)
                .Include(r => r.LeaveType)
                .AsQueryable();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
