using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class UserInfoGetApi : IEntity
    {
        public string TcNumber { get; set; }
        public string RegisterationNumber { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Title { get; set; }
        public string TitleEnglish { get; set; }
        public string Type { get; set; }
        public string WorkingUnit { get; set; }
        public string StaffUnit { get; set; }
        public string PictureSource { get; set; }
        public string Email { get; set; }
        public string OfficePhone { get; set; }
        public string Web { get; set; }
        public string Gsm { get; set; }
        public string Status { get; set; }
    }
}
