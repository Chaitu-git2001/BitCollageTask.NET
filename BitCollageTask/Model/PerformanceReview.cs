using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitCollageTask.Model
{
    public class PerformanceReview
    {
        public int ReviewId { get; set; }

        public int EmployeeId { get; set; }
        public int ReviewerId { get; set; }

        public DateTime ReviewDate { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; } = string.Empty;

        public Employee Employee { get; set; } = null!;
    }

}
