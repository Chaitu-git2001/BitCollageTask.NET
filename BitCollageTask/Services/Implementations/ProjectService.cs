using BitCollageTask.DTOs;
using BitCollageTask.Model;
using BitCollageTask.Repositories.Interfaces;
using BitCollageTask.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Implementations
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public ProjectService(
            IProjectRepository projectRepository,
            IEmployeeRepository employeeRepository)
        {
            _projectRepository = projectRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<List<ProjectDto>> GetAllProjectsAsync()
        {
            var projects = await _projectRepository.GetAllAsync();
            return projects.Select(p => new ProjectDto
            {
                ProjectId = p.ProjectId,
                ProjectName = p.ProjectName,
                Description = p.Description,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Status = p.Status
            }).ToList();
        }

        public async Task<ProjectDto?> GetProjectByIdAsync(int id)
        {
            var p = await _projectRepository.GetByIdAsync(id);
            if (p == null) return null;

            return new ProjectDto
            {
                ProjectId = p.ProjectId,
                ProjectName = p.ProjectName,
                Description = p.Description,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Status = p.Status
            };
        }

        public async Task<(bool Success, string Message, int ProjectId)> CreateProjectAsync(ProjectCreateDto dto)
        {
            var project = new Project
            {
                ProjectName = dto.ProjectName,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = dto.Status
            };

            await _projectRepository.AddAsync(project);
            await _projectRepository.SaveChangesAsync();

            return (true, "Project created successfully", project.ProjectId);
        }

        public async Task<(bool Success, string Message)> UpdateProjectAsync(int id, ProjectCreateDto dto)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            if (project == null) return (false, $"Project with ID {id} not found.");

            project.ProjectName = dto.ProjectName;
            project.Description = dto.Description;
            project.StartDate = dto.StartDate;
            project.EndDate = dto.EndDate;
            project.Status = dto.Status;

            await _projectRepository.UpdateAsync(project);
            await _projectRepository.SaveChangesAsync();

            return (true, "Project updated successfully");
        }

        public async Task<(bool Success, string Message)> DeleteProjectAsync(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            if (project == null) return (false, $"Project with ID {id} not found.");

            await _projectRepository.DeleteAsync(project);
            await _projectRepository.SaveChangesAsync();

            return (true, "Project deleted successfully");
        }

        public async Task<(bool Success, string Message)> AssignEmployeeAsync(int projectId, int employeeId)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null) return (false, "Project not found.");

            var employee = await _employeeRepository.GetByIdAsync(employeeId);
            if (employee == null) return (false, "Employee not found.");

            // Check if already assigned
            var existing = await _projectRepository.GetAssignmentAsync(projectId, employeeId);
            if (existing != null)
            {
                return (false, "Employee is already assigned to this project.");
            }

            var assignment = new EmployeeProject
            {
                ProjectId = projectId,
                EmployeeId = employeeId,
                AssignedDate = DateTime.UtcNow
            };

            await _projectRepository.AddAssignmentAsync(assignment);
            await _projectRepository.SaveChangesAsync();

            return (true, "Employee assigned to project successfully");
        }

        public async Task<List<EmployeeDto>?> GetAssignedEmployeesAsync(int projectId)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null) return null;

            return await _projectRepository.GetAssignmentsQuery()
                .Where(ep => ep.ProjectId == projectId)
                .Select(ep => new EmployeeDto
                {
                    EmployeeId = ep.Employee.EmployeeId,
                    FirstName = ep.Employee.FirstName,
                    LastName = ep.Employee.LastName,
                    Email = ep.Employee.Email,
                    Phone = ep.Employee.Phone,
                    Address = ep.Employee.Address,
                    Salary = ep.Employee.Salary,
                    JoiningDate = ep.Employee.JoiningDate,
                    Status = ep.Employee.Status,
                    DepartmentId = ep.Employee.DepartmentId,
                    DepartmentName = ep.Employee.Department.DepartmentName,
                    DesignationId = ep.Employee.DesignationId,
                    DesignationName = ep.Employee.Designation.DesignationName,
                    IsDeleted = ep.Employee.IsDeleted
                })
                .ToListAsync();
        }

        public async Task<List<ProjectDto>?> GetAssignedProjectsAsync(int employeeId)
        {
            var employee = await _employeeRepository.GetByIdAsync(employeeId);
            if (employee == null) return null;

            return await _projectRepository.GetAssignmentsQuery()
                .Where(ep => ep.EmployeeId == employeeId)
                .Select(ep => new ProjectDto
                {
                    ProjectId = ep.Project.ProjectId,
                    ProjectName = ep.Project.ProjectName,
                    Description = ep.Project.Description,
                    StartDate = ep.Project.StartDate,
                    EndDate = ep.Project.EndDate,
                    Status = ep.Project.Status
                })
                .ToListAsync();
        }
    }
}
