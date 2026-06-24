using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class Menus:IEntity
    {
        public int MenusID { get; set; }
        public string MenuName { get; set; }
        public string Url { get; set; }
        public string UrlClass { get; set; }
        public string IconClass { get; set; }
        public int? ModuleId { get; set; }
        public int? TopMenuId { get; set; }
        public int Queue { get; set; }
        public bool Status { get; set; }

    }
}
