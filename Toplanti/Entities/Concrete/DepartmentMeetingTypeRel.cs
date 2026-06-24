using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class DepartmentMeetingTypeRel: IEntity
    {
        public int DMTRelID { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } 
        public int MeetingTypeId { get; set; }
        public string MeetingTypeName { get; set; }
        public bool Status { get; set; }
    }
}