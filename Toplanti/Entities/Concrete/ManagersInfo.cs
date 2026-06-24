using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class ManagersInfo: IEntity
    {
        public int ManagerID { get; set; }
        public int? UserId { get; set; }
        public int? DMTRId { get; set; }
        public bool Status { get; set; }
        public string Mail { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Tc { get; set; }
        public string Unvan { get; set; }
        public string Gsm { get; set; }
        public string Phone { get; set; }
        public string DepartmentName { get; set; }
        public string MeetingTypeName { get; set; }
        public int TotalRows { get; set; }
    }
}
