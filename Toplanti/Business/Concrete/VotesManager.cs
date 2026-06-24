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
    public class VotesManager: IVotesService
    {
        private ITYDbDal _tyDal;
        private Session _session;
        public VotesManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
            _session = new Session();
        }

        public List<Votes> GetMemberVotesList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@MemberId", _session.User.UserID);
            return _tyDal.GetList<Votes>("SELECT * FROM VOTES WHERE MemberId=@MemberId",parameters);
        }

        public bool MemberUserVoteRetract(int topicId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@TopicId", topicId);
            parameters.Add("@MemberId", _session.User.UserID);
            return _tyDal.Delete("DELETE FROM VOTES WHERE TopicId=@TopicId AND MemberId=@MemberId", parameters)>=0;
        }

        public bool MemberUseVote(int topicId,int oy)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@TopicId", topicId);
            parameters.Add("@MemberId", _session.User.UserID);
            parameters.Add("@Vote", oy);
            return _tyDal.Add("INSERT INTO VOTES (TopicId,SubTopicId,MemberId,Vote) VALUES (@TopicId,null,@MemberId,@Vote)", parameters)>=0;
        }
    }
}