using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class LoginModel : IEntity
    {
        public string UserMail { get; set; }
        public string Password { get; set; }
        public string ReturnUrl { get; set; }
        public string Mail { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Tc { get; set; }
    }
}