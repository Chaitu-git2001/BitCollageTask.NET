using BitCollageTask.Model;


namespace BitCollageTask.Repositories.Interfaces
{
    public interface IPayrollRepository
    {
        Task<Payroll?> GetByEmployeeAndPeriodAsync(int employeeId, int month, int year);
        Task<Payroll?> GetByIdAsync(int id);
        Task AddAsync(Payroll payroll);
        IQueryable<Payroll> GetPayrollsQuery();
        Task SaveChangesAsync();
    }
}
