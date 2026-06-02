using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Enums
{
    public enum PaymentAttemptStatus
    {
        Created = 1,
        SentToGateway = 2,
        Verified = 3,
        Failed = 4,
        Cancelled = 5
    }
}
