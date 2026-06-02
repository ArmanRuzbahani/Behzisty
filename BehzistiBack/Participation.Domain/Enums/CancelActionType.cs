using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Enums
{
    public enum CancelActionType : byte
    {
        CreateRequest = 1,
        Approve = 2,
        Reject = 3
    }
}
