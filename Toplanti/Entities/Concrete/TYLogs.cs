using System;
using System.Collections.Generic;
using System.Text;
using Core.Entities;

namespace Entities.Concrete
{
    public class TYLogs:IEntity
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Message { get; set; }
        public string MethodName { get; set; }
        public string Parameters { get; set; }
        public string Audit { get; set; }
        public string Ip { get; set; }
        public DateTime LogTime { get; set; }
        public double Duration { get; set; }
    }
}
