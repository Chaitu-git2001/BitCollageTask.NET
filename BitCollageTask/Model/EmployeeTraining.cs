using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitCollageTask.Model
{
    internal class EmployeeTraining
    {
        public int EmployeeTrainingId { get; set; }

        public int EmployeeId { get; set; }
        public int TrainingId { get; set; }

        public string CompletionStatus { get; set; } = string.Empty;

        public Employee Employee { get; set; } = null!;
        public TrainingProgram TrainingProgram { get; set; } = null!;
    }
}
