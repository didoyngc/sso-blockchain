using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class Topics: IEntity
    {
        public int TopicID { get; set; }
        public int MeetingId { get; set; }
        public string TopicText { get; set; }
        public int Number { get; set; }
        public int DepartmentId { get; set; }
        public int MeetingTypeId { get; set; }
        public string Conclusion { get; set; }
        public int Status { get; set; }
        public List<TopicFiles> topicFiles { get; set; }
        public string TopicHeader { get; set; }
    }
}