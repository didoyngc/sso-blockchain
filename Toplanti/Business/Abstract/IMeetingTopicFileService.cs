using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IMeetingTopicFileService
    {
        int InsertTopicFile(TopicFiles topicFiles);
        List<TopicFiles> GetMeetingTopicFile(int topicId);
        bool DeleteTopicFile(int topicId);

    }
}
