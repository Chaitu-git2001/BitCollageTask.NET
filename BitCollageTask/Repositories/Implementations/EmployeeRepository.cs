using BitCollageTask.Model;
using BitCollageTask.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace BitCollageTask.Repositories.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<Employee> GetEmployeesQuery()
        {
            return _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .AsQueryable();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .FirstOrDefaultAsync(x => x.EmployeeId == id);
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
        }

        public async Task UpdateAsync(Employee employee)
        {
            // Entity Framework tracking handles updates on SaveChangesAsync, but we expose the method for repository completeness.
            _context.Entry(employee).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Employee employee)
        {
            // Soft delete
            employee.IsDeleted = true;
            employee.Status = "Terminated";
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
