using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Enums
{
    public enum PaymentCancelStatus : byte
    {
        Pending = 1,

        Approved = 2,

        Rejected = 3
    }
}
