using System.ComponentModel.DataAnnotations;

namespace BitCollageTask.DTOs
{
    public class LeaveStatusUpdateDto
    {
        [Required]
        [RegularExpression("^(Approved|Rejected)$", ErrorMessage = "Status must be Approved or Rejected")]
        public string Status { get; set; } = string.Empty;
    }
}
