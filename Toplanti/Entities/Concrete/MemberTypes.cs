using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class MemberTypes: IEntity
    {
        public int MemberTypeID { get; set; }
        public string MemberTypeName { get; set; }
        public bool Status { get; set; }
        public int TotalRows { get; set; }
    }
}
