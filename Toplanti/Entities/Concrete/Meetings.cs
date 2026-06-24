using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class Meetings: IEntity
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
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}