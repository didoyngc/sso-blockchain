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
    public class MeetingTopicFileManager: IMeetingTopicFileService
    {
        private ITYDbDal _tyDal;
        private Session _session;
        public MeetingTopicFileManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
            _session = new Session();
        }

        public bool DeleteTopicFile(int topicId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TopicId", topicId);
            return _tyDal.Delete<TopicFiles>("DELETE  FROM TopicFiles WHERE TopicId=@TopicId", parameters)>0;
        }

        public List<TopicFiles> GetMeetingTopicFile(int topicId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TopicId", topicId);
            return _tyDal.GetList<TopicFiles>("SELECT * FROM TopicFiles WHERE TopicId=@TopicId", parameters);
        }

        public int InsertTopicFile(TopicFiles topicFiles)
        {
            return _tyDal.Add("INSERT INTO TopicFiles (FileName,FilePath,TopicId) VALUES (@FileName,@FilePath,@TopicId)", topicFiles);
        }
    }
}