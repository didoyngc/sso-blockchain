using System;
using System.Collections.Generic;
using System.Text;
using Core.Entities;

namespace Entities.Concrete
{
    public class SampleTable:IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Property { get; set; }
        public int Status { get; set; }
    }
}
