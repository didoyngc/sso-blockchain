using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class Managers: IEntity
    {
        public int ManagerID { get; set; }
        public int? UserId { get; set; }
        public int? DMTRId { get; set; }
        public int Status { get; set; }
    }
}