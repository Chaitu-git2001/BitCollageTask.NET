using System.ComponentModel.DataAnnotations;

namespace BitCollageTask.DTOs
{
    public class PayrollUpdateDto
    {
        [Range(0, double.MaxValue)]
        public decimal Bonus { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Deduction { get; set; }
    }
}
