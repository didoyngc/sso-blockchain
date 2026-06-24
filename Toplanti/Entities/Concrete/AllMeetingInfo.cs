using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class AllMeetingInfo: IEntity
    {
        public int MeetingID { get; set; }
        public int DMTRId { get; set; }
        public int Number { get; set; }
        public string Location { get; set; }
        public DateTime Time { get; set; }
        public int ReporterUserId { get; set; }
        public string ConclusionsFilePath { get; set; }
        public string ConclusionsFilePathUnsigned { get; set; }
        public int Status { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int SubTopicID { get; set; }
        public string SubTopicText { get; set; }
        public int TotalRows { get; set; }
        public List<Topics> topics { get; set; }
        public List<TopicFiles> topicFiles { get; set; }
        public List<Departments> DepartmentsList { get; set; }
        public List<MeetingTypes> MeetingTypesList { get; set; }
        public string MeetingTypeName { get; set; }
        public string StringTime { get; set; }
        public int ToplantiDurumu { get; set; }
        public string ToplantiStatus { get; set; }
        public string ToplantiStatusColor { get; set; }
        public string Unvan { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ToplantiSayisi { get; set; }
        public List<Votes> memberVotes { get; set; }
    }
}
