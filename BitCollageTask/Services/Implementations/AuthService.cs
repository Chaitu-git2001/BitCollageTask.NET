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
                EmployeeType = dto.EmployeeType,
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
                _context.Departments.AddRange(
                    new Department { DepartmentName = "IT" },
                    new Department { DepartmentName = "HR" },
                    new Department { DepartmentName = "Finance" },
                    new Department { DepartmentName = "Sales" },
                    new Department { DepartmentName = "Marketing" }
                );
                await _context.SaveChangesAsync();
            }
            else
            {
                var existingDepts = await _context.Departments.Select(d => d.DepartmentName).ToListAsync();
                var extraDepts = new[] { "HR", "Finance", "Sales", "Marketing" };
                foreach (var deptName in extraDepts)
                {
                    if (!existingDepts.Contains(deptName))
                    {
                        _context.Departments.Add(new Department { DepartmentName = deptName });
                    }
                }
                await _context.SaveChangesAsync();
            }

            // Seed Admin User
            if (!await _context.Users.AnyAsync(u => u.Username == "admin"))
            {
                var adminRole = await _context.Roles.FirstAsync(r => r.RoleName == "Admin");
                var itDept = await _context.Departments.FirstAsync(d => d.DepartmentName == "IT");
                var pmDesig = await _context.Designations.FirstAsync(d => d.DesignationName == "Software Engineer");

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

            // Seed 20 extra employees across the 5 departments with all types of employees
            if (await _context.Employees.CountAsync() < 10)
            {
                var departments = await _context.Departments.ToDictionaryAsync(d => d.DepartmentName, d => d.DepartmentId);
                var roles = await _context.Roles.ToDictionaryAsync(r => r.RoleName, r => r.RoleId);
                var designations = await _context.Designations.ToDictionaryAsync(d => d.DesignationName, d => d.DesignationId);

                var seedData = new[]
                {
                    // Department 1 (IT) - 5 Employees
                    new { Username = "alicesmith", FirstName = "Alice", LastName = "Smith", Email = "alice.smith@company.com", Phone = "123-456-7891", Address = "123 IT Lane", Salary = 95000m, Dept = "IT", Role = "Manager", Desig = "Project Manager", Type = "Full-Time" },
                    new { Username = "bobjones", FirstName = "Bob", LastName = "Jones", Email = "bob.jones@company.com", Phone = "123-456-7892", Address = "456 IT Lane", Salary = 65000m, Dept = "IT", Role = "Employee", Desig = "Software Engineer", Type = "Part-Time" },
                    new { Username = "charliebrown", FirstName = "Charlie", LastName = "Brown", Email = "charlie.brown@company.com", Phone = "123-456-7893", Address = "789 IT Lane", Salary = 85000m, Dept = "IT", Role = "Employee", Desig = "Senior Software Engineer", Type = "Contractor" },
                    new { Username = "oscarwilde", FirstName = "Oscar", LastName = "Wilde", Email = "oscar.wilde@company.com", Phone = "123-456-7905", Address = "333 IT Lane", Salary = 64000m, Dept = "IT", Role = "Employee", Desig = "Software Engineer", Type = "Full-Time" },
                    new { Username = "tonystark", FirstName = "Tony", LastName = "Stark", Email = "tony.stark@company.com", Phone = "123-456-7910", Address = "888 IT Lane", Salary = 150000m, Dept = "IT", Role = "Employee", Desig = "Senior Software Engineer", Type = "Full-Time" },

                    // Department 2 (HR) - 3 Employees
                    new { Username = "dianaprince", FirstName = "Diana", LastName = "Prince", Email = "diana.prince@company.com", Phone = "123-456-7894", Address = "101 HR Blvd", Salary = 70000m, Dept = "HR", Role = "HR", Desig = "HR Specialist", Type = "Full-Time" },
                    new { Username = "evanwright", FirstName = "Evan", LastName = "Wright", Email = "evan.wright@company.com", Phone = "123-456-7895", Address = "202 HR Blvd", Salary = 72000m, Dept = "HR", Role = "HR", Desig = "HR Specialist", Type = "Part-Time" },
                    new { Username = "rachelgreen", FirstName = "Rachel", LastName = "Green", Email = "rachel.green@company.com", Phone = "123-456-7908", Address = "666 HR Blvd", Salary = 71000m, Dept = "HR", Role = "HR", Desig = "HR Specialist", Type = "Contractor" },

                    // Department 3 (Finance) - 4 Employees
                    new { Username = "fionagallagher", FirstName = "Fiona", LastName = "Gallagher", Email = "fiona.gallagher@company.com", Phone = "123-456-7896", Address = "303 Finance St", Salary = 90000m, Dept = "Finance", Role = "Manager", Desig = "Project Manager", Type = "Full-Time" },
                    new { Username = "georgeclark", FirstName = "George", LastName = "Clark", Email = "george.clark@company.com", Phone = "123-456-7897", Address = "404 Finance St", Salary = 88000m, Dept = "Finance", Role = "Employee", Desig = "Senior Software Engineer", Type = "Contractor" },
                    new { Username = "hannahabbott", FirstName = "Hannah", LastName = "Abbott", Email = "hannah.abbott@company.com", Phone = "123-456-7898", Address = "505 Finance St", Salary = 60000m, Dept = "Finance", Role = "Employee", Desig = "Software Engineer", Type = "Part-Time" },
                    new { Username = "quincyjones", FirstName = "Quincy", LastName = "Jones", Email = "quincy.jones@company.com", Phone = "123-456-7907", Address = "555 Finance St", Salary = 61000m, Dept = "Finance", Role = "Employee", Desig = "Software Engineer", Type = "Full-Time" },

                    // Department 4 (Sales) - 5 Employees
                    new { Username = "ianmalcolm", FirstName = "Ian", LastName = "Malcolm", Email = "ian.malcolm@company.com", Phone = "123-456-7899", Address = "606 Sales Rd", Salary = 80000m, Dept = "Sales", Role = "Manager", Desig = "Project Manager", Type = "Full-Time" },
                    new { Username = "juliaroberts", FirstName = "Julia", LastName = "Roberts", Email = "julia.roberts@company.com", Phone = "123-456-7900", Address = "707 Sales Rd", Salary = 55000m, Dept = "Sales", Role = "Employee", Desig = "Software Engineer", Type = "Part-Time" },
                    new { Username = "kevinbacon", FirstName = "Kevin", LastName = "Bacon", Email = "kevin.bacon@company.com", Phone = "123-456-7901", Address = "808 Sales Rd", Salary = 58000m, Dept = "Sales", Role = "Employee", Desig = "Software Engineer", Type = "Contractor" },
                    new { Username = "pennyh", FirstName = "Penny", LastName = "Hofstadter", Email = "penny.h@company.com", Phone = "123-456-7906", Address = "444 Sales Rd", Salary = 57000m, Dept = "Sales", Role = "Employee", Desig = "Software Engineer", Type = "Full-Time" },
                    new { Username = "steverogers", FirstName = "Steve", LastName = "Rogers", Email = "steve.rogers@company.com", Phone = "123-456-7909", Address = "777 Sales Rd", Salary = 87000m, Dept = "Sales", Role = "Employee", Desig = "Senior Software Engineer", Type = "Full-Time" },

                    // Department 5 (Marketing) - 3 Employees
                    new { Username = "lauracroft", FirstName = "Laura", LastName = "Croft", Email = "laura.croft@company.com", Phone = "123-456-7902", Address = "909 Marketing Ave", Salary = 85000m, Dept = "Marketing", Role = "Manager", Desig = "Project Manager", Type = "Full-Time" },
                    new { Username = "miketyson", FirstName = "Mike", LastName = "Tyson", Email = "mike.tyson@company.com", Phone = "123-456-7903", Address = "111 Marketing Ave", Salary = 62000m, Dept = "Marketing", Role = "Employee", Desig = "Software Engineer", Type = "Part-Time" },
                    new { Username = "ninasimone", FirstName = "Nina", LastName = "Simone", Email = "nina.simone@company.com", Phone = "123-456-7904", Address = "222 Marketing Ave", Salary = 80000m, Dept = "Marketing", Role = "Employee", Desig = "Senior Software Engineer", Type = "Contractor" }
                };

                foreach (var item in seedData)
                {
                    var employee = new Employee
                    {
                        FirstName = item.FirstName,
                        LastName = item.LastName,
                        Email = item.Email,
                        Phone = item.Phone,
                        Address = item.Address,
                        Salary = item.Salary,
                        Status = "Active",
                        EmployeeType = item.Type,
                        JoiningDate = DateTime.UtcNow.AddDays(-new Random().Next(30, 365)),
                        DepartmentId = departments[item.Dept],
                        DesignationId = designations[item.Desig]
                    };
                    _context.Employees.Add(employee);
                    await _context.SaveChangesAsync();

                    var user = new User
                    {
                        Username = item.Username,
                        PasswordHash = PasswordHasher.Hash("Password123!"),
                        RoleId = roles[item.Role],
                        EmployeeId = employee.EmployeeId
                    };
                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }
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
