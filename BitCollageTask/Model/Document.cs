using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitCollageTask.Model
{
    internal class Document
    {
        public int DocumentId { get; set; }
        public int EmployeeId { get; set; }

        public string DocumentName { get; set; } = string.Empty;
        public string DocumentPath { get; set; } = string.Empty;

        public DateTime UploadDate { get; set; }

        public Employee Employee { get; set; } = null!;

    }
}
