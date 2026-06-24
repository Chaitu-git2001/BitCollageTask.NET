using BitCollageTask.Model;
using BitCollageTask.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace BitCollageTask.Repositories.Implementations
{
    public class PayrollRepository : IPayrollRepository
    {
        private readonly ApplicationDbContext _context;

        public PayrollRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Payroll?> GetByEmployeeAndPeriodAsync(int employeeId, int month, int year)
        {
            return await _context.Payrolls
                .FirstOrDefaultAsync(p => p.EmployeeId == employeeId && p.Month == month && p.Year == year);
        }

        public async Task<Payroll?> GetByIdAsync(int id)
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .FirstOrDefaultAsync(p => p.PayrollId == id);
        }

        public async Task AddAsync(Payroll payroll)
        {
            await _context.Payrolls.AddAsync(payroll);
        }

        public IQueryable<Payroll> GetPayrollsQuery()
        {
            return _context.Payrolls
                .Include(p => p.Employee)
                .AsQueryable();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
