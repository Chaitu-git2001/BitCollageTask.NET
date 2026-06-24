using System.ComponentModel.DataAnnotations;

namespace BitCollageTask.DTOs
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentName { get; set; } = string.Empty;
    }
}
