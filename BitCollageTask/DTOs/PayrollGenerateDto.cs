using System.ComponentModel.DataAnnotations;

namespace BitCollageTask.DTOs
{
    public class PayrollGenerateDto
    {
        public int? EmployeeId { get; set; } // If null, generates for all active employees

        [Required]
        [Range(1, 12)]
        public int Month { get; set; }

        [Required]
        [Range(2000, 2100)]
        public int Year { get; set; }

        public decimal Bonus { get; set; } = 0;
        public decimal Deduction { get; set; } = 0;
    }
}
