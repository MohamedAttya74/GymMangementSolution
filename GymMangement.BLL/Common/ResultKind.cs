using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Common
{
    public enum ResultKind
    {
        Ok ,
        Conflict,
        NotFound,
        ValidationFailed,
        Forbidden,
    }
}
