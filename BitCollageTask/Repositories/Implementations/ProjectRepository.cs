using BitCollageTask.Model;
using BitCollageTask.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace BitCollageTask.Repositories.Implementations
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAllAsync()
        {
            return await _context.Projects.ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects.FindAsync(id);
        }

        public async Task AddAsync(Project project)
        {
            await _context.Projects.AddAsync(project);
        }

        public async Task UpdateAsync(Project project)
        {
            _context.Entry(project).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Project project)
        {
            _context.Projects.Remove(project);
            await Task.CompletedTask;
        }

        public async Task<EmployeeProject?> GetAssignmentAsync(int projectId, int employeeId)
        {
            return await _context.EmployeeProjects
                .FirstOrDefaultAsync(ep => ep.ProjectId == projectId && ep.EmployeeId == employeeId);
        }

        public async Task AddAssignmentAsync(EmployeeProject assignment)
        {
            await _context.EmployeeProjects.AddAsync(assignment);
        }

        public IQueryable<EmployeeProject> GetAssignmentsQuery()
        {
            return _context.EmployeeProjects
                .Include(ep => ep.Employee)
                .ThenInclude(e => e.Department)
                .Include(ep => ep.Employee)
                .ThenInclude(e => e.Designation)
                .Include(ep => ep.Project)
                .AsQueryable();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
