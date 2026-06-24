using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class Votes: IEntity
    {
        public int VoteID { get; set; }
        public int TopicId { get; set; }
        public int SubTopicId { get; set; }
        public int MemberId { get; set; }
        public int Vote { get; set; }
    }
}