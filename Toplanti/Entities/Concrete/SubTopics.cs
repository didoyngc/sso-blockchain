using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class SubTopics: IEntity
    {
        public int SubTopicID { get; set; }
        public int TopicId { get; set; }
        public string SubTopicText { get; set; }
        public int Number { get; set; }  
        public bool Status { get; set; }
    }
}