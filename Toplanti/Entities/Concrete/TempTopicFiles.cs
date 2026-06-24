using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class TempTopicFiles: IEntity
    {
        public string hiddenFile { get; set; }
        public string fn { get; set; }
    }
}
