using System;
using System.ComponentModel.DataAnnotations;

namespace BitCollageTask.DTOs
{
    public class EmployeeCreateDto
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }

        public DateTime JoiningDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Active";
        public string EmployeeType { get; set; } = "Full-Time";

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        public int DesignationId { get; set; }
    }
}
