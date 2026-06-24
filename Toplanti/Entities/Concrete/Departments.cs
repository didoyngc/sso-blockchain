using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class Departments: IEntity
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public bool Status { get; set; }
        public int TotalRows { get; set; }
    }
}