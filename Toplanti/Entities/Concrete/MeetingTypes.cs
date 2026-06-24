using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class MeetingTypes: IEntity
    {
        public int MeetingTypeID { get; set; }
        public string MeetingTypeName { get; set; }
        public bool IsUnitary { get; set; }
        public bool Status { get; set; }
        public int TotalRows { get; set; }
    }
}
