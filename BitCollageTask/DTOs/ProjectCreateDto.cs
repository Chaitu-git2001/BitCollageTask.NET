using System;
using System.ComponentModel.DataAnnotations;

namespace BitCollageTask.DTOs
{
    public class ProjectCreateDto
    {
        [Required]
        public string ProjectName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string Status { get; set; } = "Active";
    }
}
