using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IVotesService
    {
        bool MemberUseVote(int topicId, int oy);
        List<Votes> GetMemberVotesList();
        bool MemberUserVoteRetract(int topicId);
    }
}
