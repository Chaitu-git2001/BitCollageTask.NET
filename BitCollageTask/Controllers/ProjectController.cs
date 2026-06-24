using BitCollageTask.DTOs;
using BitCollageTask.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BitCollageTask.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/projects")]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectService.GetAllProjectsAsync();
            return Ok(projects);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _projectService.GetProjectByIdAsync(id);
            if (p == null) return NotFound($"Project with ID {id} not found.");

            return Ok(p);
        }

        [Authorize(Roles = "Admin,HR,Manager")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProjectCreateDto dto)
        {
            var (success, message, projectId) = await _projectService.CreateProjectAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = projectId }, new { message, projectId });
        }

        [Authorize(Roles = "Admin,HR,Manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectCreateDto dto)
        {
            var (success, message) = await _projectService.UpdateProjectAsync(id, dto);
            if (!success) return NotFound(message);

            return Ok(new { message });
        }

        [Authorize(Roles = "Admin,HR,Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await _projectService.DeleteProjectAsync(id);
            if (!success) return NotFound(message);

            return Ok(new { message });
        }

        [Authorize(Roles = "Admin,HR,Manager")]
        [HttpPost("{projectId}/assign/{employeeId}")]
        public async Task<IActionResult> AssignEmployee(int projectId, int employeeId)
        {
            var (success, message) = await _projectService.AssignEmployeeAsync(projectId, employeeId);
            if (!success)
            {
                if (message.Contains("not found")) return NotFound(message);
                return BadRequest(message);
            }

            return Ok(new { message });
        }

        [HttpGet("{projectId}/employees")]
        public async Task<IActionResult> GetAssignedEmployees(int projectId)
        {
            var employees = await _projectService.GetAssignedEmployeesAsync(projectId);
            if (employees == null) return NotFound("Project not found.");

            return Ok(employees);
        }

        [HttpGet("/api/employees/{employeeId}/projects")]
        public async Task<IActionResult> GetAssignedProjects(int employeeId)
        {
            var projects = await _projectService.GetAssignedProjectsAsync(employeeId);
            if (projects == null) return NotFound("Employee not found.");

            return Ok(projects);
        }
    }
}
