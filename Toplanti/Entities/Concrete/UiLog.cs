using Core.Entities;
using System;
using JetBrains.Annotations;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class UiLog: IEntity
    {
        public int UserId { get; set; }
        public string Parameters { get; set; }
        public string Message { get; set; }
        public string Ip { get; set; }
        public double Duration { get; set; }
        public DateTime? LogTime { get; set; }
        public string MethodName { get; set; }
        public string Audit { get; set; }
        
   
      
      
    }
}
