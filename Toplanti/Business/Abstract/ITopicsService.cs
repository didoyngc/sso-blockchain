using Entities.Concrete;
using Microsoft.AspNetCore.Components.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface ITopicsService
    {
        int InsertTopics(Topics topics);
        List<Topics> GetMeetingTopics(int meetingId);
        List<Topics> GetAllTopics(int meetingId);
        List<int> GetTopicId(int meetingId);
        bool DeleteTopic(int meetingId);
    }
}