using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitCollageTask.Model
{
    internal class EmployeeAsset
    {
        public int EmployeeAssetId { get; set; }

        public int EmployeeId { get; set; }
        public int AssetId { get; set; }

        public DateTime AssignedDate { get; set; }
        public DateTime? ReturnedDate { get; set; }

        public Employee Employee { get; set; } = null!;
        public Asset Asset { get; set; } = null!;
    }
}
