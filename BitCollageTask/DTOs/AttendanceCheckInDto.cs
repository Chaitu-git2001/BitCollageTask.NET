using System;

namespace BitCollageTask.DTOs
{
    public class AttendanceCheckInDto
    {
        public int EmployeeId { get; set; }
        public DateTime? AttendanceDate { get; set; }
        public TimeSpan? CheckInTime { get; set; }
    }
}
