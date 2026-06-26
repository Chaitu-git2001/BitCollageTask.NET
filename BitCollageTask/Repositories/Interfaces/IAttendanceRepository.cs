using BitCollageTask.Model;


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
