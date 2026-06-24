using BitCollageTask.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Interfaces
{
    public interface IProjectService
    {
        Task<List<ProjectDto>> GetAllProjectsAsync();
        Task<ProjectDto?> GetProjectByIdAsync(int id);
        Task<(bool Success, string Message, int ProjectId)> CreateProjectAsync(ProjectCreateDto dto);
        Task<(bool Success, string Message)> UpdateProjectAsync(int id, ProjectCreateDto dto);
        Task<(bool Success, string Message)> DeleteProjectAsync(int id);
        Task<(bool Success, string Message)> AssignEmployeeAsync(int projectId, int employeeId);
        Task<List<EmployeeDto>?> GetAssignedEmployeesAsync(int projectId);
        Task<List<ProjectDto>?> GetAssignedProjectsAsync(int employeeId);
    }
}
