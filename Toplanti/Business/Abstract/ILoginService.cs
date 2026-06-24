using Core.Utilities.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ILoginService
    {
         IResult LoginControl(string uname, string password);
    }
}
