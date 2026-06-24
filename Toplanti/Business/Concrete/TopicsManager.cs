using Business.Abstract;
using Business.Constants;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class TopicsManager: ITopicsService
    {
        private ITYDbDal _tyDal;
        private Session _session;
        public TopicsManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
            _session = new Session();
        }

        public bool DeleteTopic(int meetingId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            return _tyDal.Delete<Topics>("DELETE FROM Topics WHERE MeetingId=@MeetingId", parameters)>=0;
        }

        public List<Topics> GetAllTopics(int meetingId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            return _tyDal.GetList<Topics>("SELECT * FROM Topics AS T " +
                "LEFT OUTER JOIN TopicFiles AS FT ON FT.TopicId=T.TopicID WHERE MeetingId=@MeetingId", parameters);
        }

        public List<Topics> GetMeetingTopics(int meetingId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            return _tyDal.GetList<Topics>("SELECT * FROM Topics WHERE MeetingId=@MeetingId", parameters);
        }

        public List<int> GetTopicId(int meetingId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            return _tyDal.GetList<int>("SELECT TopicID FROM Topics WHERE MeetingId=@MeetingId", parameters);
        }

        public int InsertTopics(Topics topics)
        {
            topics.DepartmentId = _session.SelectedRole.Manager.DepartmentId;
            topics.MeetingTypeId = _session.SelectedRole.Manager.MeetingTypeId;
            topics.Status = 0; 
            return _tyDal.AddAndReturnId("INSERT INTO Topics (MeetingId,TopicText,TopicHeader,Number,DepartmentId,MeetingTypeId,Conclusion,Status) " +
                "VALUES (@MeetingId,@TopicText,@TopicHeader,@Number,@DepartmentId,@MeetingTypeId,@Conclusion,@Status)", topics);
        }
    }
}