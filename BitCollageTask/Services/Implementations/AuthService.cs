using BitCollageTask.DTOs;
using BitCollageTask.Helpers;
using BitCollageTask.Model;
using BitCollageTask.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<(bool Success, string Message, int EmployeeId)> RegisterAsync(UserRegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            {
                return (false, "Username is already taken.", 0);
            }

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == dto.RoleName);
            if (role == null)
            {
                return (false, $"Role '{dto.RoleName}' does not exist.", 0);
            }

            var dept = await _context.Departments.FindAsync(dto.DepartmentId);
            if (dept == null)
            {
                return (false, "Department not found.", 0);
            }

            var desig = await _context.Designations.FindAsync(dto.DesignationId);
            if (desig == null)
            {
                return (false, "Designation not found.", 0);
            }

            // Create Employee first
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Salary = dto.Salary,
                JoiningDate = DateTime.UtcNow,
                Status = "Active",
                DepartmentId = dto.DepartmentId,
                DesignationId = dto.DesignationId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Create User linked to Employee
            var user = new User
            {
                Username = dto.Username,
                PasswordHash = PasswordHasher.Hash(dto.Password),
                RoleId = role.RoleId,
                EmployeeId = employee.EmployeeId
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return (true, "User registered successfully", employee.EmployeeId);
        }

        public async Task<(bool Success, string Message, AuthResponseDto? Response)> LoginAsync(UserLoginDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
            {
                return (false, "Invalid username or password.", null);
            }

            if (user.Employee.IsDeleted)
            {
                return (false, "This user's employee profile has been deleted.", null);
            }

            var token = GenerateJwtToken(user);

            var responseDto = new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                Role = user.Role.RoleName,
                EmployeeId = user.EmployeeId
            };

            return (true, "Login successful", responseDto);
        }

        public async Task SeedAsync()
        {
            // Seed base entities if database is empty
            if (!await _context.Roles.AnyAsync())
            {
                _context.Roles.AddRange(
                    new Role { RoleId = 1, RoleName = "Admin" },
                    new Role { RoleId = 2, RoleName = "HR" },
                    new Role { RoleId = 3, RoleName = "Manager" },
                    new Role { RoleId = 4, RoleName = "Employee" }
                );
                await _context.SaveChangesAsync();
            }

            if (!await _context.Designations.AnyAsync())
            {
                _context.Designations.AddRange(
                    new Designation { DesignationId = 1, DesignationName = "Software Engineer", Description = "Develops software" },
                    new Designation { DesignationId = 2, DesignationName = "Senior Software Engineer", Description = "Leads development" },
                    new Designation { DesignationId = 3, DesignationName = "HR Specialist", Description = "Manages human resources" },
                    new Designation { DesignationId = 4, DesignationName = "Project Manager", Description = "Manages projects" }
                );
                await _context.SaveChangesAsync();
            }

            if (!await _context.LeaveTypes.AnyAsync())
            {
                _context.LeaveTypes.AddRange(
                    new LeaveType { LeaveTypeId = 1, LeaveTypeName = "Casual Leave", DaysAllowed = 12 },
                    new LeaveType { LeaveTypeId = 2, LeaveTypeName = "Sick Leave", DaysAllowed = 10 },
                    new LeaveType { LeaveTypeId = 3, LeaveTypeName = "Earned Leave", DaysAllowed = 15 }
                );
                await _context.SaveChangesAsync();
            }

            if (!await _context.Departments.AnyAsync())
            {
                _context.Departments.Add(new Department { DepartmentName = "IT" });
                await _context.SaveChangesAsync();
            }

            // Seed Admin User
            if (!await _context.Users.AnyAsync(u => u.Username == "admin"))
            {
                var adminRole = await _context.Roles.FirstAsync(r => r.RoleName == "Admin");
                var itDept = await _context.Departments.FirstAsync();
                var pmDesig = await _context.Designations.FirstAsync();

                var employee = new Employee
                {
                    FirstName = "System",
                    LastName = "Administrator",
                    Email = "admin@company.com",
                    Status = "Active",
                    JoiningDate = DateTime.UtcNow,
                    DepartmentId = itDept.DepartmentId,
                    DesignationId = pmDesig.DesignationId,
                    Salary = 100000
                };
                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                var user = new User
                {
                    Username = "admin",
                    PasswordHash = PasswordHasher.Hash("Password123!"),
                    RoleId = adminRole.RoleId,
                    EmployeeId = employee.EmployeeId
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            
            var keyStr = _configuration["Jwt:Key"] ?? "SuperSecretKeyForJWTAuthTokenGeneration123456!!!";
            var key = Encoding.ASCII.GetBytes(keyStr);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role.RoleName),
                    new Claim("EmployeeId", user.EmployeeId.ToString())
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                Issuer = _configuration["Jwt:Issuer"] ?? "BitCollageTaskAPI",
                Audience = _configuration["Jwt:Audience"] ?? "BitCollageTaskUsers",
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
