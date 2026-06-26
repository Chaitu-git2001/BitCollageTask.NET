using BitCollageTask.Controllers;
using BitCollageTask.DTOs;
using BitCollageTask.Model;
using BitCollageTask.Repositories.Implementations;
using BitCollageTask.Services.Implementations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BitCollageTask
{
    [TestClass]
    public class Test1
    {
        private ApplicationDbContext GetInMemoryContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            var context = new ApplicationDbContext(options);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            return context;
        }

        private IConfiguration GetMockConfiguration()
        {
            var inMemorySettings = new Dictionary<string, string?> {
                {"Jwt:Key", "SuperSecretKeyForJWTAuthTokenGeneration123456!!!"},
                {"Jwt:Issuer", "BitCollageTaskAPI"},
                {"Jwt:Audience", "BitCollageTaskUsers"}
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();
        }

        private void SetControllerUser(ControllerBase controller, int employeeId, string role)
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Name, "testuser"),
                new Claim(ClaimTypes.Role, role),
                new Claim("EmployeeId", employeeId.ToString())
            }, "mock"));

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [TestMethod]
        public async Task Test_RegisterAndLogin_Success()
        {
            using var context = GetInMemoryContext("AuthTest");
            var config = GetMockConfiguration();
            var authService = new AuthService(context, config);
            var authController = new AuthController(authService);

            // 1. Seed base data
            await authController.Seed();

            // Verify seeded roles exist
            Assert.IsTrue(await context.Roles.AnyAsync());

            var firstDept = await context.Departments.FirstAsync();
            var firstDesig = await context.Designations.FirstAsync();

            // 2. Register a new user
            var regDto = new UserRegisterDto
            {
                Username = "newemployee",
                Password = "Password123!",
                Email = "newemployee@test.com",
                FirstName = "John",
                LastName = "Doe",
                DepartmentId = firstDept.DepartmentId,
                DesignationId = firstDesig.DesignationId,
                RoleName = "Employee"
            };

            var regResult = await authController.Register(regDto);
            Assert.IsInstanceOfType(regResult, typeof(OkObjectResult));

            // 3. Login
            var loginDto = new UserLoginDto
            {
                Username = "newemployee",
                Password = "Password123!"
            };

            var loginResult = await authController.Login(loginDto);
            Assert.IsInstanceOfType(loginResult, typeof(OkObjectResult));

            var okVal = (OkObjectResult)loginResult;
            var response = (AuthResponseDto)okVal.Value!;
            
            Assert.AreEqual("newemployee", response.Username);
            Assert.AreEqual("Employee", response.Role);
            Assert.IsTrue(response.EmployeeId > 0);
            Assert.IsFalse(string.IsNullOrEmpty(response.Token));
        }

        [TestMethod]
        public async Task Test_DatabaseSeedingCounts_Success()
        {
            using var context = GetInMemoryContext("SeedingTest");
            var config = GetMockConfiguration();
            var authService = new AuthService(context, config);
            var authController = new AuthController(authService);

            // Seed database
            await authController.Seed();

            // Verify departments count
            var departments = await context.Departments.ToListAsync();
            Assert.AreEqual(5, departments.Count);

            var itDept = departments.FirstOrDefault(d => d.DepartmentName == "IT");
            var hrDept = departments.FirstOrDefault(d => d.DepartmentName == "HR");
            var financeDept = departments.FirstOrDefault(d => d.DepartmentName == "Finance");
            var salesDept = departments.FirstOrDefault(d => d.DepartmentName == "Sales");
            var marketingDept = departments.FirstOrDefault(d => d.DepartmentName == "Marketing");

            Assert.IsNotNull(itDept);
            Assert.IsNotNull(hrDept);
            Assert.IsNotNull(financeDept);
            Assert.IsNotNull(salesDept);
            Assert.IsNotNull(marketingDept);

            // Verify employee counts (including system admin who is in IT)
            var totalEmployees = await context.Employees.ToListAsync();
            Assert.AreEqual(21, totalEmployees.Count);

            var itEmployees = totalEmployees.Where(e => e.DepartmentId == itDept.DepartmentId).ToList();
            var hrEmployees = totalEmployees.Where(e => e.DepartmentId == hrDept.DepartmentId).ToList();
            var financeEmployees = totalEmployees.Where(e => e.DepartmentId == financeDept.DepartmentId).ToList();
            var salesEmployees = totalEmployees.Where(e => e.DepartmentId == salesDept.DepartmentId).ToList();
            var marketingEmployees = totalEmployees.Where(e => e.DepartmentId == marketingDept.DepartmentId).ToList();

            Assert.AreEqual(6, itEmployees.Count); // 5 seeded + 1 admin
            Assert.AreEqual(3, hrEmployees.Count); // 3 seeded
            Assert.AreEqual(4, financeEmployees.Count); // 4 seeded
            Assert.AreEqual(5, salesEmployees.Count); // 5 seeded
            Assert.AreEqual(3, marketingEmployees.Count); // 3 seeded

            // Verify employee types distribution
            var fullTimeCount = totalEmployees.Count(e => e.EmployeeType == "Full-Time");
            var partTimeCount = totalEmployees.Count(e => e.EmployeeType == "Part-Time");
            var contractorCount = totalEmployees.Count(e => e.EmployeeType == "Contractor");

            // admin is Full-Time + 10 seeded Full-Time = 11 Full-Time
            Assert.AreEqual(11, fullTimeCount);
            Assert.AreEqual(5, partTimeCount);
            Assert.AreEqual(5, contractorCount);
        }

        [TestMethod]
        public async Task Test_EmployeeCRUD_WithSoftDeleteAndSearch()
        {
            using var context = GetInMemoryContext("EmployeeCRUDTest");
            var config = GetMockConfiguration();
            
            // Seed base entities
            var authService = new AuthService(context, config);
            var authController = new AuthController(authService);
            await authController.Seed();

            var firstDept = await context.Departments.FirstAsync();
            var designatives = await context.Designations.ToListAsync();
            var firstDesig = designatives[0];
            var secondDesig = designatives.Count > 1 ? designatives[1] : designatives[0];

            var employeeRepo = new EmployeeRepository(context);
            var departmentRepo = new DepartmentRepository(context);
            var employeeService = new EmployeeService(employeeRepo, departmentRepo, context);
            var controller = new EmployeeController(employeeService);
            SetControllerUser(controller, 1, "Admin");

            // 1. Create Employee
            var createDto = new EmployeeCreateDto
            {
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@test.com",
                Phone = "1234567890",
                Address = "123 Main St",
                Salary = 60000,
                DepartmentId = firstDept.DepartmentId,
                DesignationId = firstDesig.DesignationId,
                Status = "Active"
            };

            var createRes = await controller.Create(createDto);
            if (createRes is BadRequestObjectResult badRequest)
            {
                Assert.Fail($"Create employee failed with BadRequest: {badRequest.Value}");
            }
            Assert.IsInstanceOfType(createRes, typeof(CreatedAtActionResult));

            // Get the created employee's ID
            var createdEmp = await context.Employees.FirstAsync(e => e.Email == "jane.smith@test.com");
            var empId = createdEmp.EmployeeId;

            // 2. Read Employee
            var getRes = await controller.GetById(empId);
            Assert.IsInstanceOfType(getRes, typeof(OkObjectResult));
            var empDto = (EmployeeDto)((OkObjectResult)getRes).Value!;
            Assert.AreEqual("Jane", empDto.FirstName);

            // 3. Update Employee
            var updateDto = new EmployeeUpdateDto
            {
                FirstName = "Jane Modified",
                LastName = "Smith",
                Email = "jane.smith@test.com",
                Phone = "0987654321",
                Address = "456 Oak St",
                Salary = 65000,
                DepartmentId = firstDept.DepartmentId,
                DesignationId = secondDesig.DesignationId,
                Status = "Active",
                JoiningDate = DateTime.UtcNow
            };

            var updateRes = await controller.Update(empId, updateDto);
            Assert.IsInstanceOfType(updateRes, typeof(OkObjectResult));

            var updatedEmp = await context.Employees.FindAsync(empId);
            Assert.AreEqual("Jane Modified", updatedEmp!.FirstName);
            Assert.AreEqual(65000, updatedEmp.Salary);

            // 4. Search and Pagination
            var searchRes = await controller.GetAll("Jane", null, null, null, null, 1, 10);
            Assert.IsInstanceOfType(searchRes, typeof(OkObjectResult));
            var searchPaged = (PagedResponse<EmployeeDto>)((OkObjectResult)searchRes).Value!;
            Assert.AreEqual(1, searchPaged.TotalCount);
            Assert.AreEqual("Jane Modified", searchPaged.Items.First().FirstName);

            // 5. Delete (Soft Delete)
            var deleteRes = await controller.Delete(empId);
            Assert.IsInstanceOfType(deleteRes, typeof(OkObjectResult));

            // Verify soft-deleted item is not retrieved by normal queries due to Global Query Filter
            var deletedInContext = await context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == empId);
            Assert.IsNull(deletedInContext); // Filter active

            // Verify it still exists in DB if we ignore filters
            var deletedIgnoreFilter = await context.Employees.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.EmployeeId == empId);
            Assert.IsNotNull(deletedIgnoreFilter);
            Assert.IsTrue(deletedIgnoreFilter.IsDeleted);
            Assert.AreEqual("Terminated", deletedIgnoreFilter.Status);
        }

        [TestMethod]
        public async Task Test_AttendanceCheckInAndCheckOut()
        {
            using var context = GetInMemoryContext("AttendanceTest");
            var config = GetMockConfiguration();
            
            var authService = new AuthService(context, config);
            var authController = new AuthController(authService);
            await authController.Seed();

            var emp = await context.Employees.FirstAsync();

            var attendanceRepo = new AttendanceRepository(context);
            var employeeRepo = new EmployeeRepository(context);
            var attendanceService = new AttendanceService(attendanceRepo, employeeRepo);
            var controller = new AttendanceController(attendanceService);
            SetControllerUser(controller, emp.EmployeeId, "Employee");

            // 1. Check In
            var checkInDto = new AttendanceCheckInDto
            {
                EmployeeId = emp.EmployeeId,
                AttendanceDate = DateTime.UtcNow.Date,
                CheckInTime = new TimeSpan(8, 30, 0) // On time check-in
            };

            var checkInRes = await controller.CheckIn(checkInDto);
            Assert.IsInstanceOfType(checkInRes, typeof(OkObjectResult));
            
            var checkInDb = await context.Attendances.FirstAsync(a => a.EmployeeId == emp.EmployeeId);
            Assert.AreEqual("Present", checkInDb.Status);

            // 2. Check Out
            var checkOutDto = new AttendanceCheckInDto
            {
                EmployeeId = emp.EmployeeId,
                AttendanceDate = DateTime.UtcNow.Date,
                CheckInTime = new TimeSpan(17, 30, 0) // 9 hours later
            };

            var checkOutRes = await controller.CheckOut(checkOutDto);
            Assert.IsInstanceOfType(checkOutRes, typeof(OkObjectResult));

            var checkOutDb = await context.Attendances.FirstAsync(a => a.EmployeeId == emp.EmployeeId);
            Assert.AreEqual(new TimeSpan(17, 30, 0), checkOutDb.CheckOutTime);
            Assert.AreEqual("Present", checkOutDb.Status); // Maintained Present status
        }

        [TestMethod]
        public async Task Test_LeaveRequestAndApproval()
        {
            using var context = GetInMemoryContext("LeaveTest");
            var config = GetMockConfiguration();
            
            var authService = new AuthService(context, config);
            var authController = new AuthController(authService);
            await authController.Seed();

            var emp = await context.Employees.FirstAsync();

            var leaveRepo = new LeaveRequestRepository(context);
            var employeeRepo = new EmployeeRepository(context);
            var leaveService = new LeaveService(leaveRepo, employeeRepo);
            var controller = new LeaveController(leaveService);
            SetControllerUser(controller, emp.EmployeeId, "Employee");

            // 1. Request Leave
            var leaveCreate = new LeaveCreateDto
            {
                EmployeeId = emp.EmployeeId,
                LeaveTypeId = 1, // Casual Leave (12 allowed)
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(3), // 3 days
                Reason = "Vacation"
            };

            var reqRes = await controller.RequestLeave(leaveCreate);
            Assert.IsInstanceOfType(reqRes, typeof(OkObjectResult));

            var request = await context.LeaveRequests.FirstAsync(r => r.EmployeeId == emp.EmployeeId);
            Assert.AreEqual("Pending", request.Status);

            // 2. Approve Leave
            SetControllerUser(controller, emp.EmployeeId, "HR"); // Change role to HR for approval
            var statusUpdate = new LeaveStatusUpdateDto { Status = "Approved" };

            var approveRes = await controller.UpdateStatus(request.LeaveId, statusUpdate);
            Assert.IsInstanceOfType(approveRes, typeof(OkObjectResult));

            var approvedRequest = await context.LeaveRequests.FindAsync(request.LeaveId);
            Assert.AreEqual("Approved", approvedRequest!.Status);
        }

        [TestMethod]
        public async Task Test_PayrollGeneration()
        {
            using var context = GetInMemoryContext("PayrollTest");
            var config = GetMockConfiguration();
            
            var authService = new AuthService(context, config);
            var authController = new AuthController(authService);
            await authController.Seed();

            var emp = await context.Employees.FirstAsync(); // Seeded admin with 100000 salary

            var payrollRepo = new PayrollRepository(context);
            var employeeRepo = new EmployeeRepository(context);
            var payrollService = new PayrollService(payrollRepo, employeeRepo);
            var controller = new PayrollController(payrollService);
            SetControllerUser(controller, emp.EmployeeId, "HR");

            // 1. Generate Payroll
            var genDto = new PayrollGenerateDto
            {
                EmployeeId = emp.EmployeeId,
                Month = 6,
                Year = 2026,
                Bonus = 5000,
                Deduction = 2000
            };

            var genRes = await controller.GeneratePayroll(genDto);
            Assert.IsInstanceOfType(genRes, typeof(OkObjectResult));

            var payroll = await context.Payrolls.FirstAsync(p => p.EmployeeId == emp.EmployeeId);
            Assert.AreEqual(100000, payroll.BasicSalary);
            Assert.AreEqual(5000, payroll.Bonus);
            Assert.AreEqual(2000, payroll.Deduction);
            Assert.AreEqual(103000, payroll.NetSalary); // 100000 + 5000 - 2000
        }

        [TestMethod]
        public async Task Test_ProjectAssignment()
        {
            using var context = GetInMemoryContext("ProjectTest");
            var config = GetMockConfiguration();
            
            var authService = new AuthService(context, config);
            var authController = new AuthController(authService);
            await authController.Seed();

            var emp = await context.Employees.FirstAsync();

            var projectRepo = new ProjectRepository(context);
            var employeeRepo = new EmployeeRepository(context);
            var projectService = new ProjectService(projectRepo, employeeRepo);
            var controller = new ProjectController(projectService);
            SetControllerUser(controller, emp.EmployeeId, "Manager");

            // 1. Create Project
            var createProjDto = new ProjectCreateDto
            {
                ProjectName = "Alpha System",
                Description = "Rebuild core systems",
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(3)
            };

            var createRes = await controller.Create(createProjDto);
            Assert.IsInstanceOfType(createRes, typeof(CreatedAtActionResult));

            var project = await context.Projects.FirstAsync(p => p.ProjectName == "Alpha System");

            // 2. Assign Employee
            var assignRes = await controller.AssignEmployee(project.ProjectId, emp.EmployeeId);
            Assert.IsInstanceOfType(assignRes, typeof(OkObjectResult));

            // Verify mapping exists
            var hasAssign = await context.EmployeeProjects.AnyAsync(ep => ep.ProjectId == project.ProjectId && ep.EmployeeId == emp.EmployeeId);
            Assert.IsTrue(hasAssign);
        }
    }
}
