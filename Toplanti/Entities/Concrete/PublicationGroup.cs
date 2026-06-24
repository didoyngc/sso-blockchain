using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class PublicationGroup
    {
        public string CategoryCode { get; set; }    
        public string CategoryName { get; set; }
        public string CategoryNameEn { get; set; }
        public List<string> PublicationsList { get; set; }  
    }
}
