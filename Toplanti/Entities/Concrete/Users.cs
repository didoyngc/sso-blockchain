using System;
using System.Collections.Generic;
using System.Text;
using Core.Entities;
using Newtonsoft.Json;

namespace Entities.Concrete
{
    public class Users:IEntity
    {
        public int UserID { get; set; }
        public string Mail { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Tc { get; set; }
        public string Unvan { get; set; }
        public string Gsm { get; set; }
        public string Phone { get; set; }
        public bool Status { get; set; }
        public int TotalRows { get; set; }
        public string EncryptedUserId { get; set; }
        public bool Control { get; set; }
    }
}
