using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Errors
{
    public enum EErrorCodes
    {
        BadRequest = 400,
        DataNotFound = 404,
        InternalError = 500
    }
}
