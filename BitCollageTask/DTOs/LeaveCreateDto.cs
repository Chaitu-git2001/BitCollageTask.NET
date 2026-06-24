using System;
using System.ComponentModel.DataAnnotations;

namespace BitCollageTask.DTOs
{
    public class LeaveCreateDto
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public int LeaveTypeId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}
