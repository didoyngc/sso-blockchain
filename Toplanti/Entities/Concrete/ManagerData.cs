using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class ManagerData
    {
        public int ManagerID { get; set; }
        public int? UserId { get; set; }
        public int? DMTRId { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int MeetingTypeId { get; set; }
        public string MeetingTypeName { get; set; }
        public bool IsUnitary { get; set; }
        public int Status { get; set; }
    }
}
