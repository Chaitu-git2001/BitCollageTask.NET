using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitCollageTask.Model
{
    internal class EmployeeProject
    {
        public int EmployeeProjectId { get; set; }

        public int EmployeeId { get; set; }
        public int ProjectId { get; set; }

        public DateTime AssignedDate { get; set; }

        public Employee Employee { get; set; } = null!;
        public Project Project { get; set; } = null!;
    }
}
