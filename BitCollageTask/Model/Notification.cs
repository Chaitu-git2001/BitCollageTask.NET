using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitCollageTask.Model
{
    internal class Notification
    {
        public int NotificationId { get; set; }
        public int EmployeeId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
        public bool IsRead { get; set; }

        public Employee Employee { get; set; } = null!;
    }
}
