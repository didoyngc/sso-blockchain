using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Results
{
    public class DataResponse<T>:Response
    {
        public T Data { get; set; }
    }
}
